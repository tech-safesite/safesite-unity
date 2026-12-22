using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex_UISpeed : MonoBehaviour
{
    static float minSpeed = 3f;
    static float maxSpeed = -241.65f;
    static Ex_UISpeed thisSpeed;

    void Start()
    {
        thisSpeed = this;
    }
    public static void ShowSpeed(float speed, float min, float max)
    {
        float s = Mathf.Lerp(minSpeed, maxSpeed, Mathf.InverseLerp(min, max, speed));
        thisSpeed.transform.eulerAngles = new Vector3(0, 0, s);
    }
}
