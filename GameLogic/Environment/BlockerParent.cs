using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockerParent : MonoBehaviour
{

    public GameObject[] Boards;

    public GameObject Blocker;

    public int NumberOfBoardsActive;


    // Start is called before the first frame update
    void Start()
    {
        NumberOfBoardsActive = Boards.Length;
    }

    // Update is called once per frame
    void Update()
    {
        if (NumberOfBoardsActive == 0)
        {
            StartCoroutine("Break");
        } 
    }

    public IEnumerator Break()
	{		
		WaitForSeconds delay = new WaitForSeconds(1f);
		yield return delay;
        Blocker.SetActive(false);
	}
}
