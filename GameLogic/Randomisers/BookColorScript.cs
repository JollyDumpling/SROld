using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BookColorScript : MonoBehaviour
{
    public bool Trimmed;

    public Material[] BookColors;
    public Material[] TrimmedBookColors;

    // Start is called before the first frame update
    void Start()
    {
        if (Trimmed == false)
        {
            gameObject.GetComponent<Renderer>().material = BookColors[Random.Range(0, BookColors.Length)];
        }
        else
        {
            gameObject.GetComponent<Renderer>().material = TrimmedBookColors[Random.Range(0, BookColors.Length)];
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
