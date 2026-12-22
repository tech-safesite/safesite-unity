using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Ex_Piles : MonoBehaviour
{
    public Ex_CarController mScript;
    [HideInInspector]
    public Ex_Hook mScriptH;
    [HideInInspector]
    public Ex_ConnectionsPiles mScriptCP;
    public Transform rotor;
    public Transform pilesDetal1;
    public Transform pilesDetaliLeft;
    public Transform pilesDetaliRight;
    public Transform pointLineHookLeft;
    public Transform pointLineHookRight;
    public Transform hookLeft;
    public Transform hookRight;
    public Transform pilesDetal4A;
    public Transform pilesDetal4B;
    [HideInInspector]
    public int pilesDeta4_Int = 0;
    [HideInInspector]
    public int pilesDeta1_Int = 0;
    public Material materialLine_Molot;
    public float cableStart = 0.037f;
    public float cableEnd = 0.037f;
    public Transform pointCableLeft_A1;
    public Transform pointCableLeft_A2;
    public Transform pointCableRight_A1;
    public Transform pointCableRight_A2;
    private LineRenderer ren_ALeft;
    private LineRenderer ren_ARight;
    private LineRenderer ren_hookLeft;
    private LineRenderer ren_hookRight;
    public float speedСapture = 2.7f;
    public Transform anchorHook;
    [HideInInspector]
    public Transform _anchorPiles;
    [HideInInspector]
    public bool anchorHook_Bool = true;
    [Header("Hammer lift control")]
    public Transform pilesDetaliMolot_A;
    public KeyCode upMolot = KeyCode.Q;
    public KeyCode downMolot = KeyCode.E;
    public float upPosition = 0;
    public float dowPosition = 0;
    public float speedMolot = 0.45f;
    private Vector3 posUp;
    private Vector3 posDown;
    public float pitchSoundMolot = 1f;
    private float _pitchEx = 0;
    private bool addingHook = true;
    private bool blockHammerMove = true;
    [Header("Animation Piles")]
    public KeyCode startMolot = KeyCode.R;
    [HideInInspector]
    public bool startMolot_Bool = true;
    public Transform pilesDetaliMolot_B;
    public float upPositionMolotB = 0;
    public float downPositionMolot_B = 0;
    private Vector3 upPosMolot;
    private Vector3 downPosMolot;
    public float anglePilesDisplay = 0;
    [Header("Key speedMolot control")]
    public KeyCode increase = KeyCode.Plus;
    public KeyCode decrease = KeyCode.Minus;
    [HideInInspector]
    public string displayPiles;
    private int speedMolot_Int = 0;
    [Header("Mode Speed 1")]
    public float speedUpMolotMode1 = 0.4f;
    public float speedDownMolotMode1 = 3;
    [Header("Mode Speed 2")]
    public float speedUpMolotMode2 = 0.4f;
    public float speedDownMolotMode2 = 3;
    [Header("Mode Speed 3")]
    public float speedUpMolotMode3 = 0.4f;
    public float speedDownMolotMode3 = 3;
    private float speedUpM = 0;
    private float speedDownM = 0;
    private int switchMolot_B = 0;
    private bool detachCargoPiles = true;
    private int detachCargoPilesBlock = 0;
    public AudioClip pilesClip;
    // Checks distance "Piles" from the ground to activate pile driving
    public Transform pointCheckPiles;
    private float _pointCheckPiles = 0;
    // Removes a component when it has timed out
    private float destroyComponent = 0;
    private bool destroyComponent_Bool = true;
    private bool isPlayerCoroutine = true;
    private float distanceAnchor = 0;
    public ParticleSystem smokePilesA;
    public ParticleSystem smokePilesB;

    void Start()
    {
        ren_ALeft = pointCableLeft_A1.GetComponent<LineRenderer>();
        ren_ARight = pointCableRight_A1.GetComponent<LineRenderer>();
        pointCableLeft_A1.GetComponent<LineRenderer>().enabled = true;
        pointCableRight_A1.GetComponent<LineRenderer>().enabled = true;
        mScriptCP = gameObject.GetComponent<Ex_ConnectionsPiles>();
        //Molot A
        posUp = new Vector3(pilesDetaliMolot_A.localPosition.x, upPosition, pilesDetaliMolot_A.localPosition.z);
        posDown = new Vector3(pilesDetaliMolot_A.localPosition.x, dowPosition, pilesDetaliMolot_A.localPosition.z);
        //Molot B
        upPosMolot = new Vector3(pilesDetaliMolot_B.localPosition.x, upPositionMolotB, pilesDetaliMolot_B.localPosition.z);
        downPosMolot = new Vector3(pilesDetaliMolot_B.localPosition.x, downPositionMolot_B, pilesDetaliMolot_B.localPosition.z);
        speedMolot_Int = 1;
        speedUpM = speedUpMolotMode1;
        speedDownM = speedDownMolotMode1;
        displayPiles = "Mode1";
        smokePilesA.Stop();
        smokePilesB.Stop();
    }
    void Update()
    {
        if (mScriptCP.connect_Bool == false && mScript.pover_Bool == false)
        {
            Molot();
            // Connected CargoPiles
            if (Input.GetKeyDown(mScriptCP.connect) && mScriptH.cargoIcon.enabled == true)
            {
                Cargo();
            }
            else if (Input.GetKeyDown(mScriptCP.connect) && anchorHook_Bool == false)
            {
                Cargo();
            }
            // Check Cargo
            Ray ray_A = new Ray(anchorHook.transform.position, transform.TransformDirection(-Vector3.up));
            RaycastHit hit;
            int layerCargoPiles = (1 << 9);
            if (Physics.Raycast(ray_A, out hit, 1.2f, layerCargoPiles))
            {
                distanceAnchor = Vector3.Distance(anchorHook.position, hit.collider.GetComponent<Ex_CargoPiles>().transform.position);
                if (isPlayerCoroutine == true)
                {
                    if (distanceAnchor < 1)
                    {
                        mScriptH.cargoIcon.enabled = true;
                        mScriptH.StartCoroutine("IconCargo");
                        isPlayerCoroutine = false;
                        _anchorPiles = hit.collider.GetComponent<Ex_CargoPiles>().transform;
                        hit.collider.GetComponent<Ex_CargoPiles>().mScriptP = gameObject.GetComponent<Ex_Piles>();
                    }
                }
            }
            else
            {
                mScriptH.cargoIcon.enabled = false;
                mScriptH.StopCoroutine("IconCargo");
                mScriptH.cargoIcon2.enabled = false;
                isPlayerCoroutine = true;
            }
            //Animation Piles
            if (Input.GetKeyDown(startMolot) && gameObject.GetComponentInChildren<Ex_CargoPiles>() != null && _pointCheckPiles < 0.15f)
            {
                SoundPitch();
                startMolot_Bool = false;
                switchMolot_B = 1;
            }
            else if (Input.GetKeyUp(startMolot))
            {
                startMolot_Bool = true;
                smokePilesA.Stop();
                smokePilesB.Stop();
            }
            // Detach Cargo Piles
            if (gameObject.GetComponentInChildren<Ex_CargoPiles>() != null)
            {
                if (Input.GetKeyDown(mScriptCP.connect) && pilesDetaliMolot_A.localPosition.y < 4.45f)
                {
                    detachCargoPiles = false;
                    _anchorPiles.GetComponentInChildren<Ex_CargoPiles>().transform.parent = null;
                }
            }
        }
        PanelInfoPiles();
        Cable();
        if (detachCargoPiles == true)
        {
            PilesAnimationStart();
            PilesAnimationEnd();
            PilesAnim();
        }
        DetachCargoPiles();
        // Removes a component when it has timed out
        if (destroyComponent_Bool == false)
        {
            destroyComponent -= Time.deltaTime;
            if (destroyComponent < 0.1f)
            {
                DestroyImmediate(gameObject.GetComponent<ConstantForce>());
                destroyComponent_Bool = true;
            }
        }
        // Checks distance "Piles" from the ground to activate pile driving
        if (_anchorPiles != null)
        {
            if (gameObject.GetComponentInChildren<Ex_CargoPiles>() != null)
            {
                Debug.DrawRay(pointCheckPiles.transform.position, pointCheckPiles.TransformDirection(-Vector3.up) * 1, Color.green);
                Ray checkPiles = new Ray(pointCheckPiles.transform.position, pointCheckPiles.TransformDirection(-Vector3.up));
                RaycastHit hitCP;
                if (Physics.Raycast(checkPiles, out hitCP, 1.2f))
                {
                    _pointCheckPiles = hitCP.distance;           
                    anglePilesDisplay = Vector3.Angle(hitCP.normal, transform.up);
                }
            }
            if(gameObject.GetComponentInChildren<Ex_CargoPiles>() != null && pilesDetaliMolot_A.localPosition.y < 4.72f)
            {
               gameObject.GetComponentInParent<Ex_Controller>().blockArrowIfPiles = false;
            }
        }
    }
    public void AddingHook()
    {
        if (addingHook == true)
        {
            pilesDetaliMolot_A.GetComponent<BoxCollider>().enabled = false;
            pilesDetaliMolot_A.gameObject.AddComponent<Rigidbody>();
            pilesDetaliMolot_A.GetComponent<Rigidbody>().isKinematic = true;
            hookLeft.GetComponent<ConfigurableJoint>().connectedBody = pilesDetaliMolot_A.GetComponent<Rigidbody>();
            hookRight.GetComponent<ConfigurableJoint>().connectedBody = pilesDetaliMolot_A.GetComponent<Rigidbody>();
            hookLeft.gameObject.SetActive(true);
            hookRight.gameObject.SetActive(true);
            hookLeft.GetComponent<Rigidbody>().isKinematic = false;
            hookRight.GetComponent<Rigidbody>().isKinematic = false;
            hookLeft.GetComponent<ConfigurableJoint>().anchor = new Vector3(0, 0.44f, 0);
            hookRight.GetComponent<ConfigurableJoint>().anchor = new Vector3(0, 0.44f, 0);
            hookRight.GetComponent<ConfigurableJoint>().connectedAnchor = pointLineHookRight.localPosition;
            hookLeft.GetComponent<ConfigurableJoint>().connectedAnchor = pointLineHookLeft.localPosition;
            ren_hookLeft = pointLineHookLeft.GetComponent<LineRenderer>();
            ren_hookRight = pointLineHookRight.GetComponent<LineRenderer>();
            pointLineHookLeft.GetComponent<LineRenderer>().enabled = true;
            pointLineHookRight.GetComponent<LineRenderer>().enabled = true;
            addingHook = false;
        }
        else if (addingHook == false)
        {
            hookLeft.gameObject.SetActive(false);
            hookRight.gameObject.SetActive(false);
            hookLeft.GetComponent<Rigidbody>().isKinematic = true;
            hookRight.GetComponent<Rigidbody>().isKinematic = true;
            if (gameObject.GetComponent<ConstantForce>() == null)
            {
                gameObject.AddComponent<ConstantForce>();
            }
            gameObject.GetComponent<ConstantForce>().force = new Vector3(0, 0, 250);
            DestroyImmediate(pilesDetaliMolot_A.GetComponent<Rigidbody>());
            pilesDetaliMolot_A.GetComponent<BoxCollider>().enabled = true;
            destroyComponent_Bool = false;
            destroyComponent = 1.5f;
            pointLineHookLeft.GetComponent<LineRenderer>().enabled = false;
            pointLineHookRight.GetComponent<LineRenderer>().enabled = false;
            addingHook = true;
        }
    }
    public void PilesAnimationStart()
    {
        if (anchorHook_Bool == true)
        {
            if (pilesDeta4_Int == 1)
            {
                pilesDetal4A.localRotation = Quaternion.Lerp(pilesDetal4A.localRotation, Quaternion.Euler(-23.116f, 0, 0), speedСapture * Time.deltaTime);
                pilesDetal4B.localRotation = Quaternion.Lerp(pilesDetal4B.localRotation, Quaternion.Euler(23.116f, 0, 0), speedСapture * Time.deltaTime);
            }
            else if (pilesDeta4_Int == 2)
            {
                pilesDetal4A.localRotation = Quaternion.Euler(0, 0, 0);
                pilesDetal4B.localRotation = Quaternion.Euler(0, 0, 0);
            }
            if (pilesDeta1_Int == 1)
            {
                pilesDetaliLeft.localRotation = Quaternion.Lerp(pilesDetaliLeft.localRotation, Quaternion.Euler(0, -92, 0), speedСapture * Time.deltaTime);
                pilesDetaliRight.localRotation = Quaternion.Lerp(pilesDetaliRight.localRotation, Quaternion.Euler(0, 92, 0), speedСapture * Time.deltaTime);
            }
            else if (pilesDeta1_Int == 2)
            {
                pilesDetaliLeft.localRotation = Quaternion.Euler(0, 0, 0);
                pilesDetaliRight.localRotation = Quaternion.Euler(0, 0, 0);
            }
        }
    }
    public void PilesAnimationEnd()
    {
        if (anchorHook_Bool == false)
        {
            if (pilesDetaliMolot_A.localPosition.y > 4.3f)
            {
                blockHammerMove = false;
                if (pilesDetaliMolot_A.localPosition.y != upPosition)
                {
                    pilesDetaliMolot_A.localPosition = Vector3.MoveTowards(pilesDetaliMolot_A.localPosition, posUp, speedMolot * Time.deltaTime);
                }
            }
            if (pilesDetaliMolot_A.localPosition.y == upPosition)
            {
                pilesDetal4A.localRotation = Quaternion.Lerp(pilesDetal4A.localRotation, Quaternion.Euler(0, 0, 0), speedСapture * Time.deltaTime);
                pilesDetal4B.localRotation = Quaternion.Lerp(pilesDetal4B.localRotation, Quaternion.Euler(0, 0, 0), speedСapture * Time.deltaTime);
                pilesDetaliLeft.localRotation = Quaternion.Lerp(pilesDetaliLeft.localRotation, Quaternion.Euler(0, 0, 0), speedСapture * Time.deltaTime);
                pilesDetaliRight.localRotation = Quaternion.Lerp(pilesDetaliRight.localRotation, Quaternion.Euler(0, 0, 0), speedСapture * Time.deltaTime);
            }
            if (pilesDetaliMolot_A.localPosition.y == upPosition && pilesDetal4A.localRotation.y == 0)
            {
                DestroyImmediate(_anchorPiles.GetComponentInParent<Ex_CargoPiles>().GetComponent<ConfigurableJoint>());
                DestroyImmediate(_anchorPiles.GetComponentInParent<Ex_CargoPiles>().GetComponent<Rigidbody>());
                _anchorPiles.GetComponentInParent<Ex_CargoPiles>().GetComponent<BoxCollider>().enabled = false;
                _anchorPiles.GetComponentInParent<Ex_CargoPiles>().transform.SetParent(anchorHook);
                _anchorPiles.GetComponentInParent<Ex_CargoPiles>().transform.localPosition = new Vector3(0, _anchorPiles.GetComponentInParent<Ex_CargoPiles>().transform.localPosition.y, 0);
                _anchorPiles.GetComponentInParent<Ex_CargoPiles>().transform.localRotation = Quaternion.Euler(0, 0, 0);
                _anchorPiles.localPosition = Vector3.MoveTowards(_anchorPiles.localPosition, new Vector3(0, 0, 0), speedMolot * Time.deltaTime);
            }
            if (_anchorPiles.position.y == anchorHook.position.y)
            {
                anchorHook_Bool = true;
                anchorHook.GetComponent<LineRenderer>().enabled = false;
                pilesDeta1_Int = 0;
                pilesDeta4_Int = 0;
            }
        }
    }
    public void PilesAnim()
    {
        if (startMolot_Bool == false && pilesDetaliMolot_A.localPosition.y != dowPosition)
        {
            if (pilesDetaliMolot_B.localPosition.y == downPositionMolot_B)
            {
                switchMolot_B = 1;
            }
            else if (pilesDetaliMolot_B.localPosition.y == upPositionMolotB)
            {
                switchMolot_B = 2;
            }
            if (switchMolot_B == 1)
            {
                pilesDetaliMolot_B.localPosition = Vector3.MoveTowards(pilesDetaliMolot_B.localPosition, upPosMolot, speedUpM * Time.deltaTime);
                smokePilesA.Stop();
                smokePilesB.Stop();
            }
            else if (switchMolot_B == 2)
            {
                pilesDetaliMolot_B.localPosition = Vector3.MoveTowards(pilesDetaliMolot_B.localPosition, downPosMolot, speedDownM * Time.deltaTime);
                pilesDetaliMolot_A.localPosition = Vector3.MoveTowards(pilesDetaliMolot_A.localPosition, posDown, speedMolot * Time.deltaTime);
                if (!mScriptCP.pilesSound.isPlaying)
                {
                    mScriptCP.pilesSound.PlayOneShot(pilesClip);
                    smokePilesA.Play();
                    smokePilesB.Play();
                }
            }
        }
    }
    public void Molot()
    {
        if (Input.GetKey(upMolot) && gameObject.GetComponentInChildren<Ex_CargoPiles>() == null)
        {
            pilesDetaliMolot_A.localPosition = Vector3.MoveTowards(pilesDetaliMolot_A.localPosition, posUp, speedMolot * Time.deltaTime);
            SoundPitch();
            _pitchEx = pitchSoundMolot;
        }
        else if (Input.GetKey(downMolot) && gameObject.GetComponentInChildren<Ex_CargoPiles>() == null)
        {
            pilesDetaliMolot_A.localPosition = Vector3.MoveTowards(pilesDetaliMolot_A.localPosition, posDown, speedMolot * Time.deltaTime);
            SoundPitch();
            _pitchEx = pitchSoundMolot;
        }
    }
    public void Cable()
    {
        Vector3[] lineALeft = new Vector3[2];
        lineALeft[0] = new Vector3(pointCableLeft_A1.position.x, pointCableLeft_A1.position.y, pointCableLeft_A1.position.z);
        lineALeft[1] = new Vector3(pointCableLeft_A2.position.x, pointCableLeft_A2.position.y, pointCableLeft_A2.position.z);
        ren_ALeft.positionCount = lineALeft.Length;
        ren_ALeft.SetPositions(lineALeft);
        ren_ALeft.material = materialLine_Molot;
        ren_ALeft.startWidth = cableStart;
        ren_ALeft.endWidth = cableEnd;

        Vector3[] lineARight = new Vector3[2];
        lineARight[0] = new Vector3(pointCableRight_A1.position.x, pointCableRight_A1.position.y, pointCableRight_A1.position.z);
        lineARight[1] = new Vector3(pointCableRight_A2.position.x, pointCableRight_A2.position.y, pointCableRight_A2.position.z);
        ren_ARight.positionCount = lineARight.Length;
        ren_ARight.SetPositions(lineARight);
        ren_ARight.material = materialLine_Molot;
        ren_ARight.startWidth = cableStart;
        ren_ARight.endWidth = cableEnd;
        if (addingHook == false)
        {
            Vector3[] lineHook_ALeft = new Vector3[2];
            lineHook_ALeft[0] = new Vector3(pointLineHookLeft.position.x, pointLineHookLeft.position.y, pointLineHookLeft.position.z);
            lineHook_ALeft[1] = new Vector3(hookLeft.position.x, hookLeft.position.y, hookLeft.position.z);
            ren_hookLeft.positionCount = lineHook_ALeft.Length;
            ren_hookLeft.SetPositions(lineHook_ALeft);
            ren_hookLeft.material = materialLine_Molot;
            ren_hookLeft.startWidth = cableStart;
            ren_hookLeft.endWidth = cableEnd;

            Vector3[] lineHook_ARight = new Vector3[2];
            lineHook_ARight[0] = new Vector3(pointLineHookRight.position.x, pointLineHookRight.position.y, pointLineHookRight.position.z);
            lineHook_ARight[1] = new Vector3(hookRight.position.x, hookRight.position.y, hookRight.position.z);
            ren_hookRight.positionCount = lineHook_ARight.Length;
            ren_hookRight.SetPositions(lineHook_ARight);
            ren_hookRight.material = materialLine_Molot;
            ren_hookRight.startWidth = cableStart;
            ren_hookRight.endWidth = cableEnd;
        }
        if (anchorHook_Bool == false)
        {
            Vector3[] linePiles = new Vector3[2];
            linePiles[0] = new Vector3(anchorHook.position.x, anchorHook.position.y, anchorHook.position.z);
            linePiles[1] = new Vector3(_anchorPiles.position.x, _anchorPiles.position.y, _anchorPiles.position.z);
            anchorHook.GetComponent<LineRenderer>().positionCount = linePiles.Length;
            anchorHook.GetComponent<LineRenderer>().SetPositions(linePiles);
            anchorHook.GetComponent<LineRenderer>().material = materialLine_Molot;
            anchorHook.GetComponent<LineRenderer>().startWidth = cableStart;
            anchorHook.GetComponent<LineRenderer>().endWidth = cableEnd;
        }
    }
    public void SoundPitch()
    {
        if (mScript != null)
        {
            mScript.engineSound.pitch = Mathf.Lerp(mScript.engineSound.pitch, _pitchEx, Time.deltaTime * 10);
        }
    }
    public void Cargo()
    {
        if (anchorHook_Bool == true && distanceAnchor < 1)
        {
            anchorHook.GetComponent<LineRenderer>().enabled = true;
            _anchorPiles.GetComponentInParent<Ex_CargoPiles>().AddConfigurableJoint();
            _anchorPiles.GetComponentInParent<Ex_CargoPiles>().gameObject.layer = 2;
            mScriptCP.pilesSound.PlayOneShot(mScriptCP.lookClip);
            anchorHook_Bool = false;
        }
        else if (anchorHook_Bool == false)
        {
            anchorHook.GetComponent<LineRenderer>().enabled = false;
            DestroyImmediate(_anchorPiles.GetComponentInParent<Ex_CargoPiles>().GetComponent<ConfigurableJoint>());
            _anchorPiles.GetComponentInParent<Ex_CargoPiles>().GetComponent<Rigidbody>().linearDamping = 0;
            _anchorPiles.GetComponentInParent<Ex_CargoPiles>().gameObject.layer = 9;
            _anchorPiles.GetComponentInParent<Ex_CargoPiles>().gameObject.AddComponent<ConstantForce>();
            _anchorPiles.GetComponentInParent<Ex_CargoPiles>().GetComponent<ConstantForce>().force = new Vector3(0, -0.01f, 0);
            _anchorPiles.GetComponentInParent<Ex_CargoPiles>().destorConstanceForce = false;
            _anchorPiles.GetComponentInParent<Ex_CargoPiles>().timeDestroyComponent = 3;
            _anchorPiles = null;
            anchorHook_Bool = true;
        }
    }
    public void DetachCargoPiles()
    {
        if (detachCargoPiles == false)
        {
            Vector3 posPiles = new Vector3(pilesDetaliMolot_A.localPosition.x, pilesDetaliMolot_A.localPosition.y + 0.001f, pilesDetaliMolot_A.localPosition.z);
            pilesDetaliMolot_A.localPosition = Vector3.MoveTowards(pilesDetaliMolot_A.localPosition, posPiles, speedMolot * Time.deltaTime);
            pilesDetal4A.localRotation = Quaternion.Lerp(pilesDetal4A.localRotation, Quaternion.Euler(-23.116f, 0, 0), speedСapture * Time.deltaTime);
            pilesDetal4B.localRotation = Quaternion.Lerp(pilesDetal4B.localRotation, Quaternion.Euler(23.116f, 0, 0), speedСapture * Time.deltaTime);
            pilesDetaliLeft.localRotation = Quaternion.Lerp(pilesDetaliLeft.localRotation, Quaternion.Euler(0, -92, 0), speedСapture * Time.deltaTime);
            pilesDetaliRight.localRotation = Quaternion.Lerp(pilesDetaliRight.localRotation, Quaternion.Euler(0, 92, 0), speedСapture * Time.deltaTime);
            detachCargoPilesBlock = 1;
        }
        if (detachCargoPilesBlock == 1 && pilesDetaliRight.localEulerAngles.y > 91)
        {
            _anchorPiles.GetComponentInParent<Ex_CargoPiles>().gameObject.GetComponent<BoxCollider>().enabled = true;
            _anchorPiles = null;
             detachCargoPiles = true;
            gameObject.GetComponentInParent<Ex_Controller>().blockArrowIfPiles = true;
            detachCargoPilesBlock = 0;
        }
    }
    public void PanelInfoPiles()
    {
        if(mScriptCP.displayTop_winC.enabled == true)
        {
            
            mScriptCP.textDistance.text = Mathf.Abs(pilesDetaliMolot_A.localPosition.y).ToString("0.00"+"m");
            mScriptCP.textMetrS.text = displayPiles.ToString();
            mScriptCP.textAnglePiles.text = anglePilesDisplay.ToString("0" + "c");
            if (Input.GetKeyDown(increase))
            {
                if (speedMolot_Int < 3)
                {
                    speedMolot_Int += 1;
                }
                if (speedMolot_Int == 1)
                {
                    speedUpM = speedUpMolotMode1;
                    speedDownM = speedDownMolotMode1;
                    displayPiles = "Mode1";
                }
                if (speedMolot_Int == 2)
                {
                    speedUpM = speedUpMolotMode2;
                    speedDownM = speedDownMolotMode2;
                    displayPiles = "Mode2";
                }
                 if(speedMolot_Int == 3)
                {
                    speedUpM = speedUpMolotMode3;
                    speedDownM = speedDownMolotMode3;
                    displayPiles = "Mode3";
                }
            }
            else if (Input.GetKeyDown(decrease))
            {
                if (speedMolot_Int > 0)
                {
                    speedMolot_Int -= 1;
                }
                if (speedMolot_Int == 1)
                {
                    speedUpM = speedUpMolotMode1;
                    speedDownM = speedDownMolotMode1;
                    displayPiles = "Mode1";
                }
                 if (speedMolot_Int == 2)
                {
                    speedUpM = speedUpMolotMode2;
                    speedDownM = speedDownMolotMode2;
                    displayPiles = "Mode2";
                }
                if (speedMolot_Int == 3)
                {
                    speedUpM = speedUpMolotMode3;
                    speedDownM = speedDownMolotMode3;
                    displayPiles = "Mode3";
                }
            }
        }
    }
 }
