using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex_LiftingArms : MonoBehaviour
{
    [HideInInspector]
    public Ex_Controller mScript_A;
    [HideInInspector]
    public Ex_CarController mScript_B;
    [HideInInspector]
    public Ex_ConnectionBody mScript_C;
    public GameObject ex_P;
    public float mass = 210;
    public KeyCode upLiftArms = KeyCode.Mouse1;
    public KeyCode downLiftArms = KeyCode.Mouse0;
    public KeyCode leftLift = KeyCode.Alpha1;
    private bool leftLift_Bool = true;
    public KeyCode rightLift = KeyCode.Alpha2;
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
    [HideInInspector]
    public bool _block = false;
    private bool poverImage = true;
    public BoxCollider colEx_p;
    public MeshCollider _collider;
    [Header("Towbar")]
    public KeyCode towbarKey = KeyCode.M;
    [HideInInspector]
    public bool towbarBoolForward = true;
    [HideInInspector]
    public bool towbarBoolBack = true;
    private Transform towbarForward;
    private Transform towbarBack;

    void Start()
    {
        //Piston Left
        GameObject p_AL = new GameObject("_Piston_A Left");
        _piston_A_Left = p_AL.transform;
        _piston_A_Left.SetParent(transform);
        _piston_A_Left.localPosition = piston_A_Left.localPosition;
        GameObject p_BL = new GameObject("_Piston_B Left");
        _piston_B_Left = p_BL.transform;
        _piston_B_Left.SetParent(liftingArmsLeft);
        _piston_B_Left.localPosition = piston_B_Left.localPosition;
       //Piston Right
       GameObject p_AR = new GameObject("_Piston_A Right");
       _piston_A_Right = p_AR.transform;
       _piston_A_Right.SetParent(transform);
        _piston_A_Right.localPosition = piston_A_Right.localPosition;
       GameObject p_BR = new GameObject("_Piston_B Right");
       _piston_B_Right = p_BR.transform;
       _piston_B_Right.SetParent(liftingArmsRight);
       _piston_B_Right.localPosition = piston_B_Right.localPosition;
       _piston_A_Left.LookAt(_piston_B_Left.position, _piston_A_Left.up);
       _piston_B_Left.LookAt(_piston_A_Left.position, _piston_B_Left.up);
       _piston_A_Right.LookAt(_piston_B_Right.position, _piston_A_Right.up);
       _piston_B_Right.LookAt(_piston_A_Right.position, _piston_B_Right.up);
       piston_A_Left.SetParent(_piston_A_Left);
       piston_B_Left.SetParent(_piston_B_Left);
       piston_A_Right.SetParent(_piston_A_Right);
       piston_B_Right.SetParent(_piston_B_Right);
    }
    void LateUpdate()
    {
       _piston_A_Left.LookAt(_piston_B_Left.position, _piston_A_Left.up);
       _piston_B_Left.LookAt(_piston_A_Left.position, _piston_B_Left.up);
       _piston_A_Right.LookAt(_piston_B_Right.position, _piston_A_Right.up);
       _piston_B_Right.LookAt(_piston_A_Right.position, _piston_B_Right.up);
    }
    IEnumerator DestroyConsnce()
    {
        yield return new WaitForSeconds(0.3f);
        colEx_p.enabled = true;
    }
    void Update()
    {
        if (mScript_B != null)
        {
            if (mScript_B.pover_Bool == false && _block == true)
            {
                if (mScript_A.excavatorOn_Bool == true)
                {
                    if (Input.GetKey(upLiftArms))
                    {
                        if (leftLift_Bool == true)
                        {
                            floatLeft -= speed * Time.deltaTime;
                            if (floatLeft > 71)
                            {
                                floatDetalLeft += speed * Time.deltaTime;
                            }
                        }
                        if (rightLift_Bool == true)
                        {
                            floatRight += speed * Time.deltaTime;
                            if (floatRight < -71)
                            {
                                floatDetalRight -= speed * Time.deltaTime;
                            }
                        }
                        SoundPitchLiftingArm();
                    }
                    else if (Input.GetKey(downLiftArms))
                    {
                        if (leftLift_Bool == true)
                        {
                            floatLeft += speed * Time.deltaTime;
                            if (floatLeft > 71)
                            {
                                floatDetalLeft -= speed * Time.deltaTime;
                            }
                        }
                        if (rightLift_Bool == true)
                        {
                            floatRight -= speed * Time.deltaTime;
                            if (floatRight < -71)
                            {
                                floatDetalRight += speed * Time.deltaTime;
                            }
                        }
                        SoundPitchLiftingArm();
                    }
                    LiftArms();
                    AddTowbar();
                }
            }
        }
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
        if (mScript_B != null)
        {
           mScript_B.engineSound.pitch = Mathf.Lerp(mScript_B.engineSound.pitch, pitchDump, Time.deltaTime * 10);
        }
    }
    public void AddTowbar()
    {
        if (Input.GetKeyDown(towbarKey))
        {
            // Instantiate
            if (mScript_C.equipmentSwitch_Int == 1 && mScript_C.forwardEquipment.GetComponent<Ex_LiftingArms>() != null)
            {
                if (towbarBoolForward == true)
                {
                    GameObject instanceFor = Instantiate(Resources.Load("Towbar", typeof(GameObject))) as GameObject;
                    instanceFor.transform.SetParent(mScript_C.forwardEquipment);
                    instanceFor.transform.localPosition = new Vector3(0.007495409f, 0.02730603f, -0.3014208f);
                    instanceFor.transform.localRotation = Quaternion.Euler(0, 0, 0);
                    towbarForward = instanceFor.transform;
                    towbarBoolForward = false;
                }
                else if(towbarBoolForward == false)
                {
                    Destroy(towbarForward.gameObject);
                    towbarBoolForward = true;
                }
            }
            if (mScript_C.equipmentSwitch_Int == 2 && mScript_C.backEquipment.GetComponent<Ex_LiftingArms>() != null)
            {
                if (towbarBoolBack == true)
                {
                    GameObject instanceBak = Instantiate(Resources.Load("Towbar", typeof(GameObject))) as GameObject;
                    instanceBak.transform.SetParent(mScript_C.backEquipment);
                    instanceBak.transform.localPosition = new Vector3(0.01361034f, 0.02659155f, -0.2980742f);
                    instanceBak.transform.localRotation = Quaternion.Euler(0, 0, 0);
                    towbarBack = instanceBak.transform;
                    towbarBoolBack = false;
                }
                else if (towbarBoolBack == false)
                {
                    Destroy(towbarBack.gameObject);
                    towbarBoolBack = true;
                }
            }
        }
    }
    public void DestroyTowbar()  // Delete object if unhooking equipment____Ex_ConnectionBody
    {
        if(mScript_C.equipmentSwitch_Int == 1)
        {
            Destroy(towbarForward.gameObject);
            towbarBoolForward = true;
        }
        if (mScript_C.equipmentSwitch_Int == 2)
        {
            Destroy(towbarBack.gameObject);
            towbarBoolBack = true;
        }
    }
    public void StartPosition()
    {
        liftingArmsLeft.localRotation = Quaternion.Euler(0, 0, 0);
        liftingArmsRight.localRotation = Quaternion.Euler(0, 0, 0);
        detalLeft.localRotation = Quaternion.Euler(0, 0, 0);
        detalRight.localRotation = Quaternion.Euler(0, 0, 0);
    }
}
// GameObject instanceFor = Instantiate(Resources.Load("Towbar", typeof(GameObject))) as GameObject;
// instanceFor.transform.SetParent(mScript_C.forwardEquipment);
// instanceFor.transform.localPosition = new Vector3(0.007495409f, 0.02730603f, -0.3014208f);
// instanceFor.transform.localRotation = Quaternion.Euler(0, 180, 0);
// towbarForward = instanceFor.transform;

// GameObject instanceBak = Instantiate(Resources.Load("Towbar", typeof(GameObject))) as GameObject;
// instanceBak.transform.SetParent(mScript_C.backEquipment);
// instanceBak.transform.localPosition = new Vector3(0.01361034f, 0.02659155f, -0.2980742f);
// instanceBak.transform.localRotation = Quaternion.Euler(0, 0, 0);
// towbarBack = instanceBak.transform;
