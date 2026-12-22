using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DEMOView : MonoBehaviour
{
    public Ex_CarController mScriptCar;
    public GameObject ex_BodyKit_A;
    public GameObject ex_BodyKit_B;
    public GameObject ex_Body_A;
    public GameObject ex_Body_B;
    public GameObject[] wheelBlackSmall;
    public GameObject[] wheelYelowSmall;
    public GameObject[] wheelBlackBig;
    public GameObject[] wheelYelowBig;
    public Light[] stopBody_A;
    public Light[] reversBody_A;
    public Light[] turnSignalBody_A;
    public ParticleSystem smokeBody_A;
    public ParticleSystem smokeBody_B;
    public Light[] stopBody_B;
    public Light[] reversBody_B;
    public Light[] turnSignalBody_B;
    public KeyCode wheel = KeyCode.Keypad1;
    private int next = 1;
    public KeyCode bodyKit = KeyCode.Keypad2;
    private bool bodyKit_Bool = true;
    public KeyCode body = KeyCode.Keypad3;
    private bool body_Bool = true;

     void Update()
    {
        if (Input.GetKeyDown(wheel))
        { 
            next ++;
            if (next == 5)
            {
                next = 1;
            }

            if(next == 1)
            {
                mScriptCar.wheelTransform[0] = wheelYelowSmall[0].transform;
                mScriptCar.wheelTransform[1] = wheelYelowSmall[1].transform;
                mScriptCar.wheelTransform[2] = wheelYelowSmall[2].transform;
                mScriptCar.wheelTransform[3] = wheelYelowSmall[3].transform;
                for(int i=0; i< wheelBlackBig.Length; i++)
                {
                    wheelBlackBig[i].SetActive(false);
                }
                for (int i = 0; i < wheelYelowSmall.Length; i++)
                {
                    wheelYelowSmall[i].SetActive(true);
                }
            }
            if(next == 2)
            {
                mScriptCar.wheelTransform[0] = wheelBlackSmall[0].transform;
                mScriptCar.wheelTransform[1] = wheelBlackSmall[1].transform;
                mScriptCar.wheelTransform[2] = wheelBlackSmall[2].transform;
                mScriptCar.wheelTransform[3] = wheelBlackSmall[3].transform;
                for (int i = 0; i < wheelYelowSmall.Length; i++)
                {
                    wheelYelowSmall[i].SetActive(false);
                }
                for (int i = 0; i < wheelYelowSmall.Length; i++)
                {
                    wheelBlackSmall[i].SetActive(true);
                }
            }
            if(next == 3)
            {
                mScriptCar.wheelTransform[0] = wheelYelowBig[0].transform;
                mScriptCar.wheelTransform[1] = wheelYelowBig[1].transform;
                mScriptCar.wheelTransform[2] = wheelYelowBig[2].transform;
                mScriptCar.wheelTransform[3] = wheelYelowBig[3].transform;
                for (int i = 0; i < wheelYelowSmall.Length; i++)
                {
                    wheelBlackSmall[i].SetActive(false);
                }
                for (int i = 0; i < wheelYelowSmall.Length; i++)
                {
                    wheelYelowBig[i].SetActive(true);
                }
            }
            if (next == 4)
            {
                mScriptCar.wheelTransform[0] = wheelBlackBig[0].transform;
                mScriptCar.wheelTransform[1] = wheelBlackBig[1].transform;
                mScriptCar.wheelTransform[2] = wheelBlackBig[2].transform;
                mScriptCar.wheelTransform[3] = wheelBlackBig[3].transform;
                for (int i = 0; i < wheelYelowSmall.Length; i++)
                {
                    wheelYelowBig[i].SetActive(false);
                }
                for (int i = 0; i < wheelYelowSmall.Length; i++)
                {
                    wheelBlackBig[i].SetActive(true);
                }
            }
        }
        if (Input.GetKeyDown(bodyKit))
        {
            if(bodyKit_Bool == true)
            {
                ex_BodyKit_A.SetActive(false);
                ex_BodyKit_B.SetActive(true);
                bodyKit_Bool = false;
            }
            else if(bodyKit_Bool == false)
            {
                ex_BodyKit_A.SetActive(true);
                ex_BodyKit_B.SetActive(false);
                bodyKit_Bool = true;
            }
        }
        if (Input.GetKeyDown(body))
        {
            if (body_Bool == true)
            {
                ex_Body_A.SetActive(false);
                ex_Body_B.SetActive(true);
                mScriptCar.smoke = smokeBody_B;
                smokeBody_B.Stop();
                mScriptCar._stop[0] = stopBody_B[0];
                mScriptCar._stop[1] = stopBody_B[1];
                mScriptCar.reverse[0] = reversBody_B[0];
                mScriptCar.reverse[1] = reversBody_B[1];
                mScriptCar.turnSignal[0] = turnSignalBody_B[0];
                mScriptCar.turnSignal[1] = turnSignalBody_B[1];
                body_Bool = false;
            }else if (body_Bool == false)
            {
                ex_Body_A.SetActive(true);
                ex_Body_B.SetActive(false);
                mScriptCar._stop[0] = stopBody_A[0];
                mScriptCar._stop[1] = stopBody_A[1];
                mScriptCar.reverse[0] = reversBody_A[0];
                mScriptCar.reverse[1] = reversBody_A[1];
                mScriptCar.turnSignal[0] = turnSignalBody_A[0];
                mScriptCar.turnSignal[1] = turnSignalBody_A[1];
                mScriptCar.smoke = smokeBody_A;
                smokeBody_A.Stop();
                body_Bool = true;
            }
        }
    }
}
