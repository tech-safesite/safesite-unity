using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class Ex_ConnectionBody : MonoBehaviour
{
    private Ex_Controller mScriptController;
    private Ex_CarController mScriptCar;
    public KeyCode connection = KeyCode.B;
    public KeyCode disconected = KeyCode.N;
    public KeyCode equipmentSwitch = KeyCode.V;
    [HideInInspector]
    public int equipmentSwitch_Int = 1;
    [Header("Turning off the icon")]
    public float offIconTimer = 0;
    private float offTimer = 0;
    [HideInInspector]
    public bool equipmentSwitch_Bool = true;
    public float distanceRay = 2.5f;
    public Image liftArmPosition_A;
    public Image liftArmPosition_B;
    public Image dumpPosition_A;
    public Image dumpPosition_B;
    public Image connectionBody_A;
    public Image connectionBody_B;
    public Image activeIconForward;
    public Image activeIconBack;
    private bool isPlayerCoroutine = true;
    private Transform rayPoint;
    private Ray _RayBody;
    private int checkPositionConnected = 0;
    private GameObject equipmentBody;
    [HideInInspector]
    public Transform forwardEquipment;
    [HideInInspector]
    public Transform backEquipment;
    public GameObject detaliForward;
    public GameObject detaliBack;
    private bool blockForRay = true;
    private bool dlockBackRay = true;
    [HideInInspector]
    public Image forBodiIcon;
    [HideInInspector]
    public Image backBodyIcon;

    void Start()
    {
        mScriptCar = this.gameObject.GetComponent<Ex_CarController>();
        mScriptController = this.gameObject.GetComponent<Ex_Controller>();
        GameObject _ray = new GameObject("RayBody");
        rayPoint = _ray.transform;
        rayPoint.SetParent(transform);
        rayPoint.localPosition = new Vector3(0, -0.4f, 0);
        Ray f = new Ray(rayPoint.transform.position, transform.TransformDirection(Vector3.forward));
        Ray b = new Ray(rayPoint.transform.position, transform.TransformDirection(-Vector3.forward));
        RaycastHit hitF;
        int layerLiftingArms = (1 << 10);
        int layerDump = (1 << 11);
        if (gameObject.GetComponentInChildren<Ex_Dump>() != null || gameObject.GetComponentInChildren<Ex_LiftingArms>() != null)
        {
            if (Physics.Raycast(f, out hitF, distanceRay, layerDump | layerLiftingArms))
            {
                if (hitF.collider.GetComponent<Ex_Dump>() != null)
                {
                    hitF.collider.GetComponent<Ex_Dump>().mScript_A = mScriptController;
                    hitF.collider.GetComponent<Ex_Dump>().mScript_B = mScriptCar;
                    hitF.collider.GetComponent<Ex_Dump>().mScript_C = gameObject.GetComponent<Ex_ConnectionBody>();
                    forBodiIcon = dumpPosition_A;
                    detaliForward.SetActive(true);
                    blockForRay = false;
                    forwardEquipment = hitF.collider.transform;
                    DestroyImmediate(forwardEquipment.GetComponent<Rigidbody>());
                    forwardEquipment.GetComponent<Ex_Dump>().ex_P.SetActive(false);
                    if (forwardEquipment.GetComponent<Ex_Dump>().colEx_p.enabled == true)
                    {
                        forwardEquipment.GetComponent<Ex_Dump>().colEx_p.enabled = false;
                    }
                    forwardEquipment.gameObject.layer = 2;
                }
                if (hitF.collider.GetComponent<Ex_LiftingArms>() != null)
                {
                    hitF.collider.GetComponent<Ex_LiftingArms>().mScript_A = mScriptController;
                    hitF.collider.GetComponent<Ex_LiftingArms>().mScript_B = mScriptCar;
                    hitF.collider.GetComponent<Ex_LiftingArms>().mScript_C = gameObject.GetComponent<Ex_ConnectionBody>();
                    forBodiIcon = liftArmPosition_A;
                    detaliForward.SetActive(true);
                    blockForRay = false;
                    forwardEquipment = hitF.collider.transform;
                    DestroyImmediate(forwardEquipment.GetComponent<Rigidbody>());
                    forwardEquipment.GetComponent<Ex_LiftingArms>().ex_P.SetActive(false);
                    if (forwardEquipment.GetComponent<Ex_LiftingArms>().colEx_p.enabled == true)
                    {
                        forwardEquipment.GetComponent<Ex_LiftingArms>().colEx_p.enabled = false;
                    }
                    forwardEquipment.gameObject.layer = 2;
                }
            }
            if (Physics.Raycast(b, out hitF, distanceRay, layerDump | layerLiftingArms))
            {
                if (hitF.collider.GetComponent<Ex_Dump>() != null)
                {
                    hitF.collider.GetComponent<Ex_Dump>().mScript_A = mScriptController;
                    hitF.collider.GetComponent<Ex_Dump>().mScript_B = mScriptCar;
                    hitF.collider.GetComponent<Ex_Dump>().mScript_C = gameObject.GetComponent<Ex_ConnectionBody>();
                    backBodyIcon = dumpPosition_B;
                    detaliBack.SetActive(true);
                    dlockBackRay = false;
                    backEquipment = hitF.collider.transform;
                    DestroyImmediate(backEquipment.GetComponent<Rigidbody>());
                    backEquipment.GetComponent<Ex_Dump>().ex_P.SetActive(false);
                    if (backEquipment.GetComponent<Ex_Dump>().colEx_p.enabled == true)
                    {
                        backEquipment.GetComponent<Ex_Dump>().colEx_p.enabled = false;
                    }
                    backEquipment.gameObject.layer = 2;
                }
                if (hitF.collider.GetComponent<Ex_LiftingArms>() != null)
                {
                    hitF.collider.GetComponent<Ex_LiftingArms>().mScript_A = mScriptController;
                    hitF.collider.GetComponent<Ex_LiftingArms>().mScript_B = mScriptCar;
                    hitF.collider.GetComponent<Ex_LiftingArms>().mScript_C = gameObject.GetComponent<Ex_ConnectionBody>();
                    backBodyIcon = liftArmPosition_B;
                    detaliBack.SetActive(true);
                    dlockBackRay = false;
                    backEquipment = hitF.collider.transform;
                    DestroyImmediate(backEquipment.GetComponent<Rigidbody>());
                    backEquipment.GetComponent<Ex_LiftingArms>().ex_P.SetActive(false);
                    if (backEquipment.GetComponent<Ex_LiftingArms>().colEx_p.enabled == true)
                    {
                        backEquipment.GetComponent<Ex_LiftingArms>().colEx_p.enabled = false;
                    }
                    backEquipment.gameObject.layer = 2;
                }
            }
        }
    }
    void Update()
    {
        if (mScriptCar.pover_Bool == false && mScriptCar.mScriptCont.excavatorOn_Bool == true)
        {
            RayBody();
            DisconectedEquipment();
        }
    }
    IEnumerator IconConnected()
    {
        while (true)
        {
            connectionBody_B.enabled = true;
            yield return new WaitForSeconds(0.3f);
            connectionBody_B.enabled = false;
            yield return new WaitForSeconds(0.3f);
        }
    }
     void FixedUpdate()
    {
        
    }
    private void RayBody()
    {
        if (mScriptCar.m_Vertical > 0 && blockForRay == true)
        {
            _RayBody = new Ray(rayPoint.transform.position, transform.TransformDirection(Vector3.forward));
            checkPositionConnected = 1;
        }
        if(mScriptCar.m_Vertical < 0 && dlockBackRay == true)
        {
            _RayBody = new Ray(rayPoint.transform.position, transform.TransformDirection(-Vector3.forward));
            checkPositionConnected = 2;
        }  
        RaycastHit hitF;
        int layerLiftingArms = (1 << 10);
        int layerDump = (1 << 11);
        if (Physics.Raycast(_RayBody, out hitF, distanceRay, layerDump | layerLiftingArms))
        {
            connectionBody_A.enabled = true;
            equipmentBody = hitF.collider.gameObject;
            if (isPlayerCoroutine == true)
            {
                StartCoroutine("IconConnected");
            }
            isPlayerCoroutine = false;
        }
        else
        {
            connectionBody_A.enabled = false;
            connectionBody_B.enabled = false;
            StopCoroutine("IconConnected");
            isPlayerCoroutine = true;
            equipmentBody = null;
        }
        if(connectionBody_A.enabled == true)
        {
            if(Input.GetKeyDown(connection))
            {
                DestroyImmediate(equipmentBody.GetComponent<Rigidbody>());
                equipmentBody.transform.SetParent(transform);
                if (checkPositionConnected == 1)
                {
                    if (equipmentBody.GetComponent<Ex_Dump>() != null)
                    {
                        equipmentBody.transform.localPosition = new Vector3(-0.0003447533f, -0.001999616f, 1.552f);
                        equipmentBody.transform.localRotation = Quaternion.Euler(0,0,0);
                        equipmentBody.GetComponent<Ex_Dump>().ex_P.SetActive(false);
                        equipmentBody.GetComponent<Ex_Dump>().mScript_A = mScriptController;
                        equipmentBody.GetComponent<Ex_Dump>().mScript_B = mScriptCar;
                        equipmentBody.GetComponent<Ex_Dump>().mScript_C = gameObject.GetComponent<Ex_ConnectionBody>();
                        equipmentBody.GetComponent<Ex_Dump>().colEx_p.enabled = false;
                        forBodiIcon = dumpPosition_A;
                        forBodiIcon.enabled = true;
                    }
                    if (equipmentBody.GetComponent<Ex_LiftingArms>() != null)
                    {
                        equipmentBody.transform.localPosition = new Vector3(-0.007344723f, -0.263f, 1.838f);
                        equipmentBody.transform.localRotation = Quaternion.Euler(0, 180, 0);
                        equipmentBody.GetComponent<Ex_LiftingArms>().ex_P.SetActive(false);
                        equipmentBody.GetComponent<Ex_LiftingArms>().mScript_A = mScriptController;
                        equipmentBody.GetComponent<Ex_LiftingArms>().mScript_B = mScriptCar;
                        equipmentBody.GetComponent<Ex_LiftingArms>().mScript_C = gameObject.GetComponent<Ex_ConnectionBody>();
                        equipmentBody.GetComponent<Ex_LiftingArms>().colEx_p.enabled = false;
                        forBodiIcon = liftArmPosition_A;
                        forBodiIcon.enabled = true;
                    }
                    detaliForward.SetActive(true);
                    blockForRay = false;
                    forwardEquipment = equipmentBody.transform;
                }
                if (checkPositionConnected == 2)
                {
                    if (equipmentBody.GetComponent<Ex_Dump>() != null)
                    {
                        equipmentBody.transform.localPosition = new Vector3(-0.0003447533f, -0.002f, -1.48f);
                        equipmentBody.transform.localRotation = Quaternion.Euler(0, 180, 0);
                        equipmentBody.GetComponent<Ex_Dump>().ex_P.SetActive(false);
                        equipmentBody.GetComponent<Ex_Dump>().mScript_A = mScriptController;
                        equipmentBody.GetComponent<Ex_Dump>().mScript_B = mScriptCar;
                        equipmentBody.GetComponent<Ex_Dump>().mScript_C = gameObject.GetComponent<Ex_ConnectionBody>();
                        equipmentBody.GetComponent<Ex_Dump>().colEx_p.enabled = false;
                        backBodyIcon = dumpPosition_B;
                        backBodyIcon.enabled = true;
                    }
                    if (equipmentBody.GetComponent<Ex_LiftingArms>() != null)
                    {
                        equipmentBody.transform.localPosition = new Vector3(-0.007344723f, -0.2631005f, -1.7645f);
                        equipmentBody.transform.localRotation = Quaternion.Euler(0, 0, 0);
                        equipmentBody.GetComponent<Ex_LiftingArms>().ex_P.SetActive(false);
                        equipmentBody.GetComponent<Ex_LiftingArms>().mScript_A = mScriptController;
                        equipmentBody.GetComponent<Ex_LiftingArms>().mScript_B = mScriptCar;
                        equipmentBody.GetComponent<Ex_LiftingArms>().mScript_C = gameObject.GetComponent<Ex_ConnectionBody>();
                        equipmentBody.GetComponent<Ex_LiftingArms>().colEx_p.enabled = false;
                        backBodyIcon = liftArmPosition_B;
                        backBodyIcon.enabled = true;
                    }
                    detaliBack.SetActive(true);
                    dlockBackRay = false;
                    backEquipment = equipmentBody.transform;
                }
                equipmentBody.layer = 2;
            }
        }
        //Equipment switch
        if (Input.GetKeyDown(equipmentSwitch) && equipmentSwitch_Bool == true)
        {
            activeIconForward.enabled = true;
            activeIconBack.enabled = false;
            offTimer = offIconTimer;
            equipmentSwitch_Bool = false;
            equipmentSwitch_Int = 1;
            if (forwardEquipment != null)
            {
                if (forwardEquipment.GetComponent<Ex_Dump>() != null)
                {
                    forwardEquipment.GetComponent<Ex_Dump>()._block = true;
                }
                if (forwardEquipment.GetComponent<Ex_LiftingArms>() != null)
                {
                    forwardEquipment.GetComponent<Ex_LiftingArms>()._block = true;
                }
            }
            if (backEquipment != null)
            {
                if (backEquipment.GetComponent<Ex_Dump>() != null)
                {
                    backEquipment.GetComponent<Ex_Dump>()._block = false;
                }
                if (backEquipment.GetComponent<Ex_LiftingArms>() != null)
                {
                    backEquipment.GetComponent<Ex_LiftingArms>()._block = false;
                }
            }
        }
        else if(Input.GetKeyDown(equipmentSwitch) && equipmentSwitch_Bool == false)
        {
            activeIconBack.enabled = true;
            activeIconForward.enabled = false;
            offTimer = offIconTimer;
            equipmentSwitch_Bool = true;
            equipmentSwitch_Int = 2;
            if (backEquipment != null)
            {
                if (backEquipment.GetComponent<Ex_Dump>() != null)
                {
                    backEquipment.GetComponent<Ex_Dump>()._block = true;
                }
                if (backEquipment.GetComponent<Ex_LiftingArms>() != null)
                {
                    backEquipment.GetComponent<Ex_LiftingArms>()._block = true;
                }
            }
            if (forwardEquipment != null)
            {
                if (forwardEquipment.GetComponent<Ex_Dump>() != null)
                {
                    forwardEquipment.GetComponent<Ex_Dump>()._block = false;
                }
                if (forwardEquipment.GetComponent<Ex_LiftingArms>() != null)
                {
                    forwardEquipment.GetComponent<Ex_LiftingArms>()._block = false;
                }
            }
        }
        if(activeIconForward.enabled == true || activeIconBack.enabled == true)
        {
            offTimer -= Time.deltaTime;
        }
        if(offTimer < 0.1f)
        {
            activeIconForward.enabled = false;
            activeIconBack.enabled = false;
        }
    }
    public void DisconectedEquipment()
    {
        if (Input.GetKeyDown(disconected))
        {
            if (equipmentSwitch_Int == 1 && detaliForward.activeInHierarchy == true)
            {
                forwardEquipment.parent = null;
                detaliForward.SetActive(false);
                blockForRay = true;
                forwardEquipment.gameObject.AddComponent<Rigidbody>();
                forwardEquipment.GetComponent<Rigidbody>().AddForce(0, 1, 108);
                if (forwardEquipment.GetComponent<Ex_Dump>() != null)
                {
                    forwardEquipment.GetComponent<Ex_Dump>().ex_P.SetActive(true);
                    forwardEquipment.gameObject.layer = 11;
                    forwardEquipment.gameObject.GetComponent<Rigidbody>().mass = forwardEquipment.GetComponent<Ex_Dump>().mass;
                    forwardEquipment.GetComponent<Ex_Dump>().mScript_A = null;
                    forwardEquipment.GetComponent<Ex_Dump>().mScript_B = null;
                    forwardEquipment.GetComponent<Ex_Dump>().mScript_C = null;
                    forwardEquipment.GetComponent<Ex_Dump>().StartCoroutine("DestroyConsnce");
                    forwardEquipment.GetComponent<Ex_Dump>().StartPosition();
                }
                if (forwardEquipment.GetComponent<Ex_LiftingArms>() != null)
                {
                    forwardEquipment.GetComponent<Ex_LiftingArms>().ex_P.SetActive(true);
                    forwardEquipment.gameObject.layer = 10;
                    forwardEquipment.gameObject.GetComponent<Rigidbody>().mass = forwardEquipment.GetComponent<Ex_LiftingArms>().mass;
                    if (forwardEquipment.GetComponent<Ex_LiftingArms>().towbarBoolForward == false)
                    {
                        forwardEquipment.GetComponent<Ex_LiftingArms>().DestroyTowbar();
                    }
                    forwardEquipment.GetComponent<Ex_LiftingArms>().mScript_A = null;
                    forwardEquipment.GetComponent<Ex_LiftingArms>().mScript_B = null;
                    forwardEquipment.GetComponent<Ex_LiftingArms>().mScript_C = null;
                    forwardEquipment.GetComponent<Ex_LiftingArms>().StartCoroutine("DestroyConsnce");
                    forwardEquipment.GetComponent<Ex_LiftingArms>().StartPosition();
                }
                forwardEquipment = null;
                forBodiIcon.enabled = false;
                forBodiIcon = null;
            }
            if (equipmentSwitch_Int == 2 && detaliBack.activeInHierarchy == true)
            {
                backEquipment.parent = null;
                detaliBack.SetActive(false);
                dlockBackRay = true;
                backEquipment.gameObject.AddComponent<Rigidbody>();
                backEquipment.GetComponent<Rigidbody>().AddForce(0, 1, -108);
                if (backEquipment.GetComponent<Ex_Dump>() != null)
                {
                    backEquipment.GetComponent<Ex_Dump>().ex_P.SetActive(true);
                    backEquipment.gameObject.layer = 11;
                    backEquipment.gameObject.GetComponent<Rigidbody>().mass = backEquipment.GetComponent<Ex_Dump>().mass;
                    backEquipment.GetComponent<Ex_Dump>().mScript_A = null;
                    backEquipment.GetComponent<Ex_Dump>().mScript_B = null;
                    backEquipment.GetComponent<Ex_Dump>().mScript_C = null;
                    backEquipment.GetComponent<Ex_Dump>().StartCoroutine("DestroyConsnce");
                    backEquipment.GetComponent<Ex_Dump>().StartPosition();
                }
                if (backEquipment.GetComponent<Ex_LiftingArms>() != null)
                {
                    backEquipment.GetComponent<Ex_LiftingArms>().ex_P.SetActive(true);
                    backEquipment.gameObject.layer = 10;
                    backEquipment.gameObject.GetComponent<Rigidbody>().mass = backEquipment.GetComponent<Ex_LiftingArms>().mass;
                    if (backEquipment.GetComponent<Ex_LiftingArms>().towbarBoolBack == false)
                    {
                        backEquipment.GetComponent<Ex_LiftingArms>().DestroyTowbar();
                    }
                    backEquipment.GetComponent<Ex_LiftingArms>().mScript_A = null;
                    backEquipment.GetComponent<Ex_LiftingArms>().mScript_B = null;
                    backEquipment.GetComponent<Ex_LiftingArms>().mScript_C = null;
                    backEquipment.GetComponent<Ex_LiftingArms>().StartCoroutine("DestroyConsnce");
                    backEquipment.GetComponent<Ex_LiftingArms>().StartPosition();
                }
                backEquipment = null;
                backBodyIcon.enabled = false;
                backBodyIcon = null;
            }
        }
    }
}

