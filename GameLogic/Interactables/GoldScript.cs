using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Lowscope.Saving;

public class GoldScript : MonoBehaviour, ISaveable 
{
    public int Value;

    public float CollectionRange;
    public float MoveSpeed;
    public float MaxSpeed;
    public float MinSpeed;
    public float MaxRotSpeed;
    public float MinRotSpeed;
    public float RotationSpeed;
    public float RotationAmountX;
    public float RotationAmountY;
    public float RotationAmountZ;

    public GameObject Target;
    public GameObject Player;

    public bool Pile;
    public bool LargePile;
    public bool Active;
    public bool PickedUp;

    private Transform[] NearbyCoins;

    [System.Serializable]
	public struct SaveData
	{
		public bool Active;
	}

    void Start()
    {
        Target = GameObject.FindGameObjectWithTag("GoldMagnet");
        Player = GameObject.FindGameObjectWithTag("Player");

        Player.transform.gameObject.GetComponent<PlayerSystems>().GameManager.GetComponent<GameManager>().TotalGoldInLevel = Player.transform.gameObject.GetComponent<PlayerSystems>().GameManager.GetComponent<GameManager>().TotalGoldInLevel + Value;

        MoveSpeed = Random.Range(MinSpeed, MaxSpeed);
        RotationSpeed = Random.Range(MinRotSpeed, MaxRotSpeed);
        RotationAmountX = Random.Range(-360, 360);
        RotationAmountY = Random.Range(-360, 360);
        RotationAmountZ = Random.Range(-360, 360);

        if (Active == false)
        {
            this.gameObject.SetActive(false);
        }
    }

    public IEnumerator PickupGold()
	{	
        if (Pile == true)
        {
            PickedUp = true;
            var Colliders = Physics.OverlapSphere(transform.position, CollectionRange);
            foreach(var Collider in Colliders ) 
            {
                if (Collider.gameObject.tag == "Gold" && Collider.gameObject.GetComponent<GoldScript>().PickedUp == false)
                {
                    Collider.gameObject.GetComponent<GoldScript>().StartCoroutine("PickupGold");
					Player.gameObject.GetComponent<PlayerSystems>().AddtoPlayerGoldNumber(Collider.gameObject.GetComponent<GoldScript>().Value);
                }
            }
        }
    
        PickedUp = true;
        WaitForSeconds delay = new WaitForSeconds(0f);
        yield return delay;
        while (Vector3.Distance(transform.position, Target.transform.position) > 0.1f && PickedUp == true)
        {
            Quaternion CurrentRotation = transform.rotation;
            Quaternion DesiredRotation = Quaternion.Euler(RotationAmountX,RotationAmountY,RotationAmountZ);
            transform.rotation = Quaternion.RotateTowards(CurrentRotation, DesiredRotation, Time.deltaTime * RotationSpeed);
            var Step =  MoveSpeed * Time.deltaTime;
            transform.position = Vector3.MoveTowards(transform.position, Target.transform.position, Step);

            yield return 0;
        }
        Destroy(gameObject);
        Active = false;
        StopCoroutine("PickupGold");
	}

    public void OnLoad(string data)
    {
       SaveData saveData = JsonUtility.FromJson<SaveData>(data);
       Active = saveData.Active;
    }

    public string OnSave()
    {
        return JsonUtility.ToJson(new SaveData() 
        { 
            Active = this.Active,
        });
    }

    public bool OnSaveCondition()
    {
        return true;
    }
}
