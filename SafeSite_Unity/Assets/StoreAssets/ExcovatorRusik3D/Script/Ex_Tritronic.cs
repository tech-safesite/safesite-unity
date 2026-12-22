using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex_Tritronic : MonoBehaviour
{
    public KeyCode rotorUp = KeyCode.Q;
    public KeyCode rotorDown = KeyCode.E;
    public KeyCode pressed = KeyCode.LeftShift;
    public KeyCode rotorLeft = KeyCode.Z;
    public KeyCode rotorRight = KeyCode.X;
    public Transform rotor_A;
    public Transform rotor_B;
    public Transform pointConnecter1;
    public float speed = 0;
    public float smooth = 0;
    public float minRotor = 0;
    public float maxRotor = 0;
    private float floatRotor_A = 0;
    private float floatRotor_B = 0;
    [HideInInspector]
    public float timeEnambledCollider = 0;
    [HideInInspector]
    public Ex_Controller mScriptC;
    [HideInInspector]
    public Ex_Connections mScriptConnectic;
    private Ex_ConnectionsTritronic mScriptCT;

     void Start()
    {
        mScriptCT = gameObject.GetComponent<Ex_ConnectionsTritronic>();
    }
    void Update()
    {
        if (mScriptC != null)
        {
            if (mScriptC.excavatorOn_Bool == false)
            {
                if (Input.GetKey(rotorUp) && Input.GetKey(pressed))
                {
                    floatRotor_A -= speed * Time.deltaTime;
                    mScriptC.SoundPitchDump();
                }
                else if (Input.GetKey(rotorDown) && Input.GetKey(pressed))
                {
                    floatRotor_A += speed * Time.deltaTime;
                    mScriptC.SoundPitchDump();
                }
                if (Input.GetKey(rotorLeft))
                {
                    floatRotor_B -= speed * Time.deltaTime;
                    mScriptC.SoundPitchDump();
                }
                else if (Input.GetKey(rotorRight))
                {
                    floatRotor_B += speed * Time.deltaTime;
                    mScriptC.SoundPitchDump();
                }
                TritronicAnimation();
                TritronicAnimationRotation();
            }
            PanelDisplay();
        }
        if(rotor_B.GetComponent<BoxCollider>().enabled == false)
        {
            timeEnambledCollider -= Time.deltaTime;
            if(timeEnambledCollider < 0)
            {
                rotor_B.GetComponent<BoxCollider>().enabled = true;
                timeEnambledCollider = 1;
            }
        }
    }
    public void TritronicAnimation()
    {
        floatRotor_A = Mathf.Clamp(floatRotor_A, minRotor, maxRotor);
        var rotA = Quaternion.AngleAxis(floatRotor_A, Vector3.forward);
        rotor_A.localRotation = Quaternion.Lerp(rotor_A.localRotation, rotA, Time.deltaTime * speed / smooth);
    }
    public void TritronicAnimationRotation()
    {
        var cab = Quaternion.AngleAxis(floatRotor_B, Vector3.up);
        rotor_B.localRotation = Quaternion.Lerp(rotor_B.localRotation, cab, Time.deltaTime * speed / smooth);
    }
    public void PanelDisplay()
    {
        mScriptCT.textAngleTritronicA.text = rotor_A.localRotation.z.ToString("0.0");
        mScriptCT.textAngleTritronicB.text = rotor_B.localEulerAngles.y.ToString("0.0");
    }
}
