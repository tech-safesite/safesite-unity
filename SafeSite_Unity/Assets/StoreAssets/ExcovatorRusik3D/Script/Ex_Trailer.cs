using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex_Trailer : MonoBehaviour
{
    [HideInInspector]
    public Ex_CarController mScriptCar;
    [HideInInspector]
    public bool connected_Bool = false;
    public Transform[] _wheelTransform;
    public WheelCollider[] _wheelCollider;
    public Transform centerOfMass;
    private Rigidbody rigTrailer;
    [Header("Supoort mechanism")]
    public Transform supoortTransform;
    public float supoortUp;
    public float supoortDown;
    private Vector3 m_Up;
    private Vector3 m_Down;
    public float speedSupoort;
    [HideInInspector]
    public bool supoort_Bool = false;
    public GameObject _collider;
    public Light[] light;

     void Start()
    {
        rigTrailer = gameObject.GetComponent<Rigidbody>();
        m_Up = new Vector3(supoortTransform.localPosition.x, supoortUp, supoortTransform.localPosition.z);
        m_Down = new Vector3(supoortTransform.localPosition.x, supoortDown, supoortTransform.localPosition.z);
    }
     void Update()
    {
        Motor();
        Supoort();
        if (mScriptCar != null)
        {
            Light();
        }
    }
    void FixedUpdate()
    {
        if(connected_Bool == true)
        {
            float speed = rigTrailer.linearVelocity.magnitude;
           int  sInt = (int)(speed * 8.5f);
            if (sInt != 0)
            {
                UpdateWheelPoses();
            }
        }
    }
    IEnumerator ActiveCollider()
    {
        yield return new WaitForSeconds(2);
        _collider.SetActive(false);
    }
    public void Supoort()
    {
        if(supoort_Bool == false)
        {
            supoortTransform.transform.localPosition = Vector3.MoveTowards(supoortTransform.transform.localPosition, m_Up, speedSupoort * Time.deltaTime);
        }
        else if (supoort_Bool == true)
        {
            supoortTransform.transform.localPosition = Vector3.MoveTowards(supoortTransform.transform.localPosition, m_Down, speedSupoort * Time.deltaTime);
        }
    }
    public void UpdateWheel(WheelCollider wCol,Transform wTran)
    {
        Vector3 _pos = wTran.position;
        Quaternion _quat = wTran.rotation;
        wCol.GetWorldPose(out _pos, out _quat);
        wTran.transform.position = _pos;
        wTran.transform.rotation = _quat;
    }
    public void UpdateWheelPoses()
    {
        UpdateWheel(_wheelCollider[0],_wheelTransform[0]);
        UpdateWheel(_wheelCollider[1], _wheelTransform[1]);
        UpdateWheel(_wheelCollider[2], _wheelTransform[2]);
        UpdateWheel(_wheelCollider[3], _wheelTransform[3]);
    }
    public void Motor()
    {
        for(int i = 0; i < _wheelCollider.Length; i++)
        {
            _wheelCollider[i].motorTorque = 0.02f;
        }
    }
    public void Light()
    {
        if(mScriptCar.reverse[0].enabled == true)
        {
            light[1].enabled = true;
            light[4].enabled = true;
        }
        else
        {
            light[1].enabled = false;
            light[4].enabled = false;
        }
        if(mScriptCar._stop[0].enabled == true)
        {
            light[2].enabled = true;
            light[5].enabled = true;
        }
        else
        {
            light[2].enabled = false;
            light[5].enabled = false;
        }
        if(mScriptCar.turnSignal[0].enabled == true)
        {
            light[0].enabled = true;
        }
        else
        {
            light[0].enabled = false;
        }
        if(mScriptCar.turnSignal[1].enabled == true)
        {
            light[3].enabled = true;
        }
        else
        {
            light[3].enabled = false;
        }
    }
}
