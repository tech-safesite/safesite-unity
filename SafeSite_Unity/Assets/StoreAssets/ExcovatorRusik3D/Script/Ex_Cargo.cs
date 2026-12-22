using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex_Cargo : MonoBehaviour
{
    public float massCargo = 0;
    public Transform pointHook1;
    public Transform pointHook2;
    public Transform pointHook3;
    public Transform pointHook4;

     void Start()
    {
        gameObject.GetComponent<Rigidbody>().mass = massCargo;
    }
    IEnumerator DestroyConstance()
    {
        yield return new WaitForSeconds(0.5f);
        DestroyImmediate(gameObject.GetComponent<ConstantForce>());
    }
}
