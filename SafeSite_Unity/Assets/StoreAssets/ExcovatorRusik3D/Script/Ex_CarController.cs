using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex_CarController : MonoBehaviour
{
    public KeyCode pover = KeyCode.Y;
    [HideInInspector]
    public bool pover_Bool = true;
    [HideInInspector]
    public Ex_Dasplay mScriptDis;
    private Ex_ConnectionBody mScriptCB;
    [HideInInspector]
    public Rigidbody rig;
    public Transform[] wheelTransform;
    public WheelCollider[] _wheelCollider;
    public Transform centerOfMass;
    private float m_Horizontal = 0;
    [HideInInspector]
    public float m_Vertical = 0;
    public float speed = 195;
    [HideInInspector]
    public float _speed = 0;
    public float maxSpeed = 5;
    public float steerWheel = 30;
    public float _brake = 300;
    public KeyCode afterburner = KeyCode.LeftShift;
    public float maxAfterburner = 545;
    //Check in which direction the car is moving
    private Vector3 checkMoving;
    [HideInInspector]
    public int checkMovint_Int = 0;
    public Light[] reverse;
    public Light[] _stop;
    public KeyCode turnSignalKey = KeyCode.G;
    public KeyCode leftTurnSignal = KeyCode.Q;
    public KeyCode rightTurnSignal = KeyCode.E;
    private bool leftTurnSignal_Bool = true;
    private bool rightTurnSignal_Bool = true;
    private bool turnSignal_Bool = true;
    private int intLight = 0;
    private bool checkLight = true;
    public Light[] turnSignal;
    public AudioSource turnSignalSound;
    public KeyCode onLight = KeyCode.F;
    private bool onLight_Bool = true;
    public KeyCode lightCabin = KeyCode.H;
    private bool lightCabin_Bool = true;
    public Light[] _light;
    [Header("Sound Engine")]
    public AudioSource engineSound;
    public AudioSource startStopEngine;
    public AudioClip startEngine;
    public AudioClip stopEngine;
    public float pitchSound = 0.75f;
    public float maxPitch = 1.38f;
    private float maxEngineRPM = 6000.0f;
    private float minEngineRPM = 1000.0f;
    private float engineRPM = 0f;
    private int currentGear = 0;
    private float gearShiftRate = 19;
    public float smoohtPitch = 3;
    [Header("Animation Steer")]
    public Transform steerLeft;
    public Transform steerRight;
    public Transform steeringRack;
    public Transform steeringRackLeft;
    public Transform steeringRackRight;
    private Transform _steerLeft;
    private Transform _steerRight;
    private Transform _pointSteerWheelLeft;
    private Transform _pointSteerWheelRight;
    private Transform _Point_srL_A;
    private Transform _Point_srR_A;
    private Transform _Point_srL_B;
    private Transform _Point_srR_B;
    private Vector3 _startSteerRack;
    private Vector3 _minSteerRack;
    private Vector3 _maxSteerRack;
    public float speedSteerRack = 0;
    public float startSteerRack;
    public float minSteerRack;
    public float maxSteerRack;
    public Ex_Controller mScriptCont;
    public ParticleSystem smoke;
    public Color colorSmoke;
    [Header("Setting up Cardan Animation")]
    public Transform cardanFor_A;
    public Transform cardanBack_A;
    public Transform cardanCenter;
    public Transform cardanFor_B;
    public Transform cardanBack_B;
    private Transform _cardanFor_B;
    private Transform _cardanBack_B;
    public float speedCardan = 0;
    private float floatCardan = 0;
    //Speed Display
    [Header("Setting SpeedArrow")]
    public float settingSpeed = 0;

    void Start()
    {
        smoke.Stop();
        rig = gameObject.GetComponent<Rigidbody>();
        rig.centerOfMass = centerOfMass.localPosition;
        engineSound.pitch = pitchSound;
        _speed = speed;
        mScriptCB = gameObject.GetComponent<Ex_ConnectionBody>();
        mScriptDis = gameObject.GetComponent<Ex_Dasplay>();
        //Create point steer
        GameObject pLeft = new GameObject("_PointSteerWheelLeft");
        _pointSteerWheelLeft = pLeft.transform;
        _pointSteerWheelLeft.SetParent(wheelTransform[0]);
        _pointSteerWheelLeft.localPosition = new Vector3(-0.5f,0,0);
        GameObject pRight = new GameObject("_PointSteerWheelRight");
        _pointSteerWheelRight = pRight.transform;
        _pointSteerWheelRight.SetParent(wheelTransform[1]);
        _pointSteerWheelRight.localPosition = new Vector3(0.5f, 0, 0);
        GameObject sLeft = new GameObject("_SteerLeft");
        _steerLeft = sLeft.transform;
        _steerLeft.SetParent(transform);
        _steerLeft.localPosition = new Vector3(-0.8214498f, -0.3650666f, 1.322304f);
        GameObject sRight = new GameObject("_SteerRight");
        _steerRight = sRight.transform;
        _steerRight.SetParent(transform);
        _steerRight.localPosition = new Vector3(0.82019f, -0.3650669f, 1.322304f);
        _steerLeft.LookAt(_pointSteerWheelLeft.position, _steerLeft.up);
        _steerRight.LookAt(_pointSteerWheelRight.position, _steerRight.up);
        steerLeft.SetParent(_steerLeft);
        steerRight.SetParent(_steerRight);

        GameObject sL_A = new GameObject("SL_A");
        _Point_srL_A = sL_A.transform;
        _Point_srL_A.SetParent(steerLeft);
        _Point_srL_A.localPosition = new Vector3(0.0818f, 0.02069998f, 0.1979f);
        GameObject sR_A = new GameObject("SR_A");
        _Point_srR_A = sR_A.transform;
        _Point_srR_A.SetParent(steerRight);
        _Point_srR_A.localPosition = new Vector3(-0.0815f, 0.0207f, 0.201f);
        GameObject sL_B = new GameObject("SL_B");
        _Point_srL_B = sL_B.transform;
        _Point_srL_B.SetParent(steeringRack);
        _Point_srL_B.localPosition = steeringRackLeft.localPosition;
        GameObject sR_B = new GameObject("SR_B");
        _Point_srR_B = sR_B.transform;
        _Point_srR_B.SetParent(steeringRack);
        _Point_srR_B.localPosition = steeringRackRight.localPosition;
        _Point_srL_B.LookAt(_Point_srL_A.position, _Point_srL_B.up);
        _Point_srR_B.LookAt(_Point_srR_A.position, _Point_srR_B.up);
        steeringRackLeft.SetParent(_Point_srL_B);
        steeringRackRight.SetParent(_Point_srR_B);
        _startSteerRack = new Vector3(startSteerRack, steeringRack.localPosition.y, steeringRack.localPosition.z);
        _minSteerRack = new Vector3(minSteerRack, steeringRack.localPosition.y, steeringRack.localPosition.z);
        _maxSteerRack = new Vector3(maxSteerRack, steeringRack.localPosition.y, steeringRack.localPosition.z);
        for (int i = 0; i < mScriptDis.panelIcon.Length; i++)
        {
            mScriptDis.panelIcon[i].enabled = false;
        }
        mScriptDis.distanceText.enabled = false;
        mScriptDis.panelDisplay.enabled = false;
    }
    void Update()
    {
        if(Input.GetKeyDown(pover) && pover_Bool == true)
        {
            pover_Bool = false;
            if(mScriptDis.fuelGauge == true)
            {
                mScriptDis._flue = 98.34f;
            }
            mScriptDis.panelDisplay.enabled = true;
            mScriptDis._speedArrowDisplay = 2;
            StartCoroutine("SpeedArrowDisplay");
            startStopEngine.PlayOneShot(startEngine, 1);
            if (startStopEngine.isPlaying)
            {
                engineSound.Play();
            }
            smoke.Play();
            if (gameObject.GetComponentInChildren<Ex_ConnectionsPiles>() != null)
            {
                mScriptCont.mScriptPiles.displayTop_winC.enabled = true;
                mScriptCont.mScriptPiles.textDistance.enabled = true;
                mScriptCont.mScriptPiles.textMetrS.enabled = true;
                mScriptCont.mScriptPiles.pilesImage.enabled = true;
                mScriptCont.mScriptPiles.textAnglePiles.enabled = true;
            }
            if (gameObject.GetComponentInChildren<Ex_ConnectionsTritronic>() != null)
            {
                gameObject.GetComponentInChildren<Ex_ConnectionsTritronic>().tritronicIcon.enabled = true;
                gameObject.GetComponentInChildren<Ex_ConnectionsTritronic>().displayTop_winD.enabled = true;
                gameObject.GetComponentInChildren<Ex_ConnectionsTritronic>().textAngleTritronicA.enabled = true;
                gameObject.GetComponentInChildren<Ex_ConnectionsTritronic>().textAngleTritronicB.enabled = true;
            }
        }
        else if(Input.GetKeyDown(pover) && pover_Bool == false)
        {
            pover_Bool = true;
            mScriptDis.panelDisplay.enabled = false;
            if (mScriptDis.fuelGauge == true)
            {
                mScriptDis._flue = -4f;
            }
            mScriptDis.floatArrowDisplay_1 = 4.56f;
            engineSound.Stop();
            if (!engineSound.isPlaying)
            {
                startStopEngine.PlayOneShot(stopEngine, 1);
            }
            mScriptDis.displayTop_winA.fillAmount = 0;
            mScriptDis.displayTop_winB.fillAmount = 0;
            mScriptDis.displayDown_winA.fillAmount = 0;
            mScriptDis.distanceText.enabled = false;
            mScriptDis.textArrow1.enabled = false;
            mScriptDis.textArrow2.enabled = false;
            mScriptDis.textArrowLadle.enabled = false;
            mScriptDis.textBody.enabled = false;
            for (int i = 0; i < mScriptDis.panelIcon.Length; i++)
            {
                mScriptDis.panelIcon[i].enabled = false;
            }
            mScriptDis.distanceText.enabled = false;
            if (gameObject.GetComponentInChildren<Ex_ConnectionsPiles>() != null)
            {
                mScriptCont.mScriptPiles.displayTop_winC.enabled = false;
                mScriptCont.mScriptPiles.textDistance.enabled = false;
                mScriptCont.mScriptPiles.textMetrS.enabled = false;
                mScriptCont.mScriptPiles.pilesImage.enabled = false;
                mScriptCont.mScriptPiles.textAnglePiles.enabled = false;
            }
            if (gameObject.GetComponentInChildren<Ex_ConnectionsTritronic>() != null)
            {
                gameObject.GetComponentInChildren<Ex_ConnectionsTritronic>().tritronicIcon.enabled = false;
                gameObject.GetComponentInChildren<Ex_ConnectionsTritronic>().displayTop_winD.enabled = false;
                gameObject.GetComponentInChildren<Ex_ConnectionsTritronic>().textAngleTritronicA.enabled = false;
                gameObject.GetComponentInChildren<Ex_ConnectionsTritronic>().textAngleTritronicB.enabled = false;
            }
            smoke.Stop();
            if (mScriptCB.forBodiIcon != null)
            {
                mScriptCB.forBodiIcon.enabled = false;
            }
            if (mScriptCB.backBodyIcon != null)
            {
                mScriptCB.backBodyIcon.enabled = false;
            }
        }
        if (pover_Bool == false)
        {
            if (mScriptDis._flue > -4)
            {
                if (mScriptCont.excavatorOn_Bool == true)
                {
                    m_Horizontal = Input.GetAxis("Horizontal");
                    m_Vertical = Input.GetAxis("Vertical");
                }
                Motor();
                UpdateWheelPoses();
                SteerWheel();
                Light();
                SoundEngine();
                AnimationSteer();
                CardanAnimation();
            }
            if (mScriptDis.displayTop_winA.fillAmount != 1)
            {
                mScriptDis.displayTop_winA.fillAmount += Time.deltaTime;
                mScriptDis.displayTop_winB.fillAmount += Time.deltaTime;
                mScriptDis.displayDown_winA.fillAmount += Time.deltaTime;
            }
            if (mScriptDis.displayTop_winA.fillAmount == 1)
            {
                for (int i = 0; i < mScriptDis.panelIcon.Length; i++)
                {
                    mScriptDis.panelIcon[i].enabled = true;
                }
                mScriptDis.distanceText.enabled = true;
                mScriptDis.textArrow1.enabled = true;
                mScriptDis.textArrow2.enabled = true;
                mScriptDis.textArrowLadle.enabled = true;
                mScriptDis.textBody.enabled = true;
                if (mScriptCB.forBodiIcon != null)
                {
                    mScriptCB.forBodiIcon.enabled = true;
                }
                if (mScriptCB.backBodyIcon != null)
                {
                    mScriptCB.backBodyIcon.enabled = true;
                }
            }  
        }
        Brake();
    }
    void FixedUpdate()
    {
        checkMoving = rig.transform.InverseTransformDirection(rig.linearVelocity);
        checkMovint_Int = (Mathf.RoundToInt(checkMoving.z));
        //  Speedometer
        Ex_UISpeed.ShowSpeed(rig.linearVelocity.magnitude, 0, settingSpeed);
    }
    void LateUpdate()
    {
        _steerLeft.LookAt(_pointSteerWheelLeft.position, _steerLeft.up);
        _steerRight.LookAt(_pointSteerWheelRight.position, _steerRight.up);
        _Point_srL_B.LookAt(_Point_srL_A.position, _Point_srL_B.up);
        _Point_srR_B.LookAt(_Point_srR_A.position, _Point_srR_B.up);
    }
    IEnumerator SpeedArrowDisplay()
    {
        yield return new WaitForSeconds(1.6f);
        mScriptDis._speedArrowDisplay = mScriptDis.speedArrowDisplay;
    }
    IEnumerator TurnSignal()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.3f);
            if (intLight == 1)
            {
                turnSignal[0].enabled = true;
                mScriptDis.turnSignalLeft.color = new Color32(0,255,63,255);
            }
            if (intLight == 2)
            {
                turnSignal[1].enabled = true;
                mScriptDis.turnSignalRight.color = new Color32(0, 255, 63, 255);
            }
            if (intLight == 3)
            {
                turnSignal[0].enabled = true;
                turnSignal[1].enabled = true;
                mScriptDis.turnSignalLeft.color = new Color32(0, 255, 63, 255);
                mScriptDis.turnSignalRight.color = new Color32(0, 255, 63, 255);
            }
            yield return new WaitForSeconds(0.3f);
            if (intLight == 1)
            {
                turnSignal[0].enabled = false;
                mScriptDis.turnSignalLeft.color = new Color32(255, 255, 255, 25);
            }
            if (intLight == 2)
            {
                turnSignal[1].enabled = false;
                mScriptDis.turnSignalRight.color = new Color32(255, 255, 255, 25);
            }
            if (intLight == 3)
            {
                turnSignal[0].enabled = false;
                turnSignal[1].enabled = false;
                mScriptDis.turnSignalLeft.color = new Color32(255, 255, 255, 25);
                mScriptDis.turnSignalRight.color = new Color32(255, 255, 255, 25);
            }
        }
    }
    public void Motor()
    {
        if (Input.GetKeyDown(afterburner))
        {
            _speed = maxAfterburner;
        }
        else if (Input.GetKeyUp(afterburner))
        {
            _speed = speed;
        }
        _wheelCollider[0].motorTorque = m_Vertical * _speed;
        _wheelCollider[1].motorTorque = m_Vertical * _speed;
        _wheelCollider[2].motorTorque = m_Vertical * _speed;
        _wheelCollider[3].motorTorque = m_Vertical * _speed;
        rig.linearVelocity = Vector3.ClampMagnitude(rig.linearVelocity, maxSpeed);
    }
    private void UpdateWheel(WheelCollider wcol,Transform wtran)
    {
        Vector3 _pos = wtran.position;
        Quaternion _quat = wtran.rotation;
        wcol.GetWorldPose(out _pos, out _quat);
        wtran.transform.position = _pos;
        wtran.transform.rotation = _quat;
    }
    public void UpdateWheelPoses()
    {
        UpdateWheel(_wheelCollider[0], wheelTransform[0]);
        UpdateWheel(_wheelCollider[1], wheelTransform[1]);
        UpdateWheel(_wheelCollider[2], wheelTransform[2]);
        UpdateWheel(_wheelCollider[3], wheelTransform[3]);
    }
    public void SteerWheel()
    {
        _wheelCollider[0].steerAngle = m_Horizontal * steerWheel;
        _wheelCollider[1].steerAngle = m_Horizontal * steerWheel;
    }
    public void Brake()
    {
        if (checkMovint_Int > 0 && m_Vertical < 0)
        {
            for (int i = 0; i < _wheelCollider.Length; i++)
            {
                _wheelCollider[i].brakeTorque = (_brake) * (Mathf.Abs(m_Vertical));
            }
            _stop[0].enabled = true;
            _stop[1].enabled = true;
        }
        else if (checkMovint_Int < 0 && m_Vertical > 0)
        {
            for (int i = 0; i < _wheelCollider.Length; i++)
            {
                _wheelCollider[i].brakeTorque = (_brake) * (Mathf.Abs(m_Vertical));
            }
            _stop[0].enabled = true;
            _stop[1].enabled = true;
        }
        else if (m_Vertical == 0)
        {
            for (int i = 0; i < _wheelCollider.Length; i++)
            {
                _wheelCollider[i].brakeTorque = (_brake) * (Mathf.Abs(0.4f));
            }
            _stop[0].enabled = false;
            _stop[1].enabled = false;
        }
        else
        {
            for (int i = 0; i < _wheelCollider.Length; i++)
            {
                _wheelCollider[i].brakeTorque = 0;
            }
            _stop[0].enabled = false;
            _stop[1].enabled = false;
        }
        if(mScriptCont.excavatorOn_Bool == false)
        {
            for (int i = 0; i < _wheelCollider.Length; i++)
            {
                _wheelCollider[i].brakeTorque = 500;
            }
        }
    }
    public void Light()
    {
        if(checkMovint_Int < 0)
        {
            reverse[0].enabled = true;
            reverse[1].enabled = true;
        }
        else
        {
            reverse[0].enabled = false;
            reverse[1].enabled = false;
        }
        if(Input.GetKeyDown(onLight) && onLight_Bool == true)
        {
            _light[0].enabled = true;
            _light[1].enabled = true;
            _light[2].enabled = true;
            _light[3].enabled = true;
            mScriptDis.light.color = new Color32(0, 255, 63, 255);
            onLight_Bool = false;
        }
        else if(Input.GetKeyDown(onLight) && onLight_Bool == false)
        {
            _light[0].enabled = false;
            _light[1].enabled = false;
            _light[2].enabled = false;
            _light[3].enabled = false;
            mScriptDis.light.color = new Color32(255, 255, 255, 25);
            onLight_Bool = true;
        }
        if(Input.GetKeyDown(lightCabin)&& lightCabin_Bool == true)
        {
            _light[4].enabled = true;
            _light[5].enabled = true;
            _light[6].enabled = true;
            _light[7].enabled = true;
            mScriptDis.lightCabin.color = new Color32(255,221,0,255);
            lightCabin_Bool = false;
        }
        else if (Input.GetKeyDown(lightCabin) && lightCabin_Bool == false)
        {
            _light[4].enabled = false;
            _light[5].enabled = false;
            _light[6].enabled = false;
            _light[7].enabled = false;
            mScriptDis.lightCabin.color = new Color32(255, 255, 255, 25);
            lightCabin_Bool = true;
        }
        if (mScriptCont.excavatorOn_Bool == true)
        {
            //Turn Signal
            if (Input.GetKeyDown(turnSignalKey) && turnSignal_Bool == true)
            {
                turnSignal_Bool = false;
                if (leftTurnSignal_Bool == false)
                {
                    leftTurnSignal_Bool = true;
                }
                if (rightTurnSignal_Bool == false)
                {
                    rightTurnSignal_Bool = true;
                }
                intLight = 3;
            }
            else if (Input.GetKeyDown(turnSignalKey) && turnSignal_Bool == false)
            {
                intLight = 0;
                turnSignal[0].enabled = false;
                turnSignal[1].enabled = false;
                mScriptDis.turnSignalLeft.color = new Color32(255, 255, 255, 25);
                mScriptDis.turnSignalRight.color = new Color32(255, 255, 255, 25);
                turnSignal_Bool = true;
            }
            //Left Turn Signal
            if (Input.GetKeyDown(leftTurnSignal) && leftTurnSignal_Bool == true)
            {
                leftTurnSignal_Bool = false;
                if (turnSignal_Bool == false)
                {
                    turnSignal_Bool = true;
                    turnSignal[0].enabled = false;
                    turnSignal[1].enabled = false;
                    mScriptDis.turnSignalLeft.color = new Color32(255, 255, 255, 25);
                    mScriptDis.turnSignalRight.color = new Color32(255, 255, 255, 25);
                }
                if (rightTurnSignal_Bool == false)
                {
                    rightTurnSignal_Bool = true;
                    turnSignal[1].enabled = false;
                    mScriptDis.turnSignalRight.color = new Color32(255, 255, 255, 25);
                }
                intLight = 1;
            }
            else if (Input.GetKeyDown(leftTurnSignal) && leftTurnSignal_Bool == false)
            {
                leftTurnSignal_Bool = true;
                turnSignal[0].enabled = false;
                mScriptDis.turnSignalLeft.color = new Color32(255, 255, 255, 25);
                intLight = 0;
            }
            //Right Turn Signal
            if (Input.GetKeyDown(rightTurnSignal) && rightTurnSignal_Bool == true)
            {
                rightTurnSignal_Bool = false;
                if (turnSignal_Bool == false)
                {
                    turnSignal_Bool = true;
                    turnSignal[0].enabled = false;
                    turnSignal[1].enabled = false;
                    mScriptDis.turnSignalLeft.color = new Color32(255, 255, 255, 25);
                    mScriptDis.turnSignalRight.color = new Color32(255, 255, 255, 25);
                }
                if (leftTurnSignal_Bool == false)
                {
                    leftTurnSignal_Bool = true;
                    turnSignal[0].enabled = false;
                    mScriptDis.turnSignalLeft.color = new Color32(255, 255, 255, 25);
                }
                intLight = 2;
            }
            else if (Input.GetKeyDown(rightTurnSignal) && rightTurnSignal_Bool == false)
            {
                rightTurnSignal_Bool = true;
                turnSignal[1].enabled = false;
                mScriptDis.turnSignalRight.color = new Color32(255, 255, 255, 25);
                intLight = 0;
            }
            if (intLight != 0)
            {
                if (checkLight == true)
                {
                    StartCoroutine("TurnSignal");
                    turnSignalSound.Play();
                    checkLight = false;
                }
            }
            else
            {
                StopCoroutine("TurnSignal");
                turnSignalSound.Stop();
                checkLight = true;
            }
        }
    }
    private void SoundEngine()
    {
        engineRPM = Mathf.Clamp((((Mathf.Abs((_wheelCollider[0].rpm + _wheelCollider[3].rpm)) * gearShiftRate) + minEngineRPM)) / (float)(currentGear + 1), minEngineRPM, maxEngineRPM);
        engineSound.pitch = Mathf.Lerp(engineSound.pitch, Mathf.Lerp(pitchSound, maxPitch, (engineRPM - minEngineRPM / 1.82f) / (maxEngineRPM + minEngineRPM)), Time.deltaTime * smoohtPitch);
       if(engineSound.pitch < 0.80f)
        {
            var s = smoke.GetComponent<ParticleSystem>().main;
            s.startColor = new Color(255, 255, 255, 255);
        }
        else if(engineSound.pitch > 0.88f)
        {
            var s = smoke.GetComponent<ParticleSystem>().main;
            s.startColor = colorSmoke;
        }
    }
    public void AnimationSteer()
    {
        if (Input.GetKey(KeyCode.A))
        {
            steeringRack.localPosition = Vector3.MoveTowards(steeringRack.localPosition, _minSteerRack, speedSteerRack * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.D))
        {
            steeringRack.localPosition = Vector3.MoveTowards(steeringRack.localPosition, _maxSteerRack, speedSteerRack * Time.deltaTime);
        }
        else
            steeringRack.localPosition = Vector3.MoveTowards(steeringRack.localPosition, _startSteerRack, speedSteerRack * Time.deltaTime * 1);
    }
    public void CardanAnimation()
    {
        if (checkMovint_Int > 0)
        {
            floatCardan += speedCardan * 10 * Time.deltaTime;
        }
        else if(checkMovint_Int < 0)
        {
            floatCardan -= speedCardan * 10 * Time.deltaTime;
        }
        var _car_A = Quaternion.AngleAxis(floatCardan, Vector3.forward);
        cardanFor_A.localRotation = Quaternion.Lerp(cardanFor_A.localRotation, _car_A, Time.deltaTime * speedCardan);
        cardanBack_A.localRotation = Quaternion.Lerp(cardanBack_A.localRotation, _car_A, Time.deltaTime * speedCardan);
        cardanCenter.localRotation = Quaternion.Lerp(cardanCenter.localRotation, _car_A, Time.deltaTime * speedCardan);
    }
}
