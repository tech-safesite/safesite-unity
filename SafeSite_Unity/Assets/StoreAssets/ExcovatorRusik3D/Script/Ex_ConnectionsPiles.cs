using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Ex_ConnectionsPiles : MonoBehaviour
{
    [HideInInspector]
    public Ex_Piles mScriptP;
    public KeyCode connect = KeyCode.C;
    [HideInInspector]
    public bool connect_Bool = true;
    public AudioSource pilesSound;
    public AudioClip lookClip;
    [HideInInspector]
    public Ex_Controller mScript;
    public GameObject boltPiles;
    public GameObject pilesDetali0;
    public Image pilesImage;
    public Image timerPiles;
    public Image displayError;
    public Image displayTop_winC;
    public Text textDistance;
    public Text textMetrS;
    public Text textAnglePiles;
    [Header("How much the excavator boom speed will be reduced")]
    public float _speedPiles = 0;
    private float _сurrentSpeed = 0;

     void Start()
    {
        mScriptP = gameObject.GetComponent<Ex_Piles>();
    }
    void Update()
    {
        if (mScript != null)
        {
            if (mScript.attach_Bool == false)
            {
                if (connect_Bool == true)
                {
                    mScript = null;
                    mScriptP.pilesDeta1_Int = 0;
                }
            }
            if(connect_Bool == false && gameObject.GetComponentInChildren<Ex_CargoPiles>() == null)
            {
                if (Input.GetKey(connect))
                {
                    timerPiles.fillAmount += Time.deltaTime;
                }
                else timerPiles.fillAmount -= Time.deltaTime;
            }
            if(Input.GetKey(connect) && gameObject.GetComponentInChildren<Ex_CargoPiles>() != null)
            {
                displayError.enabled = true;
            }
            else
            {
                displayError.enabled = false;
            }
        }
        Connections();
    }
    public void Connections()
    {
        if(mScript != null && Input.GetKeyDown(connect)  && connect_Bool == true)
        {
            Destroy(gameObject.GetComponent<Rigidbody>());
            transform.SetParent(mScript.pointConnection0);
            mScript.StopCoroutine("ConnectedIcon");
            mScript.pointConnectionIcon_A.enabled = false;
            mScript.pointConnectionIcon_B.enabled = false;
            transform.localPosition = new Vector3(0, 0, 0);
            transform.localRotation = Quaternion.Euler(5.151f, 0, 0);
            mScript.floatLadle = 0.7411536f;
            mScript.ladleObject.localRotation = Quaternion.Euler(-5.209f, 0, 0);
            pilesSound.PlayOneShot(lookClip);
            mScript.mScriptPiles = this.gameObject.GetComponent<Ex_ConnectionsPiles>();
            mScript.blockConnection = false;
            mScript.boltArrow1.SetActive(false);
            boltPiles.SetActive(true);
            pilesDetali0.SetActive(true);
            mScriptP.pilesDeta4_Int = 1;
            mScriptP.pilesDeta1_Int = 1;
            mScriptP.AddingHook();
            pilesImage.enabled = true;
            mScriptP.mScriptH = gameObject.GetComponentInParent<Ex_Hook>();
            _сurrentSpeed = mScript.speed;
            mScript._speed = _speedPiles;
            mScript.speed = _speedPiles;
            mScript.blockArrowLadle = false;
            displayTop_winC.enabled = true;
            textDistance.enabled = true;
            textMetrS.enabled = true;
            textAnglePiles.enabled = true;
            connect_Bool = false;
        }
        else if(timerPiles.fillAmount == 1 && connect_Bool == false && mScriptP.anchorHook_Bool == true)
        {
                mScript.blockConnection = true;
                mScript.boltArrow1.gameObject.SetActive(true);
                boltPiles.SetActive(false);
                pilesDetali0.SetActive(false);
                mScript.ladleObjectCollider.GetComponent<MeshCollider>().enabled = false;
                mScript.arrow1.GetComponent<MeshCollider>().enabled = false;
                mScript.leverArm_B.GetComponent<MeshCollider>().enabled = false;
                mScriptP.mScriptH = null;
                mScript.mScriptPiles = null;
                mScript.speed = _сurrentSpeed;
                mScript._speed = mScript.speed;
                _сurrentSpeed = 0;
                mScript.blockArrowLadle = true;
                mScript = null;
                pilesSound.PlayOneShot(lookClip);
                transform.parent = null;
                gameObject.AddComponent<Rigidbody>();
                gameObject.GetComponent<Rigidbody>().mass = 50;
                mScriptP.pilesDeta4_Int = 2;
                mScriptP.pilesDeta1_Int = 2;
                mScriptP.AddingHook();
                pilesImage.enabled = false;
                timerPiles.fillAmount = 0;
                displayTop_winC.enabled = false;
                textDistance.enabled = false;
                textMetrS.enabled = false;
                textAnglePiles.enabled = false;
                connect_Bool = true;
        }
    }
}
