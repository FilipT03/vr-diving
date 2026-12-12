using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class ScatterObjects : MonoBehaviour
{
    [SerializeField] private int targetNumber;
    [SerializeField] private GameObject targetPrefab;
    [SerializeField] private Transform parent;

    private void Awake()
    {
        BoxCollider bc = GetComponent<BoxCollider>();
        //print("bounds.extents" + bc.bounds.extents);
        //print("bounds.size" + bc.bounds.size);
        //print("min" + bc.bounds.min);
        //print("max" + bc.bounds.max);
        //print("center" + bc.bounds.center);
        //print("size" + bc.size);
        //print("bounds" + bc.bounds);
        if (bc == null) return;
        Transform prefabParent;
        if (parent != null)
            prefabParent = parent;
        else
            prefabParent = transform;
        for (int i = 0; i < targetNumber; i++)
        {
            GameObject newObject = Instantiate(targetPrefab, prefabParent);
            float x = Random.Range(-bc.size.x, bc.size.x);
            float y = Random.Range(-bc.size.y, bc.size.y);
            float z = Random.Range(-bc.size.z, bc.size.z);
            newObject.transform.localPosition = new Vector3(x, y, z) / 2.0f;
        }
    }
}
