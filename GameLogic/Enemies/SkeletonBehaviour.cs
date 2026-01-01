using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
public class SkeletonBehaviour : MonoBehaviour
{   
    [Header("NPC Logic")]
	[Space]

    public bool IsIdle;
    public bool IsSleeping;
    public bool IsDepressed;
    public bool IsSitting;
    public bool LookAtPlayer;

    [Header("Game Logic")]
	[Space]

    public bool QuestionMarkCooldown;
    public float RotateSpeed;
    public float AttentionLength;
    public float PlayerNoticeDistance;
    public float QuestionMarkCooldownLength;

    Quaternion OriginalRotation;

    [Header("Game Components")]
	[Space]

    public GameObject Player;
    public GameObject Parent;
    public GameObject QuestionMark;
    
    public GameObject SpeechBox1;
    public GameObject SpeechBox2;

    [Header("Raycasts")]
	[Space]

    public AnimationClip[] InitialEncounterAnims;

    public Animator SkeletonAnims;

    void Awake()
    {
        if (IsIdle == true)
        {
            int RandomNumber = Random.Range(1,2);
            gameObject.GetComponent<Animator>().SetTrigger("Idle" + RandomNumber);
        }
        if (IsSleeping == true)
        {
            gameObject.GetComponent<Animator>().SetTrigger("Sleeping");
        }  
    }
    // Start is called before the first frame update
    void Start()
    {
        Player = GameObject.FindGameObjectWithTag("Player");
        Parent = gameObject.transform.parent.gameObject;

        OriginalRotation = Parent.transform.rotation;

        if (IsIdle == true)
        {
            int RandomNumber = Random.Range(1,2);
            gameObject.GetComponent<Animator>().SetTrigger("Idle" + RandomNumber);
        }
        if (IsSleeping == true)
        {
            gameObject.GetComponent<Animator>().SetTrigger("Sleeping");
        }     
        if (IsDepressed == true)
        {
            gameObject.GetComponent<Animator>().Play("Skeleton_Sit_Depressed");
        }    
        if (IsSitting == true)
        {
            gameObject.GetComponent<Animator>().Play("SkeletonSitting1");
        }   
    }

    // Update is called once per frame
    void Update()
    {
        Debug.DrawRay(Parent.transform.position, Parent.transform.forward * AttentionLength, Color.green);

        if (Vector3.Distance(Player.transform.position, Parent.transform.position) < AttentionLength && LookAtPlayer == true)
        {
            if (gameObject.GetComponent<DialogueManager>().HasMetPlayer == false)
            {
                gameObject.GetComponent<DialogueManager>().HasMetPlayer = true;
                int RandomNumber = Random.Range(1,1);
                gameObject.GetComponent<Animator>().SetTrigger("InitialAnimation" + RandomNumber);
            }
            Vector3 PlayerDirection = Player.transform.position - Parent.transform.position;
            Quaternion LookRotation = Quaternion.LookRotation(new Vector3(PlayerDirection.x, 0f, PlayerDirection.z));
            Parent.transform.rotation = Quaternion.Slerp(Parent.transform.rotation, LookRotation, RotateSpeed * Time.deltaTime);
        }    
        else
        {
            Parent.transform.rotation = Quaternion.Lerp(Parent.transform.rotation,OriginalRotation,Time.deltaTime * RotateSpeed);
        }
        if (Vector3.Distance(Player.transform.position, Parent.transform.position) < PlayerNoticeDistance && (Vector3.Distance(Player.transform.position, Parent.transform.position)) > AttentionLength)
        {
            int RandomNumber = Random.Range(0,100);
            if (RandomNumber > 75)
            {
                //PlayRandomAnimation
            }

            if (QuestionMarkCooldown == false && SpeechBox1.activeSelf == false && SpeechBox2.activeSelf == false && IsSleeping == false)
            {
                StartCoroutine("QuestionMarkCooldownTimer");
                QuestionMark.gameObject.GetComponent<Animator>().Play("QuestionMarkAnimation");
            }
        }   
    }

    public IEnumerator QuestionMarkCooldownTimer()
    {   
        QuestionMarkCooldown = true;
        yield return new WaitForSeconds(QuestionMarkCooldownLength); 
        QuestionMarkCooldown = false;
    }
}
