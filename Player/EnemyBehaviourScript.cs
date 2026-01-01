using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class EnemyBehaviourScript : MonoBehaviour
{
    public int HP;
    public int MaxHP;
    public int DamageToTake;
    public int EnemyDamage;

    public float DamageDuration;
    public float TimeBetweenAttacks;
    public float SightRange, AttackRange;
    public float SightTimerDelay;
    public float KnockbackReceived;
    public float IFrameTime;
    public float RotationSpeed;

    float StartSpeed;
    float StartAngularSpeed;
    float StartAccel;
    
    public bool CanRespawn;
    public bool Defeated;
    public bool AlreadyAttacked;
    public bool PlayerInSightRange, PlayerInAttackRange;
    public bool IsAttacking;
    public bool Dying;
    public bool TakingDamage;
    public bool CanSeePlayer;
    public bool GetKnockedBack;
    public bool InIFrameState;

    public GameObject Head;
    public GameObject SkeletonBody;

    public Renderer EnemyRenderer;

    private RaycastHit Object;

    public Slider HPSlider;
    public Slider SlowHealthBarSlider;

    public NavMeshAgent Agent;

    public LayerMask PlayerMask;

    public Rigidbody RB;

    public Vector3 Direction;

    public Vector3 OriginPos;

    public Quaternion OriginRot;

    LayerMask LayerMask = ~(1 << 17);   
    
    Transform Player;

    public bool UseEmission;

    readonly List<Color> OriginalColors = new List<Color>();
 
    private int OriginalColorIndex;

    public Animator EnemyAnims;

    float HPTransitionTime;   

    public AudioSource Footsteps;
    public AudioSource SwordSwing;
    public AudioSource HitImpact;

    public GameObject EnemyStats;

    private void Awake()
    {   
        StartSpeed =  Agent.speed;
        StartAngularSpeed = Agent.angularSpeed;
        StartAccel = Agent.acceleration;

        MeshRenderer[] children = GetComponentsInChildren<MeshRenderer>();

        foreach (MeshRenderer rend in children)
        {
            // And for each child, cycle through each material
 
            foreach (Material mat in rend.materials)
            {
                if (UseEmission)
                {
                    // Enable Keyword EMISSION for each material
 
                    mat.EnableKeyword("_EMISSION");
                }
 
                else
                {
                    // Store original colors
 
                    OriginalColors.Add(mat.color);
                }
            }
        }

        HPSlider.maxValue = MaxHP;
        HPSlider.value = MaxHP;
        HP = MaxHP;
        SlowHealthBarSlider.maxValue = HP;
        SlowHealthBarSlider.value = HP;
        Agent = GetComponent<NavMeshAgent>();
        Agent.updateRotation = false;
    }

 
    void Start()
    {
        OriginPos = transform.position;
        OriginRot = transform.rotation;
        Player = PlayerManager.Instance.Player.transform;
    }

    private void Update()
    {
        if (Player.GetComponent<PlayerSystems>().PlayerDied == true)
        {
            StopCoroutine("AttackPlayer");
        }

        if (HP <=0 && Dying == false)
        {
            Dying = true;
            DestroyEnemy();
        }

        if (Dying == false)
        {
            Agent.enabled = true;       

            if (SlowHealthBarSlider.value != HP)
            {
                SlowHealthBarSlider.value = Mathf.Lerp(SlowHealthBarSlider.value, HP, HPTransitionTime);
                HPTransitionTime += .25f * Time.deltaTime;
            }
            
            PlayerInSightRange = Physics.CheckSphere(transform.position, SightRange, PlayerMask);
            PlayerInAttackRange = Physics.CheckSphere(transform.position, AttackRange, PlayerMask);

            if (!PlayerInSightRange && !PlayerInAttackRange)
            { 
                Return();
            }

            if (PlayerInSightRange && PlayerInAttackRange && Player.GetComponent<PlayerSystems>().PlayerDied == false && CanSeePlayer == true) 
            {
                StartCoroutine("AttackPlayer");
            }

            if (GetKnockedBack == false) 
            {
                if (Agent.velocity.magnitude <= 0)
                {
                EnemyAnims.SetBool("Moving", false);
                Footsteps.Stop();
                }
                else
                {
                    if (!Footsteps.isPlaying)
                    {
                        Footsteps.Play();
                    }
                    // EnemyAnims.SetBool("Moving", true);
                }
            }
            

            if (Physics.Raycast(Head.transform.position, Player.transform.position - transform.position, out Object))
            {
                if (Object.transform.gameObject.tag == "Player")
                {
                    CanSeePlayer = true;
                }
                else
                {
                    CanSeePlayer = false;
                }

                if (CanSeePlayer == true && PlayerInSightRange == true)
                {
                    EnemyAnims.SetBool("Moving", true);
                    StopCoroutine("SightTimer");
                    ChasePlayer();
                }

                if (PlayerInSightRange == true)
                {
                    EnemyStats.SetActive(true);
                }
                else
                {
                    EnemyStats.SetActive(false);
                }

                if (CanSeePlayer == false && PlayerInSightRange == true)
                {
                    StartCoroutine("SightTimer");
                }
            }

            if (Physics.Raycast(Head.transform.position, Head.transform.forward, out Object, AttackRange))
            {
                if (Object.transform.tag == "DoorFront")
                {
                    Object.collider.gameObject.GetComponent<DoorDirectionScript>().SetDirectionFront();
                }

                if (Object.transform.tag == "DoorBack")
                {
                    Object.collider.gameObject.GetComponent<DoorDirectionScript>().SetDirectionBack();
                }
            }
            

            Debug.DrawRay(Head.transform.position, Head.transform.forward * AttackRange, Color.yellow);
            Debug.DrawRay(Head.transform.position, Player.transform.position - transform.position, Color.red);
        }
    }
    
    public void Respawn()
    {
        InIFrameState = false;
        HPTransitionTime = 0f;
        EnemyAnims.SetBool("Attack", false);
        EnemyAnims.SetBool("Idle", true);
        EnemyAnims.SetBool("Moving", false);
        AlreadyAttacked = false;
        Agent.stoppingDistance = 0;
        GetKnockedBack = false;
        Agent.speed = StartSpeed;
        Agent.angularSpeed = StartAngularSpeed;
        Agent.acceleration = StartAccel;
        HPSlider.value = MaxHP;
        HP = MaxHP;
        Dying = false;
        SlowHealthBarSlider.value = HP;
        gameObject.transform.position = OriginPos;
        gameObject.transform.rotation = OriginRot;
        gameObject.SetActive(true);
        StartCoroutine("SetColoursBack");
    }

    void FixedUpdate()
    {
        if (GetKnockedBack == true && Dying == false)
        {
            Agent.velocity = Direction * KnockbackReceived;
        }
    }

    private void Return()
    {
        if (Dying == false)
        {
            Agent.stoppingDistance = 0;
            Agent.SetDestination(OriginPos);
            if(Agent.remainingDistance > Agent.stoppingDistance)
            {
                Vector3 targetPosition = Agent.steeringTarget;
                Vector3 Direction = (targetPosition - transform.position).normalized;
                Quaternion LookRotation = Quaternion.LookRotation(new Vector3(Direction.x, 0, Direction.z));
                transform.rotation = Quaternion.Slerp(transform.rotation, LookRotation, Time.deltaTime * RotationSpeed);
            }
            else
            {
                Vector3 targetPosition = OriginPos;
                Vector3 Direction = (targetPosition - transform.position).normalized;
                Quaternion LookRotation = OriginRot;
                transform.rotation = Quaternion.Slerp(transform.rotation, LookRotation, Time.deltaTime * RotationSpeed);
            }
        }
    }

    private void ChasePlayer()
    {
        if (Dying == false)
        {
            Agent.stoppingDistance = 2.5f;
            Agent.SetDestination(Player.transform.position);
            if(Agent.remainingDistance > Agent.stoppingDistance)
            {
                EnemyAnims.SetBool("Moving", true);
                Vector3 targetPosition = Agent.steeringTarget;
                Vector3 Direction = (targetPosition - transform.position).normalized;
                Quaternion LookRotation = Quaternion.LookRotation(new Vector3(Direction.x, 0, Direction.z));
                transform.rotation = Quaternion.Slerp(transform.rotation, LookRotation, Time.deltaTime * RotationSpeed);
            }
            else
            {
                EnemyAnims.SetBool("Moving", false);
                Vector3 targetPosition = Player.transform.position;
                Vector3 Direction = (targetPosition - transform.position).normalized;
                Quaternion LookRotation = Quaternion.LookRotation(new Vector3(Direction.x, 0, Direction.z));
                transform.rotation = Quaternion.Slerp(transform.rotation, LookRotation, Time.deltaTime * RotationSpeed);
            }
        }
    }

    private IEnumerator AttackPlayer()
    {
        Agent.SetDestination(transform.position);

        if (!AlreadyAttacked)
        {   
            AlreadyAttacked = true;
            EnemyAnims.SetBool("Attack", true);
            EnemyAnims.SetBool("Idle", false);
            EnemyAnims.SetBool("Moving", false);
            Player.GetComponent<PlayerSystems>().DamageToTake = EnemyDamage;
            SwordSwing.Play();
            yield return new WaitForSeconds(.5f);
            // Player.GetComponent<PlayerSystems>().Direction = gameObject.transform.position - Player.transform.forward;
            // Player.GetComponent<PlayerSystems>().StartCoroutine("Knockback");
            Player.GetComponent<PlayerSystems>().StartCoroutine("TakeDamage");
            EnemyAnims.SetBool("Idle", true);
            EnemyAnims.SetBool("Attack", false);
            Invoke(nameof(ResetAttack), TimeBetweenAttacks);
        }
    }

    private void ResetAttack()
    {
        AlreadyAttacked = false;
    }

    public void TakeDamage(int damage)
    {
        InIFrameState = true;
        StartCoroutine("IFrameTimer");
        HPTransitionTime = 0f;
        HitImpact.Play();
        StartCoroutine("HitFlash");
        HP -= damage;
        HPSlider.value = HP;
    }

    private void DestroyEnemy()
    {
        Instantiate(SkeletonBody, gameObject.transform.position, gameObject.transform.rotation);
        StopCoroutine("AttackPlayer");
        StopCoroutine("Knockback");
        StopCoroutine("SightTimer");
        StopCoroutine("HitFlash");
        gameObject.SetActive(false);
    }

    public IEnumerator IFrameTimer()
    {   
        yield return new WaitForSeconds(IFrameTime);
        InIFrameState = false;
    }

    public IEnumerator Knockback()
    {   
        GetKnockedBack = true;
        Agent.speed = 20;
        Agent.angularSpeed = 0;
        Agent.acceleration = 10; 
        EnemyAnims.SetBool("Moving", false);
        EnemyAnims.SetBool("Knockedback", true);
        yield return new WaitForSeconds(.3f);
        EnemyAnims.SetBool("Knockedback", false);
        EnemyAnims.SetBool("Moving", true);
        GetKnockedBack = false;
        Agent.speed = StartSpeed;
        Agent.angularSpeed = StartAngularSpeed;
        Agent.acceleration = StartAccel;
        // Agent.isStopped = true;
        // Direction = (RB.position - Player.transform.position).normalized;
        // RB.AddForce (Direction * 30f, ForceMode.Impulse);
        // Agent.isStopped = false;
    }

    private void OnDrawGizmosSelected() 
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, AttackRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.transform.position, SightRange);
    }

    public IEnumerator SightTimer()
    {
        if (CanSeePlayer == true)
        {
            StopCoroutine("SightTiner");
        }
        yield return new WaitForSeconds(SightTimerDelay);
        Return();
    }

    public IEnumerator HitFlash()
    {
        // Flash color
 
        MeshRenderer[] children = GetComponentsInChildren<MeshRenderer>();
 
        foreach (MeshRenderer rend in children)
        {
            foreach (Material mat in rend.materials)
            {
                if (UseEmission)
                    mat.SetColor("_EmissionColor", Color.red);
 
                else
                    mat.SetColor("_Color", Color.red);
            }
        }
 
        yield return new WaitForSeconds(0.1f);
 
        // Restore default colors or emission
 
        foreach (MeshRenderer rend in children)
        {
            foreach (Material mat in rend.materials)
            {
                if (UseEmission)
                    mat.SetColor("_EmissionColor", Color.black);
 
                else
                {
                    mat.SetColor("_Color", OriginalColors[OriginalColorIndex]);
 
                    // Increment OriginalColorIndex by 1
 
                    OriginalColorIndex += 1;
                }
            }
        }
 
        if (UseEmission)
            StopCoroutine("HitFlash");
 
        else
        {
            // Reset OriginalColorIndex
 
            OriginalColorIndex = 0;
 
            StopCoroutine("HitFlash");
        }
    }

    public IEnumerator SetColoursBack()
    {
        // Flash color
 
        MeshRenderer[] children = GetComponentsInChildren<MeshRenderer>();
 
        yield return new WaitForSeconds(0f);
  
        foreach (MeshRenderer rend in children)
        {
            foreach (Material mat in rend.materials)
            {
                if (UseEmission)
                    mat.SetColor("_EmissionColor", Color.black);
 
                else
                {
                    mat.SetColor("_Color", OriginalColors[OriginalColorIndex]);
 
                    // Increment OriginalColorIndex by 1
 
                    OriginalColorIndex += 1;
                }
            }
        }
 
        if (UseEmission)
            StopCoroutine("SetColoursBack");
 
        else
        {
            // Reset OriginalColorIndex
 
            OriginalColorIndex = 0;
 
            StopCoroutine("SetColoursBack");
        }
    }
}
