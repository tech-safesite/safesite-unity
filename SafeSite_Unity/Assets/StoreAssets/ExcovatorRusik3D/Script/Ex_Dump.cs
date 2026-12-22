using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex_Dump : MonoBehaviour
{
    [HideInInspector]
    public Ex_Controller mScript_A;
    [HideInInspector]
    public Ex_CarController mScript_B;
    [HideInInspector]
    public Ex_ConnectionBody mScript_C;
    public KeyCode upDump = KeyCode.Mouse1;
    public KeyCode downDump = KeyCode.Mouse0;
    public KeyCode pinch = KeyCode.Alpha1;
    public GameObject ex_P;
    public float mass = 180;
    public Transform piston_A;
    public Transform piston_B;
    public Transform dump;
    public Transform detal;
    public Transform leverArm;
    public float mixAxisLeverArm = 0;
    public float maxAxisLeverArm = 0;
    public float mixAxisDump = 0;
    public float maxAxisDump = 0;
    public float speed = 18;
    public float smooth = 1.2f;
    private float floatDump = 0;
    private float floatLeverArm = 0;
    private Transform piston_A_empty;
    private Transform piston_B_empty;
    private Transform detalPoint_A;
    private Transform detalPoint_B;
    public float pitchDump = 0.85f;
    [HideInInspector]
    public bool _block = false;
    public BoxCollider colEx_p;

    void Start()
    {
        GameObject pisA = new GameObject("_Piston A");
        piston_A_empty = pisA.transform;
        piston_A_empty.SetParent(transform);
        piston_A_empty.localPosition = piston_A.localPosition;
        GameObject pisB = new GameObject("_Piston B");
        piston_B_empty = pisB.transform;
        piston_B_empty.SetParent(dump);
        piston_B_empty.localPosition = piston_B.localPosition;
        GameObject d_A = new GameObject("_Detal A");
        detalPoint_A = d_A.transform;
        detalPoint_A.SetParent(transform);
        detalPoint_A.localPosition = detal.localPosition;
        GameObject d_B = new GameObject("_Detal B");
        detalPoint_B = d_B.transform;
        detalPoint_B.SetParent(dump);
        detalPoint_B.localPosition = piston_B_empty.localPosition;
        detalPoint_A.LookAt(detalPoint_B.position, detalPoint_A.up);
        piston_A_empty.LookAt(piston_B_empty.position, piston_A_empty.up);
        piston_B_empty.LookAt(piston_A_empty.position, piston_B_empty.up);
        piston_A.SetParent(piston_A_empty);
        piston_B.SetParent(piston_B_empty);
        detal.SetParent(detalPoint_A);
        detal.localRotation = Quaternion.Euler(-14.68f, 0, 0);
    }
    void LateUpdate()
    {
        piston_A_empty.LookAt(piston_B_empty.position, piston_A_empty.up);
        piston_B_empty.LookAt(piston_A_empty.position, piston_B_empty.up);
        detalPoint_A.LookAt(detalPoint_B.position, detalPoint_A.up);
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
                    if (Input.GetKey(upDump) && Input.GetKey(pinch))
                    {
                        floatDump += speed * Time.deltaTime;
                        floatLeverArm += speed * Time.deltaTime;
                        SoundPitchDump();
                    }
                    else
                    if (Input.GetKey(downDump) && Input.GetKey(pinch))
                    {
                        floatDump -= speed * Time.deltaTime;
                        floatLeverArm -= speed * Time.deltaTime;
                        SoundPitchDump();
                    }
                    DumpMoving();
                }
            }
        }
    }
    public void DumpMoving()
    {
        floatLeverArm = Mathf.Clamp(floatLeverArm, mixAxisLeverArm, maxAxisLeverArm);
        var l = Quaternion.AngleAxis(floatLeverArm, Vector3.left);
        leverArm.localRotation = Quaternion.Lerp(leverArm.localRotation, l, Time.deltaTime * speed / smooth);
        floatDump = Mathf.Clamp(floatDump, mixAxisDump, maxAxisDump);
        var d = Quaternion.AngleAxis(floatDump, -Vector3.left);
        dump.localRotation = Quaternion.Lerp(dump.localRotation, d, Time.deltaTime * speed / smooth);
    }
    public void SoundPitchDump()
    {
        if (mScript_B != null)
         {
            mScript_B.engineSound.pitch = Mathf.Lerp(mScript_B.engineSound.pitch, pitchDump, Time.deltaTime * 10);
         }
    }
    public void StartPosition()
    {
        leverArm.localRotation = Quaternion.Euler(0, 0, 0);
        dump.localRotation = Quaternion.Euler(0, 0, 0);
        detal.localRotation = Quaternion.Euler(0, 0, 0);
    }
}
