using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class Ex_Controller : MonoBehaviour
{
    private Ex_Hook mScriptHook;
    private Ex_Dasplay mScriptD;
    [HideInInspector]
    public Ex_ConnectionsPiles mScriptPiles;
    [Header("Enabling Excavator Mode")]
    public KeyCode excavatorOn = KeyCode.Tab;
    [HideInInspector]
    public bool excavatorOn_Bool = true;
    [Header("Cab settings")]
    public Transform cabObject;
    public KeyCode cabTurnLeft = KeyCode.A;
    public KeyCode cabTurnRight = KeyCode.D;
    public float speedCab = 19.3f;
    public float smoothCab = 2.2f;
    [HideInInspector]
    public float floatTurnCab = 0;
    [Header("Boom Movement Settings")]
    public Transform arrow0;
    public KeyCode upArrow = KeyCode.W;
    public KeyCode downArrow = KeyCode.S;
    public KeyCode forwardArrow = KeyCode.Mouse0;
    public KeyCode backArrow = KeyCode.Mouse1;
    public float minArrow0;
    public float maxArrow0;
    public Transform arrow1;
    public float minArrow1;
    public float maxArrow1;
    public float speed = 18;
    [HideInInspector]
    public float _speed = 0;
    public float smooth = 2.2f;
    public float pitchSoundExcavator = 1f;
    private float _pitchEx = 0;
    [HideInInspector]
    public bool _pitchEx_Bool = true;
    [HideInInspector]
    public float floatArrow0 = 0;
    [HideInInspector]
    public float floatArrow1 = 0;
    [Header("Bucket movement settings")]
    public Transform ladleObject;
    public GameObject ladleObjectCollider;
    public KeyCode upLadle = KeyCode.Q;
    public KeyCode downLadle = KeyCode.E;
    public float minLadle = 0;
    public float maxLadle = 0;
    [HideInInspector]
    public float floatLadle = 0;
    private float timeEnambledCollider = 1f;
    [Header("Piston Arrow")]
    public Transform pistonArrow0_A;
    public Transform pistonArrow0_B;
    public Transform pistonArrow1_A;
    public Transform pistonArrow1_B;
    public Transform pistonArrow2_A;
    public Transform pistonArrow2_B;
    public Transform leverArm_A;
    public Transform leverArm_B;
    private Transform _pistonArrow0_A;
    private Transform _pistonArrow0_B;
    private Transform _pistonArrow1_A;
    private Transform _pistonArrow1_B;
    private Transform _pistonArrow2_A;
    private Transform _pistonArrow2_B;
    private Transform _leverArm_A;
    private Transform _leverArm_B;
    private Transform _leverArm_C;
    private Transform _leverArm_D;
    public GameObject boltArrow1;
    public Ex_CarController mScript;
    [Header("Equipment connection points")]
    public Transform pointConnection0;
    public Image pointConnectionIcon_A;
    public Image pointConnectionIcon_B;
    public string tagEquipment;
    [HideInInspector]
    public bool attach_Bool = false;
    //Blocks hardware search. Deny for connection
    [HideInInspector]
    public bool blockConnection = true;
    //Blocks hardware search. Deny for connection "Tritronic"
    [HideInInspector]
    public bool blockConnectionTritronic = true;
    //Slowdown effect ..There must be a flat area under the excavator
    [HideInInspector]
    public float myAngle_A = 0;
    private float myAngle_B = 0;
    private float _pushUp = 0;
    [Header("Boom deceleration when pressed")]
    public bool excavatorDeceleration = true;
    [HideInInspector]
    public int checkDownKey_A = 0;
    [HideInInspector]
    public int checkDownKey_B = 0;
    //Key matching. If the tritronic is connected to the arrow, the keys will be blocked. "Q" "E"
    [HideInInspector]
    public Ex_Tritronic mScriptT;
    //We block the disconnection of the tritronic if we hook equipment to it
    [HideInInspector]
    public bool blockTritronic_Bool = true;
    //Checking the distance from the ground to the boom
    [HideInInspector]
    public float checkDistance = 0;
    private bool blockImageConnection = true; // Blocks UI if "Tritronium" and "Piles"
    [HideInInspector]
    public bool blockArrowIfPiles = true; // Blocks the boom if the pile is hammered
    [HideInInspector]
    public bool blockAlArrow = true;
    [HideInInspector]
    public bool blockArrowLadle = true;
    [HideInInspector]
    public int blockArrowDisplay = 0;

    void Start()
    {
        mScriptHook = gameObject.GetComponent<Ex_Hook>();
        mScriptD = gameObject.GetComponent<Ex_Dasplay>();
        _pitchEx = pitchSoundExcavator;
        //Slowdown effect
        _speed = speed;
        _pushUp = 0.5f;
        //Piston A
        GameObject p_0A = new GameObject("_PistonArrow0_A");
        _pistonArrow0_A = p_0A.transform;
        _pistonArrow0_A.SetParent(cabObject);
        _pistonArrow0_A.localPosition = new Vector3(0.1375265f, 0.2870061f, 1.087389f);
        GameObject p_0B = new GameObject("_PistonArrow0_B");
        _pistonArrow0_B = p_0B.transform;
        _pistonArrow0_B.SetParent(arrow0);
        _pistonArrow0_B.localPosition = pistonArrow0_B.localPosition;
        _pistonArrow0_A.LookAt(_pistonArrow0_B.position, _pistonArrow0_A.up);
        _pistonArrow0_B.LookAt(_pistonArrow0_A.position, _pistonArrow0_B.up);
        pistonArrow0_A.SetParent(_pistonArrow0_A);
        pistonArrow0_B.SetParent(_pistonArrow0_B);
        //Piston B
        GameObject p_1A = new GameObject("_PistonArrow1_A");
        _pistonArrow1_A = p_1A.transform;
        _pistonArrow1_A.SetParent(arrow1);
        _pistonArrow1_A.localPosition = pistonArrow1_A.localPosition;
        GameObject p_1B = new GameObject("_PistonArrow1_B");
        _pistonArrow1_B = p_1B.transform;
        _pistonArrow1_B.SetParent(leverArm_A);
        _pistonArrow1_B.localPosition = new Vector3(0.0006445069f, 0.3558334f, 0.2512825f);
        //Piston C
        GameObject p_2A = new GameObject("_PistonArrow2_A");
        _pistonArrow2_A = p_2A.transform;
        _pistonArrow2_A.SetParent(arrow0);
        _pistonArrow2_A.localPosition = pistonArrow2_A.localPosition;
        GameObject p_2B = new GameObject("_PistonArrow0_B");
        _pistonArrow2_B = p_2B.transform;
        _pistonArrow2_B.SetParent(arrow1);
        _pistonArrow2_B.localPosition = pistonArrow2_B.localPosition;
        _pistonArrow2_A.LookAt(_pistonArrow2_B.position, _pistonArrow2_A.up);
        _pistonArrow2_B.LookAt(_pistonArrow2_A.position, _pistonArrow2_B.up);
        pistonArrow2_A.SetParent(_pistonArrow2_A);
        pistonArrow2_B.SetParent(_pistonArrow2_B);
        //Detali
        GameObject l_A = new GameObject("_LeverArm_A");
        _leverArm_A = l_A.transform;
        _leverArm_A.SetParent(arrow1);
        _leverArm_A.localPosition = leverArm_A.localPosition;
        GameObject l_B = new GameObject("_LeverArm_B");
        _leverArm_B = l_B.transform;
        _leverArm_B.SetParent(leverArm_B);
        _leverArm_B.localPosition = new Vector3(0.0006433718f, 0.5327493f, -0.2626385f);
        GameObject l_C = new GameObject("_LeverArm_C");
        _leverArm_C = l_C.transform;
        _leverArm_C.SetParent(ladleObject);
        _leverArm_C.localPosition = leverArm_B.localPosition;
        GameObject l_D = new GameObject("_LeverArm_D");
        _leverArm_D = l_D.transform;
        _leverArm_D.SetParent(leverArm_A);
        _leverArm_D.localPosition = new Vector3(0.0006445069f, 0.3558334f, 0.2512825f);
        _leverArm_A.LookAt(_leverArm_B.position, _leverArm_A.up);
        _leverArm_C.LookAt(_leverArm_D.position, _leverArm_C.up);
        leverArm_A.SetParent(_leverArm_A);
        leverArm_B.SetParent(_leverArm_C);
        _pistonArrow1_A.LookAt(_pistonArrow1_B.position, _pistonArrow1_A.up);
        _pistonArrow1_B.LookAt(_pistonArrow1_A.position, _pistonArrow1_B.up);
        pistonArrow1_A.SetParent(_pistonArrow1_A);
        pistonArrow1_B.SetParent(_pistonArrow1_B);
    }
    void LateUpdate()
    {
        _pistonArrow0_A.LookAt(_pistonArrow0_B.position, _pistonArrow0_A.up);
        _pistonArrow0_B.LookAt(_pistonArrow0_A.position, _pistonArrow0_B.up);
        _leverArm_A.LookAt(_leverArm_B.position, _leverArm_A.up);
        _leverArm_C.LookAt(_leverArm_D.position, _leverArm_C.up);
        _pistonArrow1_A.LookAt(_pistonArrow1_B.position, _pistonArrow1_A.up);
        _pistonArrow1_B.LookAt(_pistonArrow1_A.position, _pistonArrow1_B.up);
        _pistonArrow2_A.LookAt(_pistonArrow2_B.position, _pistonArrow2_A.up);
        _pistonArrow2_B.LookAt(_pistonArrow2_A.position, _pistonArrow2_B.up);
    }
    void Update()
    {
        if (mScript.pover_Bool == false)
        {
            if (mScriptD._flue > -4)
            {
                //Turn on excavator mode Turn off CarController
                if (Input.GetKeyDown(excavatorOn) && excavatorOn_Bool == true)
                {
                    excavatorOn_Bool = false;
                    //Slowdown effect
                    _pushUp += myAngle_B;
                }
                else if (Input.GetKeyDown(excavatorOn) && excavatorOn_Bool == false && blockArrowIfPiles == true)
                {
                    excavatorOn_Bool = true;
                    //Slowdown effect
                    _pushUp = 0.5f;
                    _pitchEx = pitchSoundExcavator;
                }
                CabTurn();
                AnimationArrow();
                Ladle();
                PushUp();
                CheckDistance();
                if (ladleObjectCollider.GetComponent<MeshCollider>().enabled == false)
                {
                    timeEnambledCollider -= Time.deltaTime;
                    if (timeEnambledCollider < 0)
                    {
                        if (arrow1.GetComponent<MeshCollider>().enabled == false)
                        {
                            arrow1.GetComponent<MeshCollider>().enabled = true;
                            leverArm_B.GetComponent<MeshCollider>().enabled = true;
                        }
                        ladleObjectCollider.GetComponent<MeshCollider>().enabled = true;
                        timeEnambledCollider = 1;
                    }
                }
            }
            PanelInfo();
        }
    }
    IEnumerator ConnectedIcon()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.3f);
            pointConnectionIcon_B.rectTransform.position = new Vector3(59.8f, 287.75f, 0);
            yield return new WaitForSeconds(0.3f);
            pointConnectionIcon_B.rectTransform.position = new Vector3(63.8f, 287.75f, 0);
        }
    }
    public void CabTurn()
    {
        if (excavatorOn_Bool == false && blockArrowIfPiles == true)
        {
            if (Input.GetKey(cabTurnLeft))
            {
                floatTurnCab -= Time.deltaTime * speedCab;
                SoundPitchDump();
                mScriptD.displayArrowLeft.enabled = true;
            }
            else if (Input.GetKeyUp(cabTurnLeft))
            {
                mScriptD.displayArrowLeft.enabled = false;
            }
            if (Input.GetKey(cabTurnRight))
            {
                floatTurnCab += Time.deltaTime * speedCab;
                SoundPitchDump();
                mScriptD.displayArrowRight.enabled = true;
            }
            else if (Input.GetKeyUp(cabTurnRight))
            {
                mScriptD.displayArrowRight.enabled = false;
            }
        }
        var cab = Quaternion.AngleAxis(floatTurnCab, Vector3.up);
        cabObject.localRotation = Quaternion.Lerp(cabObject.localRotation, cab, Time.deltaTime * speedCab / smoothCab);
    }
    public void SoundPitchDump()
    {
        if (mScript != null)
        {
            mScript.engineSound.pitch = Mathf.Lerp(mScript.engineSound.pitch, _pitchEx, Time.deltaTime * 10);
        }
    }
    public void AnimationArrow()
    {
        if (blockArrowIfPiles == true)
        {
            if (excavatorOn_Bool == false)
            {
                 blockArrowDisplay = Mathf.RoundToInt(myAngle_A);
                //Arrow0
                if (Input.GetKey(upArrow))
                {
                    _speed = speed;
                    _pitchEx = pitchSoundExcavator;
                    floatArrow0 += _speed * Time.deltaTime;
                    mScriptD.floatExArrow1 += _speed * Time.deltaTime;
                    SoundPitchDump();
                }
                else if (Input.GetKey(downArrow))
                {
                    floatArrow0 -= _speed * Time.deltaTime;
                    mScriptD.floatExArrow1 -= _speed * Time.deltaTime;
                    checkDownKey_A = 1;
                    SoundPitchDump();
                }
                if (Input.GetKeyUp(downArrow))
                {
                    checkDownKey_A = 0;
                    _speed = speed;
                }
                floatArrow0 = Mathf.Clamp(floatArrow0, minArrow0, maxArrow0);
                var _arrow0 = Quaternion.AngleAxis(floatArrow0, Vector3.left);
                arrow0.localRotation = Quaternion.Lerp(arrow0.localRotation, _arrow0, Time.deltaTime * _speed / smooth);
                //Arrow1
                if (Input.GetKey(forwardArrow))
                {
                    floatArrow1 -= _speed * Time.deltaTime;
                    if(mScriptD.distanceText.text != "0,1m"){
                        mScriptD.floatExArrow2 -= _speed * Time.deltaTime;
                    }
                    checkDownKey_B = 1;
                    SoundPitchDump();
                }
                else if (Input.GetKey(backArrow))
                {
                    _pitchEx = pitchSoundExcavator;
                    _speed = speed;
                    floatArrow1 += _speed * Time.deltaTime;
                    mScriptD.floatExArrow2 += _speed * Time.deltaTime;
                    SoundPitchDump();
                }
                if (Input.GetKeyUp(forwardArrow))
                {
                    checkDownKey_B = 0;

                }
                floatArrow1 = Mathf.Clamp(floatArrow1, minArrow1, maxArrow1);
                var _arrow1 = Quaternion.AngleAxis(floatArrow1, Vector3.left);
                arrow1.localRotation = Quaternion.Lerp(arrow1.localRotation, _arrow1, Time.deltaTime * _speed / smooth);
            }
        }
    }
    public void Ladle()
    {
        if (mScriptPiles == null)
        {
            if (excavatorOn_Bool == false)
            {
                if (mScriptT == null)
                {
                    if (Input.GetKey(upLadle))
                    {
                        floatLadle += speed * Time.deltaTime;
                        SoundPitchDump();
                    }
                    else if (Input.GetKey(downLadle))
                    {
                        floatLadle -= speed * Time.deltaTime;
                        SoundPitchDump();
                    }
                }
                //Key matching. If the tritronic is connected to the arrow, the keys will be blocked. "Q" "E"
                else if (mScriptT != null)
                {
                    if (Input.GetKey(upLadle) && Input.GetKey(mScriptT.pressed) == false)
                    {
                        floatLadle += speed * Time.deltaTime;
                        SoundPitchDump();
                    }
                    else if (Input.GetKey(downLadle) && Input.GetKey(mScriptT.pressed) == false)
                    {
                        floatLadle -= speed * Time.deltaTime;
                        SoundPitchDump();
                    }
                }
                floatLadle = Mathf.Clamp(floatLadle, minLadle, maxLadle);
                var _Ladle = Quaternion.AngleAxis(floatLadle, Vector3.left);
                ladleObject.localRotation = Quaternion.Lerp(ladleObject.localRotation, _Ladle, Time.deltaTime * speed / smooth);
            }
        }
    }
    void OnTriggerEnter(Collider _col)
    {
        if (mScriptHook.hangTheHook_Bool == true) // Blocks hardware search
        {
            if (excavatorOn_Bool == false)
            {
                if (blockConnection == true) //Blocks hardware search. Deny for connection
                {
                    if (_col.tag == tagEquipment)
                    {
                            attach_Bool = true;
                            if (_col.GetComponent<Ex_Connections>() != null)
                            {
                                _col.GetComponent<Ex_Connections>().mScript = GetComponent<Ex_Controller>();
                                _col.GetComponent<Ex_Connections>().checkPoint = 1;
                                blockTritronic_Bool = false;
                            }
                            if (_col.GetComponent<Ex_ConnectionsTritronic>() != null)
                            {
                                _col.GetComponent<Ex_ConnectionsTritronic>().mScript = GetComponent<Ex_Controller>();
                            }
                        if (pointConnection0.GetComponentInChildren<Ex_ConnectionsTritronic>() != null)
                        {
                            if (_col.GetComponent<Ex_ConnectionsPiles>() == null)
                            {
                                _col.GetComponent<Ex_Connections>().mScriptTritronic = pointConnection0.GetComponentInChildren<Ex_ConnectionsTritronic>();
                                _col.GetComponent<Ex_Connections>().checkPoint = 2;
                                blockImageConnection = true;
                            }
                            else blockImageConnection = false;
                        }
                        if (_col.GetComponent<Ex_ConnectionsPiles>() != null)
                        {
                            if (gameObject.GetComponentInChildren<Ex_ConnectionsTritronic>() == null)
                            {
                                _col.GetComponent<Ex_ConnectionsPiles>().mScript = GetComponent<Ex_Controller>();
                            }
                        }
  // Blocks UI if "Tritronium" and "Piles"
                        if (blockImageConnection == true)
                        {
                            pointConnectionIcon_A.enabled = true;
                            pointConnectionIcon_B.enabled = true;
                            StartCoroutine("ConnectedIcon");
                        }
                    }
                    }
                    else if (blockConnection == false && gameObject.GetComponentInChildren<Ex_Tritronic>() != null && blockConnectionTritronic == true)
                    {
                        attach_Bool = true;
                        pointConnectionIcon_A.enabled = true;
                        pointConnectionIcon_B.enabled = true;
                    StartCoroutine("ConnectedIcon");
                        if (_col.GetComponent<Ex_Connections>() != null)
                        {
                            _col.GetComponent<Ex_Connections>().mScript = GetComponent<Ex_Controller>();
                        }
                    }
                }
            }
        }
    void OnTriggerExit(Collider _col)
    {
        attach_Bool = false;
        pointConnectionIcon_A.enabled = false;
        pointConnectionIcon_B.enabled = false;
        StopCoroutine("ConnectedIcon");
        blockTritronic_Bool = true;
    }
    public void PushUp()
    {
        if (excavatorDeceleration == true)
        {
            if (excavatorOn_Bool == true)
            {
                Ray ray = new Ray(transform.position, transform.TransformDirection(-Vector3.up) * 3);
                RaycastHit _hit;
                if (Physics.Raycast(ray, out _hit))
                {
                    myAngle_B = Vector3.Angle(_hit.normal, transform.up);
                }
            }
            else if (excavatorOn_Bool == false)
            {
                Ray ray = new Ray(transform.position, transform.TransformDirection(-Vector3.up) * 3);
                RaycastHit _hit;
                if (Physics.Raycast(ray, out _hit))
                {
                    myAngle_A = Vector3.Angle(_hit.normal, transform.up);
                }
                if (myAngle_A > _pushUp)
                {
                    _speed = 2.5f;
                    if (_pitchEx_Bool == true)
                    {
                        _pitchEx += 0.2f;
                        _pitchEx_Bool = false;
                    }
                }
                if(myAngle_A == 0)
                {
                    _speed = speed;
                    _pitchEx = pitchSoundExcavator;
                    _pitchEx_Bool = true;
                }
            }
        }
    }
    //Checking the distance from the ground to the boom
    public void CheckDistance()
    {
        if (excavatorOn_Bool == false)
        {
            Debug.DrawRay(ladleObject.position, transform.TransformDirection(-Vector3.up) * 90, Color.red);
            Ray rayDis = new Ray(ladleObject.position, transform.TransformDirection(-Vector3.up) * 90);
            RaycastHit hitDis;
            if (Physics.Raycast(rayDis, out hitDis))
            {
                checkDistance = hitDis.distance;
            }
        }
    }
    public void PanelInfo()
    {
        if (blockArrowIfPiles == true)
        {
            mScriptD.textBody.text = (Mathf.RoundToInt(Mathf.Abs(cabObject.localEulerAngles.y)).ToString());
            mScriptD.textArrow1.text = (Mathf.RoundToInt(floatArrow0).ToString());
            mScriptD.textArrow2.text = (Mathf.RoundToInt(floatArrow1).ToString());
        }
        else
        {
            mScriptD.textBody.text = "Locked";
            mScriptD.textArrow1.text = "Locked";
            mScriptD.textArrow2.text = "Locked";
        }
        if (blockArrowLadle == true)
        {
            mScriptD.textArrowLadle.text = (Mathf.RoundToInt(floatLadle).ToString());
        }
        else
        {
            mScriptD.textArrowLadle.text = "Locked";
        }
    }
}
