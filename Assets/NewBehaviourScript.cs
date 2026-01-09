using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    public int myInt;
    public float myFloat;
    public string myString;
    public bool myBool;

    public List<string> myStringList;

    public Transform targetTransform;
    public GameObject prefabToSpawn;

    void Start()
    {
        if (prefabToSpawn != null)
        {
            Instantiate(prefabToSpawn, Vector3.zero, Quaternion.identity);
        }
    }

    void Update()
    {
        
    }
}
