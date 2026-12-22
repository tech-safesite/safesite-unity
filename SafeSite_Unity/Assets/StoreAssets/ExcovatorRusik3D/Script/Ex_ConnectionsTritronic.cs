using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class Ex_ConnectionsTritronic : MonoBehaviour
{
    [HideInInspector]
    public Ex_Tritronic mScriptTritronic;
    [HideInInspector]
    public Ex_Controller mScript;
    public KeyCode connect = KeyCode.C;
    public Image tritronicIcon;
    public Image connectUITimer;
    public Image displayTop_winD;
    public Text textAngleTritronicA;
    public Text textAngleTritronicB;
    [HideInInspector]
    public bool connect_Bool = true;
    public AudioSource lookSound;
    [Header("Equipment connection points")]
    public Transform pointConnection1;

    void Start()
    {
        mScriptTritronic = gameObject.GetComponent<Ex_Tritronic>();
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
                }
            }
        }
        Connections();
        if (connect_Bool == false)
        {
            if (Input.GetKey(connect))
            {
                connectUITimer.fillAmount += Time.deltaTime;
            }
            else
                connectUITimer.fillAmount -= Time.deltaTime;
        }
    }
    public void Connections()
    {
        if (mScript != null && Input.GetKeyDown(connect) && connect_Bool == true)
        {
            mScript.pointConnectionIcon_A.enabled = false;
            mScript.pointConnectionIcon_B.enabled = false;
            mScript.StopCoroutine("ConnectedIcon");
            Destroy(gameObject.GetComponent<Rigidbody>());
            transform.SetParent(mScript.pointConnection0);
            transform.localPosition = new Vector3(0, 0, 0);
            transform.localRotation = Quaternion.Euler(0, 0, 0);
            lookSound.PlayOneShot(lookSound.clip);
            mScript = gameObject.GetComponentInParent<Ex_Controller>();
            gameObject.GetComponentInParent<Ex_Controller>().mScriptT = gameObject.GetComponent<Ex_Tritronic>();
            gameObject.GetComponentInChildren<Ex_Tritronic>().mScriptC = gameObject.GetComponentInParent<Ex_Controller>();
            gameObject.GetComponentInParent<Ex_Hook>().mScriptCT = this.gameObject.GetComponent<Ex_ConnectionsTritronic>();
            tritronicIcon.enabled = true;
            displayTop_winD.enabled = true;
            textAngleTritronicA.enabled = true;
            textAngleTritronicB.enabled = true;
            connect_Bool = false;
        }
        else if (connectUITimer.fillAmount == 1)
        {
            if (connect_Bool == false && mScript.blockTritronic_Bool == true)
            {
                mScriptTritronic.timeEnambledCollider = 1;
                mScript.ladleObjectCollider.GetComponent<MeshCollider>().enabled = false;
                mScript.mScriptT = null;
                if (!lookSound.isPlaying)
                {
                    lookSound.PlayOneShot(lookSound.clip);
                }
                gameObject.GetComponentInParent<Ex_Hook>().mScriptCT = null;
                transform.parent = null;
                gameObject.AddComponent<Rigidbody>();
                gameObject.GetComponent<Rigidbody>().mass = 50;
                connectUITimer.fillAmount = 0;
                tritronicIcon.enabled = false;
                displayTop_winD.enabled = false;
                textAngleTritronicA.enabled = false;
                textAngleTritronicB.enabled = false;
                connect_Bool = true;
            }
        }
    }
}