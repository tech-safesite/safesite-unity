using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class Ex_Hook : MonoBehaviour
{
    public Image cargoIcon;
    public Image cargoIcon2;
    private Ex_HookSetting mScriptHS;
    private Ex_Controller mScriptController;
    [HideInInspector]
    public Ex_Connections mScriptConnection;
    [HideInInspector]
    public Ex_ConnectionsTritronic mScriptCT;
    public KeyCode hangTheHook = KeyCode.N;
    [HideInInspector]
    public bool hangTheHook_Bool = true;  //Blocks hardware search
    public KeyCode connectedCargo = KeyCode.C;
    [HideInInspector]
    public bool connectedCargo_Bool = true;
    public Transform pointHookToArrow;
    [HideInInspector]
    public bool blockHook = true;
    [HideInInspector]
    public GameObject _cargoObj;
    [Header("Sets the length of the Hook cable")]
    public float offsetDistance = 1.5f;
    private bool isPlayerCoroutine = true;
    private float connectedAnchorCargo = 0;

    void Start()
    {
        mScriptController = gameObject.GetComponent<Ex_Controller>();
    }
    void Update()
    {
        _HangTheHook();
        if(mScriptController.excavatorOn_Bool == false)
        {
            if(mScriptConnection != null || mScriptCT != null)
            {
                blockHook = false;
            }
            else
            {
                blockHook = true;
            }
        }
        if(hangTheHook_Bool == false)
        {
            Debug.DrawRay(mScriptHS.hookDetal_A.transform.position, -Vector3.up * 10, Color.green);
            Ray rayH = new Ray(mScriptHS.hookDetal_A.transform.position, -Vector3.up);
            int layerCargo = (1 << 8);
            int layerIgnor = ~(1 << 2);
            int layerDump = (1 << 10);
            int layerLift = (1 << 11);
            RaycastHit hitH;
            if(Physics.Raycast(rayH,out hitH,30, layerIgnor))
            {
             mScriptHS.decayHookPoint.transform.position = hitH.point + hitH.normal * 0.01f;
             mScriptHS.decayHookPoint.rotation = Quaternion.LookRotation(-hitH.normal);
            }
            if (Physics.Raycast(rayH,out hitH, mScriptHS._offsetDistance + 0.2f, layerCargo | layerDump | layerLift))
            {
                cargoIcon.enabled = true;
                _cargoObj = hitH.collider.gameObject;
                connectedAnchorCargo = hitH.distance;
                if (isPlayerCoroutine == true)
                {
                    StartCoroutine("IconCargo");
                    isPlayerCoroutine = false;
                }
            }
            else
            {
                cargoIcon.enabled = false;
                StopCoroutine("IconCargo");
                cargoIcon2.enabled = false;
                isPlayerCoroutine = true;
            }
            if (Input.GetKeyDown(connectedCargo))
            {
                Cargo();
            }
        }
    }
    IEnumerator IconCargo()
    {
        while (true)
        {
            cargoIcon2.enabled = true;
            yield return new WaitForSeconds(0.3f);
            cargoIcon2.enabled = false;
            yield return new WaitForSeconds(0.3f);
        }
    }
    IEnumerator AddColliderHook()
    {
        yield return new WaitForSeconds(1.8f);
        mScriptHS.hookDetal_C1.GetComponent<BoxCollider>().enabled = true;
        mScriptHS.hookDetal_C2.GetComponent<BoxCollider>().enabled = true;
        mScriptHS.hookDetal_C3.GetComponent<BoxCollider>().enabled = true;
        mScriptHS.hookDetal_C4.GetComponent<BoxCollider>().enabled = true;
    }
    public void _HangTheHook()
    {
        if (mScriptController.excavatorOn_Bool == false)
        {
                if (Input.GetKeyDown(hangTheHook) && hangTheHook_Bool == true && blockHook == true)
                {
                    GameObject instance = Instantiate(Resources.Load("Hook", typeof(GameObject))) as GameObject;
                    instance.transform.SetParent(pointHookToArrow);
                    instance.transform.localPosition = new Vector3(-0.002f, -0.012f, 0.0045f);
                    instance.transform.rotation = pointHookToArrow.rotation;
                    mScriptHS = gameObject.GetComponentInChildren<Ex_HookSetting>();
                    mScriptHS.hookDetal_C1.SetParent(gameObject.GetComponent<Ex_Hook>().transform);
                    mScriptHS.hookDetal_C2.SetParent(gameObject.GetComponent<Ex_Hook>().transform);
                    mScriptHS.hookDetal_C3.SetParent(gameObject.GetComponent<Ex_Hook>().transform);
                    mScriptHS.hookDetal_C4.SetParent(gameObject.GetComponent<Ex_Hook>().transform);
                    SettingsConfigurableJoint();
                    gameObject.GetComponentInChildren<Ex_HookSetting>().mScriptContoller = mScriptController;
                    mScriptHS.mScriptHook = gameObject.GetComponent<Ex_Hook>();
                    hangTheHook_Bool = false;
                }
            else if (Input.GetKeyDown(hangTheHook) && hangTheHook_Bool == false && connectedCargo_Bool == true)
            {
                foreach (Transform child in pointHookToArrow)
                {
                    Destroy(child.gameObject);
                }
                Destroy(mScriptHS.hookDetal_C1.gameObject);
                Destroy(mScriptHS.hookDetal_C2.gameObject);
                Destroy(mScriptHS.hookDetal_C3.gameObject);
                Destroy(mScriptHS.hookDetal_C4.gameObject);
                cargoIcon.enabled = false;
                cargoIcon2.enabled = false;
                mScriptHS = null;
                hangTheHook_Bool = true;
            }
        }
    }
    public void SettingsConfigurableJoint()
    {
        mScriptHS.hookDetal_C1.GetComponent<ConfigurableJoint>().anchor = new Vector3(0, mScriptHS._offsetDistance, 0);
        mScriptHS.hookDetal_C2.GetComponent<ConfigurableJoint>().anchor = new Vector3(0, mScriptHS._offsetDistance, 0);
        mScriptHS.hookDetal_C3.GetComponent<ConfigurableJoint>().anchor = new Vector3(0, mScriptHS._offsetDistance, 0);
        mScriptHS.hookDetal_C4.GetComponent<ConfigurableJoint>().anchor = new Vector3(0, mScriptHS._offsetDistance, 0);
        mScriptHS.hookDetal_C1.GetComponent<ConfigurableJoint>().connectedAnchor = mScriptHS.pointConnectedAnchor.localPosition;
        mScriptHS.hookDetal_C2.GetComponent<ConfigurableJoint>().connectedAnchor = mScriptHS.pointConnectedAnchor.localPosition;
        mScriptHS.hookDetal_C3.GetComponent<ConfigurableJoint>().connectedAnchor = mScriptHS.pointConnectedAnchor.localPosition;
        mScriptHS.hookDetal_C4.GetComponent<ConfigurableJoint>().connectedAnchor = mScriptHS.pointConnectedAnchor.localPosition;
    }
    public void Cargo()
    {
        if(connectedCargo_Bool == true)
        {
            StopCoroutine("IconCargo");
            cargoIcon2.enabled = false;
            if (_cargoObj.GetComponent<ConstantForce>() != null)
            {
                DestroyImmediate(_cargoObj.GetComponent<ConstantForce>());
            }
            mScriptHS.hookDetal_C1.GetComponent<Rigidbody>().isKinematic = true;
            mScriptHS.hookDetal_C2.GetComponent<Rigidbody>().isKinematic = true;
            mScriptHS.hookDetal_C3.GetComponent<Rigidbody>().isKinematic = true;
            mScriptHS.hookDetal_C4.GetComponent<Rigidbody>().isKinematic = true;
            mScriptHS.hookDetal_C1.GetComponent<BoxCollider>().enabled = false;
            mScriptHS.hookDetal_C2.GetComponent<BoxCollider>().enabled = false;
            mScriptHS.hookDetal_C3.GetComponent<BoxCollider>().enabled = false;
            mScriptHS.hookDetal_C4.GetComponent<BoxCollider>().enabled = false;
            mScriptHS.hookDetal_C1.SetParent(_cargoObj.transform);
            mScriptHS.hookDetal_C2.SetParent(_cargoObj.transform);
            mScriptHS.hookDetal_C3.SetParent(_cargoObj.transform);
            mScriptHS.hookDetal_C4.SetParent(_cargoObj.transform);
            mScriptHS.hookDetal_C1.localPosition = _cargoObj.GetComponent<Ex_Cargo>().pointHook1.localPosition;
            mScriptHS.hookDetal_C2.localPosition = _cargoObj.GetComponent<Ex_Cargo>().pointHook2.localPosition;
            mScriptHS.hookDetal_C3.localPosition = _cargoObj.GetComponent<Ex_Cargo>().pointHook3.localPosition;
            mScriptHS.hookDetal_C4.localPosition = _cargoObj.GetComponent<Ex_Cargo>().pointHook4.localPosition;
            if (_cargoObj.GetComponent<Rigidbody>() == null)
            {
                _cargoObj.AddComponent<Rigidbody>();
            }
            _cargoObj.GetComponent<Rigidbody>().mass = _cargoObj.GetComponent<Ex_Cargo>().massCargo;
            _cargoObj.GetComponent<Rigidbody>().linearDamping = 2;
            ConfigurableJoint jointC = _cargoObj.AddComponent<ConfigurableJoint>();
            jointC.xMotion = ConfigurableJointMotion.Locked;
            jointC.yMotion = ConfigurableJointMotion.Limited;
            jointC.zMotion = ConfigurableJointMotion.Locked;
            jointC.angularYMotion = ConfigurableJointMotion.Locked;
            jointC.connectedBody = mScriptHS.gameObject.GetComponent<Rigidbody>();
            jointC.autoConfigureConnectedAnchor = false;
            jointC.anchor = new Vector3(0, connectedAnchorCargo, 0);
            jointC.connectedAnchor = new Vector3(0, 0, 0);
            _cargoObj.layer = 2;
            if(_cargoObj.GetComponentInChildren<Ex_Dump>()!=null)
            {
                _cargoObj.GetComponentInChildren<Ex_Dump>().dump.gameObject.layer = 2;
                _cargoObj.GetComponentInChildren<Ex_Dump>().ex_P.layer = 2;
                _cargoObj.GetComponentInChildren<Ex_Dump>().colEx_p.gameObject.layer = 2;
                _cargoObj.GetComponentInChildren<Ex_Dump>().detal.gameObject.layer = 2;
            }
            if (_cargoObj.GetComponentInChildren<Ex_LiftingArms>() != null)
            {
                _cargoObj.GetComponentInChildren<Ex_LiftingArms>().gameObject.layer = 2;
                _cargoObj.GetComponentInChildren<Ex_LiftingArms>().ex_P.layer = 2;
                _cargoObj.GetComponentInChildren<Ex_LiftingArms>().colEx_p.gameObject.layer = 2;
                _cargoObj.GetComponentInChildren<Ex_LiftingArms>()._collider.gameObject.layer = 2;
            }
            cargoIcon.enabled = false;
            connectedCargo_Bool = false;
        }
        else if(connectedCargo_Bool == false)
        {
            DestroyImmediate(_cargoObj.GetComponent<ConfigurableJoint>());
            _cargoObj.GetComponent<Rigidbody>().linearDamping = 0;
            _cargoObj.AddComponent<ConstantForce>();
            _cargoObj.GetComponent<ConstantForce>().force = new Vector3(0, -0.2f, 0);
            if (_cargoObj.GetComponentInChildren<Ex_Dump>() == null || _cargoObj.GetComponentInChildren<Ex_LiftingArms>() == null)
            {
                _cargoObj.layer = 8;
            }
            if (_cargoObj.GetComponentInChildren<Ex_Dump>() != null)
            {
                _cargoObj.layer = 11;
                _cargoObj.GetComponentInChildren<Ex_Dump>().dump.gameObject.layer = 0;
                _cargoObj.GetComponentInChildren<Ex_Dump>().ex_P.layer = 0;
                _cargoObj.GetComponentInChildren<Ex_Dump>().colEx_p.gameObject.layer = 0;
                _cargoObj.GetComponentInChildren<Ex_Dump>().detal.gameObject.layer = 0;
            }
            if (_cargoObj.GetComponentInChildren<Ex_LiftingArms>() != null)
            {
                _cargoObj.GetComponentInChildren<Ex_LiftingArms>().gameObject.layer = 10;
                _cargoObj.GetComponentInChildren<Ex_LiftingArms>().ex_P.layer = 0;
                _cargoObj.GetComponentInChildren<Ex_LiftingArms>().colEx_p.gameObject.layer = 0;
                _cargoObj.GetComponentInChildren<Ex_LiftingArms>()._collider.gameObject.layer = 0;
            }
            mScriptHS.hookDetal_C1.SetParent(gameObject.GetComponentInParent<Ex_CarController>().transform);
            mScriptHS.hookDetal_C2.SetParent(gameObject.GetComponentInParent<Ex_CarController>().transform);
            mScriptHS.hookDetal_C3.SetParent(gameObject.GetComponentInParent<Ex_CarController>().transform);
            mScriptHS.hookDetal_C4.SetParent(gameObject.GetComponentInParent<Ex_CarController>().transform);
            StartCoroutine("AddColliderHook");
            mScriptHS.hookDetal_C1.GetComponent<Rigidbody>().isKinematic = false;
            mScriptHS.hookDetal_C2.GetComponent<Rigidbody>().isKinematic = false;
            mScriptHS.hookDetal_C3.GetComponent<Rigidbody>().isKinematic = false;
            mScriptHS.hookDetal_C4.GetComponent<Rigidbody>().isKinematic = false;
            _cargoObj.GetComponent<Ex_Cargo>().StartCoroutine("DestroyConstance");
            _cargoObj = null;
            connectedCargo_Bool = true;
        }
    }
}
