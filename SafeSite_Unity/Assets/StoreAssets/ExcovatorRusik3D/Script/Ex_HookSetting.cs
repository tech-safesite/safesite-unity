using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex_HookSetting : MonoBehaviour
{
    [HideInInspector]
    public Ex_Hook mScriptHook;
    [HideInInspector]
    public Ex_Controller mScriptContoller;
    public float cableStart = 0.037f;
    public float cableEnd = 0.037f;
    public Material lineMaterial;
    public Transform hookDetal_A;
    private Transform _hookDetal_A;
    public Transform hookDetal_B1;
    public Transform hookDetal_B2;
    public Transform hookDetal_B3;
    public Transform hookDetal_B4;
    private Transform _hookDetal_B1;
    private Transform _hookDetal_B2;
    private Transform _hookDetal_B3;
    private Transform _hookDetal_B4;
    public Transform hookDetal_C1;
    public Transform hookDetal_C2;
    public Transform hookDetal_C3;
    public Transform hookDetal_C4;
    public Transform pointConnectedAnchor;
    public Transform pointLineRendererB1;
    public Transform pointLineRendererB2;
    public Transform pointLineRendererB3;
    public Transform pointLineRendererB4;
    public Transform decayHookPoint;
    private LineRenderer line_B1;
    private LineRenderer line_B2;
    private LineRenderer line_B3;
    private LineRenderer line_B4;
    [HideInInspector]
    public ConfigurableJoint joint_C1;
    [HideInInspector]
    public ConfigurableJoint joint_C2;
    [HideInInspector]
    public ConfigurableJoint joint_C3;
    [HideInInspector]
    public ConfigurableJoint joint_C4;
    [HideInInspector]
    public float _offsetDistance = 0;


    void Start()
    {
        line_B1 = pointLineRendererB1.GetComponent<LineRenderer>();
        line_B2 = pointLineRendererB2.GetComponent<LineRenderer>();
        line_B3 = pointLineRendererB3.GetComponent<LineRenderer>();
        line_B4 = pointLineRendererB4.GetComponent<LineRenderer>();
        joint_C1 = hookDetal_C1.GetComponent<ConfigurableJoint>();
        joint_C2 = hookDetal_C2.GetComponent<ConfigurableJoint>();
        joint_C3 = hookDetal_C3.GetComponent<ConfigurableJoint>();
        joint_C4 = hookDetal_C4.GetComponent<ConfigurableJoint>();
        GameObject _A = new GameObject("PointHookDetal_A");
        _hookDetal_A = _A.transform;
        _hookDetal_A.SetParent(transform);
        _hookDetal_A.localPosition = hookDetal_A.localPosition;

        GameObject _b1 = new GameObject("PointHookDetal_B1");
        _hookDetal_B1 = _b1.transform;
        _hookDetal_B1.SetParent(hookDetal_A);
        _hookDetal_B1.localPosition = hookDetal_B1.localPosition;
        GameObject _b2 = new GameObject("PointHookDetal_B2");
        _hookDetal_B2 = _b2.transform;
        _hookDetal_B2.SetParent(hookDetal_A);
        _hookDetal_B2.localPosition = hookDetal_B2.localPosition;
        GameObject _b3 = new GameObject("PointHookDetal_B3");
        _hookDetal_B3 = _b3.transform;
        _hookDetal_B3.SetParent(hookDetal_A);
        _hookDetal_B3.localPosition = hookDetal_B3.localPosition;
        GameObject _b4 = new GameObject("PointHookDetal_B4");
        _hookDetal_B4 = _b4.transform;
        _hookDetal_B4.SetParent(hookDetal_A);
        _hookDetal_B4.localPosition = hookDetal_B4.localPosition;

        _hookDetal_B1.LookAt(hookDetal_C1.position, _hookDetal_B1.up);
        _hookDetal_B2.LookAt(hookDetal_C2.position, _hookDetal_B2.up);
        _hookDetal_B3.LookAt(hookDetal_C3.position, _hookDetal_B3.up);
        _hookDetal_B4.LookAt(hookDetal_C4.position, _hookDetal_B4.up);
        hookDetal_B1.SetParent(_hookDetal_B1);
        hookDetal_B2.SetParent(_hookDetal_B2);
        hookDetal_B3.SetParent(_hookDetal_B3);
        hookDetal_B4.SetParent(_hookDetal_B4);
        _hookDetal_A.LookAt(hookDetal_C4.position, _hookDetal_A.up);
        hookDetal_A.SetParent(_hookDetal_A);
        decayHookPoint.localScale = new Vector3(0.56f, 0.56f, 0.56f);
    }
     void LateUpdate()
    {
        LineRendererHook();
        _hookDetal_B1.LookAt(hookDetal_C1.position, _hookDetal_B1.up);
        _hookDetal_B2.LookAt(hookDetal_C2.position, _hookDetal_B2.up);
        _hookDetal_B3.LookAt(hookDetal_C3.position, _hookDetal_B3.up);
        _hookDetal_B4.LookAt(hookDetal_C4.position, _hookDetal_B4.up);
        if (mScriptHook != null)
        {
            if (mScriptHook.connectedCargo_Bool == false)
            {
                _hookDetal_A.LookAt(mScriptHook._cargoObj.transform.position, _hookDetal_A.up);
            }
        }
        else
        {
            _hookDetal_A.LookAt(hookDetal_C4.position, _hookDetal_A.up);
        }
    }
     void Update()
    {
        if (mScriptContoller.checkDistance < mScriptHook.offsetDistance)
        {
            _offsetDistance = mScriptContoller.checkDistance;
        }
        else _offsetDistance = mScriptHook.offsetDistance;
    }
    void FixedUpdate()
    {  
        SoftJointLimit sl = new SoftJointLimit();
        sl.limit = _offsetDistance;
        hookDetal_C1.GetComponent<ConfigurableJoint>().linearLimit = sl;
        hookDetal_C2.GetComponent<ConfigurableJoint>().linearLimit = sl;
        hookDetal_C3.GetComponent<ConfigurableJoint>().linearLimit = sl;
        hookDetal_C4.GetComponent<ConfigurableJoint>().linearLimit = sl;
    }
    public void LineRendererHook()
    {
        Vector3[] line1A = new Vector3[2];
        line1A[0] = new Vector3(pointLineRendererB1.position.x, pointLineRendererB1.position.y, pointLineRendererB1.position.z);
        line1A[1] = new Vector3(hookDetal_C1.position.x, hookDetal_C1.position.y, hookDetal_C1.position.z);
        line_B1.positionCount = line1A.Length;
        line_B1.SetPositions(line1A);
        line_B1.material = lineMaterial;
        line_B1.startWidth = cableStart;
        line_B1.endWidth = cableEnd;
        Vector3[] line2A = new Vector3[2];
        line2A[0] = new Vector3(pointLineRendererB2.position.x, pointLineRendererB2.position.y, pointLineRendererB2.position.z);
        line2A[1] = new Vector3(hookDetal_C2.position.x, hookDetal_C2.position.y, hookDetal_C2.position.z);
        line_B2.positionCount = line2A.Length;
        line_B2.SetPositions(line2A);
        line_B2.material = lineMaterial;
        line_B2.startWidth = cableStart;
        line_B2.endWidth = cableEnd;
        Vector3[] line3A = new Vector3[2];
        line3A[0] = new Vector3(pointLineRendererB3.position.x, pointLineRendererB3.position.y, pointLineRendererB3.position.z);
        line3A[1] = new Vector3(hookDetal_C3.position.x, hookDetal_C3.position.y, hookDetal_C3.position.z);
        line_B3.positionCount = line3A.Length;
        line_B3.SetPositions(line3A);
        line_B3.material = lineMaterial;
        line_B3.startWidth = cableStart;
        line_B3.endWidth = cableEnd;
        Vector3[] line4A = new Vector3[2];
        line4A[0] = new Vector3(pointLineRendererB4.position.x, pointLineRendererB4.position.y, pointLineRendererB4.position.z);
        line4A[1] = new Vector3(hookDetal_C4.position.x, hookDetal_C4.position.y, hookDetal_C4.position.z);
        line_B4.positionCount = line4A.Length;
        line_B4.SetPositions(line4A);
        line_B4.material = lineMaterial;
        line_B4.startWidth = cableStart;
        line_B4.endWidth = cableEnd;
    }
}
