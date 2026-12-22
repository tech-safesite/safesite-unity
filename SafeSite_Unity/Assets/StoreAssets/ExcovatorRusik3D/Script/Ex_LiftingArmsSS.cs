using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex_LiftingArmsSS : MonoBehaviour
{
    public Ex_Controller mScript_A;
    public Ex_CarController mScript_B;
    public KeyCode upLiftArms = KeyCode.Mouse1;
    public KeyCode downLiftArms = KeyCode.Mouse0;
    public KeyCode leftLift = KeyCode.Alpha2;
    private bool leftLift_Bool = true;
    public KeyCode rightLift = KeyCode.Alpha3;
    private bool rightLift_Bool = true;
    private float floatLeft = 0;
    private float floatRight = 0;
    public float speed = 18;
    public float smooth = 1.2f;
    public Transform liftingArmsLeft;
    public Transform liftingArmsRight;
    public Transform piston_A_Left;
    public Transform piston_B_Left;
    public Transform piston_A_Right;
    public Transform piston_B_Right;
    public Transform detalLeft;
    public Transform detalRight;
    [Header("Lifting Mechanism")]
    public float leftMin = 0;
    public float leftMax = 0;
    public float rightMin = 0;
    public float rightMax = 0;
    [Header("Down Lifting Mechanism")]
    public float detalLeft_Min = 0;
    public float detalLeft_Max = 0;
    private float floatDetalLeft = 0;
    public float detalRight_Min = 0;
    public float detalRight_Max = 0;
    private float floatDetalRight = 0;
    private Transform _piston_A_Left;
    private Transform _piston_B_Left;
    private Transform _piston_A_Right;
    private Transform _piston_B_Right;
    public float pitchDump = 0.85f;

    void Start()
    {
        //Piston Left
//        GameObject p_AL = new GameObject("_Piston_A Left");
//        _piston_A_Left = p_AL.transform;
//        _piston_A_Left.SetParent(transform);
//        _piston_A_Left.localPosition = piston_A_Left.localPosition;
//        GameObject p_BL = new GameObject("_Piston_B Left");
//        _piston_B_Left = p_BL.transform;
//        _piston_B_Left.SetParent(liftingArmsLeft);
//        _piston_B_Left.localPosition = piston_B_Left.localPosition;
 //       //Piston Right
 //       GameObject p_AR = new GameObject("_Piston_A Right");
 //       _piston_A_Right = p_AR.transform;
 //       _piston_A_Right.SetParent(transform);
//        _piston_A_Right.localPosition = piston_A_Right.localPosition;
 //       GameObject p_BR = new GameObject("_Piston_B Right");
 //       _piston_B_Right = p_BR.transform;
 //       _piston_B_Right.SetParent(liftingArmsRight);
 //       _piston_B_Right.localPosition = piston_B_Right.localPosition;

//        _piston_A_Left.LookAt(_piston_B_Left.position, _piston_A_Left.up);
//        _piston_B_Left.LookAt(_piston_A_Left.position, _piston_B_Left.up);
 //       _piston_A_Right.LookAt(_piston_B_Right.position, _piston_A_Right.up);
 //       _piston_B_Right.LookAt(_piston_A_Right.position, _piston_B_Right.up);
 //       piston_A_Left.SetParent(_piston_A_Left);
 //       piston_B_Left.SetParent(_piston_B_Left);
 //       piston_A_Right.SetParent(_piston_A_Right);
 //       piston_B_Right.SetParent(_piston_B_Right);
    }
    void LateUpdate()
    {
 //       _piston_A_Left.LookAt(_piston_B_Left.position, _piston_A_Left.up);
//        _piston_B_Left.LookAt(_piston_A_Left.position, _piston_B_Left.up);
//        _piston_A_Right.LookAt(_piston_B_Right.position, _piston_A_Right.up);
//        _piston_B_Right.LookAt(_piston_A_Right.position, _piston_B_Right.up);
    }
    void Update()
    {
//        if (mScript_B.pover_Bool == false)
//        {
//            if (mScript_A.excavatorOn_Bool == true)
//            {
//                if (Input.GetKey(upLiftArms))
//                {
//                    if (leftLift_Bool == true)
//                    {
//                        floatLeft -= speed * Time.deltaTime;
//                        if (floatLeft > 71)
//                        {
//                            floatDetalLeft += speed * Time.deltaTime;
//                        }
//                    }
//                    if (rightLift_Bool == true)
//                    {
//                        floatRight += speed * Time.deltaTime;
//                        if (floatRight < -71)
//                        {
//                            floatDetalRight -= speed * Time.deltaTime;
//                        }
//                    }
//                    SoundPitchLiftingArm();
//                }
//                else if (Input.GetKey(downLiftArms))
//                {
//                    if (leftLift_Bool == true)
//                    {
//                        floatLeft += speed * Time.deltaTime;
//                        if (floatLeft > 71)
//                        {
 //                           floatDetalLeft -= speed * Time.deltaTime;
 //                       }
 //                   }
//                    if (rightLift_Bool == true)
//                    {
//                        floatRight -= speed * Time.deltaTime;
//                        if (floatRight < -71)
//                        {
//                            floatDetalRight += speed * Time.deltaTime;
//                        }
//                    }
//                    SoundPitchLiftingArm();
//                }
//                LiftArms();
//            }
//        }
    }
    public void LiftArms()
    {
        if (Input.GetKey(leftLift))
        {
            floatLeft = Mathf.Clamp(floatLeft, leftMin, leftMax);
            var left_L = Quaternion.AngleAxis(floatLeft, Vector3.forward);
            liftingArmsLeft.localRotation = Quaternion.Lerp(liftingArmsLeft.localRotation, left_L, Time.deltaTime * speed / smooth);
            leftLift_Bool = true;
     
            floatDetalLeft = Mathf.Clamp(floatDetalLeft, detalLeft_Min, detalLeft_Max);
            var dL = Quaternion.AngleAxis(floatDetalLeft, Vector3.forward);
            detalLeft.localRotation = Quaternion.Lerp(detalLeft.localRotation, dL, Time.deltaTime * speed / smooth);
        }
        else leftLift_Bool = false;

        if (Input.GetKey(rightLift))
        {
            floatRight = Mathf.Clamp(floatRight, rightMin, rightMax);
            var right_L = Quaternion.AngleAxis(floatRight, Vector3.forward);
            liftingArmsRight.localRotation = Quaternion.Lerp(liftingArmsRight.localRotation, right_L, Time.deltaTime * speed / smooth);
            rightLift_Bool = true;

            floatDetalRight = Mathf.Clamp(floatDetalRight, detalRight_Min, detalRight_Max);
            var dR = Quaternion.AngleAxis(floatDetalRight, Vector3.forward);
            detalRight.localRotation = Quaternion.Lerp(detalRight.localRotation, dR, Time.deltaTime * speed / smooth);
        }
        else rightLift_Bool = false;
    }
    public void SoundPitchLiftingArm()
    {
//        if (mScript_B != null)
//        {
 //           mScript_B.engineSound.pitch = Mathf.Lerp(mScript_B.engineSound.pitch, pitchDump, Time.deltaTime * 10);
//        }
    }
}
