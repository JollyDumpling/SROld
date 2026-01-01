// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
// using UnityEngine.AI;
// using UnityEngine.UI;

// public class EnemyBehaviourScript : MonoBehaviour
// {
//     public int HP;
//     public int MaxHP;

//     public Slider HPSlider;
//     public Slider SlowHealthBarSlider;

//     public NavMeshAgent Agent;
    
//     public Transform PlayerTransform;

//     public LayerMask WhatIsGround, Player;

//     public bool UseEmission;

//     readonly List<Color> OriginalColors = new List<Color>();
 
//     private int OriginalColorIndex;

//     public Rigidbody RB;


//     //Patrolling
//     public Vector3 WalkPoint;
//     bool WalkPointSet;
//     public float WalkPointRange;

//     //Atacking
//     public float TimeBetweenAttacks;
//     public bool AlreadyAttacked;

//     public int EnemyDamage;

//     //States
//     public float SightRange, AttackRange;
//     public bool PlayerInSightRange, PlayerInAttackRange;

//     public Animator EnemyAnims;

//     float HPTransitionTime;

//     private	Vector3 Direction;
    
//     private Vector3 Target = Vector3.zero;

//     private void Awake()
//     {
//         MeshRenderer[] children = GetComponentsInChildren<MeshRenderer>();

//         foreach (MeshRenderer rend in children)
//         {
//             // And for each child, cycle through each material
 
//             foreach (Material mat in rend.materials)
//             {
//                 if (UseEmission)
//                 {
//                     // Enable Keyword EMISSION for each material
 
//                     mat.EnableKeyword("_EMISSION");
//                 }
 
//                 else
//                 {
//                     // Store original colors
 
//                     OriginalColors.Add(mat.color);
//                 }
//             }
//         }

//         HPSlider.maxValue = MaxHP;
//         HPSlider.value = MaxHP;
//         HP = MaxHP;
//         SlowHealthBarSlider.maxValue = HP;
//         SlowHealthBarSlider.value = HP;
//         PlayerTransform = GameObject.Find("Player").transform;
//         Agent = GetComponent<NavMeshAgent>();
//     }


//     private void Update()
//     {
//         if (SlowHealthBarSlider.value != HP)
// 		{
// 			SlowHealthBarSlider.value = Mathf.Lerp(SlowHealthBarSlider.value, HP, HPTransitionTime);
// 			HPTransitionTime += .25f * Time.deltaTime;
// 		}
        
//         PlayerInSightRange = Physics.CheckSphere(transform.position, SightRange, Player);
//         PlayerInAttackRange = Physics.CheckSphere(transform.position, AttackRange, Player);

//         if (!PlayerInSightRange && !PlayerInAttackRange)
//         { 
//             Patrolling();
//         }
//         if (PlayerInSightRange && !PlayerInAttackRange) 
//         {
//             ChasePlayer();
//         }
//         if (PlayerInSightRange && PlayerInAttackRange) 
//         {
//             AttackPlayer();
//         }

//         if (Agent.velocity.magnitude <= 0)
//         {
//             EnemyAnims.SetBool("Moving", false);
//         }
//         else
//         {
//             EnemyAnims.SetBool("Moving", true);
//         }
//     }

//     private void Patrolling()
//     {
//         if (!WalkPointSet) SearchwalkPoint();

//         if (WalkPointSet)
//         {
//             Agent.SetDestination(WalkPoint);
//         }

//         Vector3 DistanceToWalkpoint = transform.position - WalkPoint;

//         if (DistanceToWalkpoint.magnitude < 1f)
//         {
//             WalkPointSet = false;
//         }
//     }

//     private void SearchwalkPoint()
//     {
//         float randomZ = Random.Range(-WalkPointRange, WalkPointRange);
//         float randomX = Random.Range(-WalkPointRange, WalkPointRange);

//         WalkPoint = new Vector3(transform.position.x + randomX, transform.transform.position.y, transform.position.z + randomZ);

//         if (Physics.Raycast(WalkPoint, -transform.up, 2f, WhatIsGround))
//         {
//             WalkPointSet = true;
//         }
//     }

//     private void ChasePlayer()
//     {
//         Agent.SetDestination(PlayerTransform.position);
//     }

//     private void AttackPlayer()
//     {
//         Agent.SetDestination(transform.position);

//         transform.LookAt(PlayerTransform);

//         if (!AlreadyAttacked)
//         {   
//             EnemyAnims.SetBool("Attack", true);
//             PlayerTransform.GetComponent<PlayerSystems>().DamageToTake = EnemyDamage;
//             PlayerTransform.GetComponent<PlayerSystems>().StartCoroutine("TakeDamage");
//             EnemyAnims.SetBool("Attack", false);

//             AlreadyAttacked = true;
//             Invoke(nameof(ResetAttack), TimeBetweenAttacks);
//         }
//     }

//     private void ResetAttack()
//     {
//         AlreadyAttacked = false;
//     }

//     public void TakeDamage(int damage)
//     {
//         HPTransitionTime = 0f;
//         StartCoroutine("HitFlash");
//         HP -= damage;
//         HPSlider.value = HP;

//         {
//             if (HP <=0) Invoke(nameof(DestroyEnemy), 2f);
//         }
//     }

//     private void DestroyEnemy()
//     {
//         Destroy(gameObject);
//     }

//     public void KnockBack()
//     {   
//         Direction = (RB.position - Target).normalized;
//         RB.AddForce (Direction * 100f, ForceMode.Impulse);
//     }

//     private void OnDrawGizmosSelected() 
//     {
//         Gizmos.color = Color.red;
//         Gizmos.DrawWireSphere(transform.position, AttackRange);
//         Gizmos.color = Color.yellow;
//         Gizmos.DrawWireSphere(transform.transform.position, SightRange);
//     }

//     public IEnumerator HitFlash()
//     {
//         // Flash color
 
//         MeshRenderer[] children = GetComponentsInChildren<MeshRenderer>();
 
//         foreach (MeshRenderer rend in children)
//         {
//             foreach (Material mat in rend.materials)
//             {
//                 if (UseEmission)
//                     mat.SetColor("_EmissionColor", Color.red);
 
//                 else
//                     mat.SetColor("_Color", Color.red);
//             }
//         }
 
//         yield return new WaitForSeconds(0.1f);
 
//         // Restore default colors or emission
 
//         foreach (MeshRenderer rend in children)
//         {
//             foreach (Material mat in rend.materials)
//             {
//                 if (UseEmission)
//                     mat.SetColor("_EmissionColor", Color.black);
 
//                 else
//                 {
//                     mat.SetColor("_Color", OriginalColors[OriginalColorIndex]);
 
//                     // Increment OriginalColorIndex by 1
 
//                     OriginalColorIndex += 1;
//                 }
//             }
//         }
 
//         if (UseEmission)
//             StopCoroutine("HitFlash");
 
//         else
//         {
//             // Reset OriginalColorIndex
 
//             OriginalColorIndex = 0;
 
//             StopCoroutine("HitFlash");
//         }
//     }

// }
