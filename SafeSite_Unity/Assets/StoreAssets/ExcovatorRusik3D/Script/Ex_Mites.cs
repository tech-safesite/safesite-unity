using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex_Mites : MonoBehaviour
{
    public KeyCode close = KeyCode.Z;
    public KeyCode open = KeyCode.X;
    public Transform mites_A;
    public Transform mites_B;
    public float minMites = 0;
    public float maxMites = 0;
    public float speed = 0;
    public float smooth = 0;
    private float floatMites = 0;
    public Ex_Connections mScriptM;
    [HideInInspector]
    public Ex_Controller mScriptC;
    //Piston
    public Transform piston1_A;
    public Transform piston1_B;
    public Transform piston2_A;
    public Transform piston2_B;
    private Transform _piston1_A;
    private Transform _piston1_B;
    private Transform _piston2_A;
    private Transform _piston2_B;

    void Start()
    {
        GameObject p1_A = new GameObject("Piston_Metes 1A");
        _piston1_A = p1_A.transform;
        _piston1_A.SetParent(transform);
        _piston1_A.localPosition = piston1_A.localPosition;
        GameObject p1_B = new GameObject("Piston_Metes 1B");
        _piston1_B = p1_B.transform;
        _piston1_B.SetParent(mites_B);
        _piston1_B.localPosition = piston1_B.localPosition;

        GameObject p2_A = new GameObject("Piston_Metes 2A");
        _piston2_A = p2_A.transform;
        _piston2_A.SetParent(transform);
        _piston2_A.localPosition = piston2_A.localPosition;
        GameObject p2_B = new GameObject("Piston_Metes 2B");
        _piston2_B = p2_B.transform;
        _piston2_B.SetParent(mites_A);
        _piston2_B.localPosition = piston2_B.localPosition;

        _piston1_A.LookAt(_piston1_B.position, _piston1_A.up);
        _piston1_B.LookAt(_piston1_A.position, _piston1_B.up);
        _piston2_A.LookAt(_piston2_B.position, _piston2_A.up);
        _piston2_B.LookAt(_piston2_A.position, _piston2_B.up);
        piston1_A.SetParent(_piston1_A);
        piston1_B.SetParent(_piston1_B);
        piston2_A.SetParent(_piston2_A);
        piston2_B.SetParent(_piston2_B);
    }
     void LateUpdate()
    {
        _piston1_A.LookAt(_piston1_B.position, _piston1_A.up);
        _piston1_B.LookAt(_piston1_A.position, _piston1_B.up);
        _piston2_A.LookAt(_piston2_B.position, _piston2_A.up);
        _piston2_B.LookAt(_piston2_A.position, _piston2_B.up);
    }
    void Update()
    {
        if (mScriptM.connect_Bool == false)
        {
            if (mScriptC.excavatorOn_Bool == false)
            {
                if (Input.GetKey(open))
                {
                    floatMites -= speed * Time.deltaTime;
                    mScriptC.SoundPitchDump();
                }
                else if (Input.GetKey(close))
                {
                    floatMites += speed * Time.deltaTime;
                    mScriptC.SoundPitchDump();
                }
                Mites();
            }
        }
    }
    public void Mites()
    {
        floatMites = Mathf.Clamp(floatMites, minMites, maxMites);
        var m_A = Quaternion.AngleAxis(floatMites, Vector3.left);
        mites_A.localRotation = Quaternion.Lerp(mites_A.localRotation, m_A, Time.deltaTime * speed / smooth);
        var m_B = Quaternion.AngleAxis(floatMites, -Vector3.left);
        mites_B.localRotation = Quaternion.Lerp(mites_B.localRotation, m_B, Time.deltaTime * speed / smooth);
    }
}
