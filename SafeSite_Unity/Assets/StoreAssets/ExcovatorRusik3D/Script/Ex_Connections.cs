using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex_Connections : MonoBehaviour
{
    [HideInInspector]
    public Ex_Controller mScript;
    [HideInInspector]
    public Ex_ConnectionsTritronic mScriptTritronic;
    public KeyCode connect = KeyCode.C;
    [HideInInspector]
    public bool connect_Bool = true;
    public AudioSource lookSound;
    [HideInInspector]
    public int checkPoint = 1;

    void Update()
    {
        if (mScript != null)
        {
            if (mScript.attach_Bool == false)
            {
                if (connect_Bool == true)
                {
                    if (mScriptTritronic != null)
                    {
                        mScriptTritronic = null;
                    }
                    mScript = null;
                }
            }
        }
        ConnectEquipment();
    }
    public void ConnectEquipment()
    {
        if(mScript!= null && Input.GetKeyDown(connect) && connect_Bool == true)
        {
            mScript.pointConnectionIcon_A.enabled = false;
            mScript.pointConnectionIcon_B.enabled = false;
            mScript.StopCoroutine("ConnectedIcon");
            Destroy(gameObject.GetComponent<Rigidbody>());
            if (checkPoint == 1)
            {
                transform.SetParent(mScript.pointConnection0);
            }
            if (checkPoint == 2)
            {
                if (mScriptTritronic != null)
                {
                    transform.SetParent(mScriptTritronic.pointConnection1);
                }
            }
            transform.localPosition = new Vector3(0, 0, 0);
            transform.localRotation = Quaternion.Euler(0, 0, 0);
            lookSound.PlayOneShot(lookSound.clip);
            //Mitle
            if (gameObject.GetComponentInChildren<Ex_Mites>() != null)
            {
                gameObject.GetComponentInChildren<Ex_Mites>().mScriptC = mScript;
            }
            gameObject.GetComponentInParent<Ex_Hook>().mScriptConnection = this.gameObject.GetComponent<Ex_Connections>();
            mScript.blockConnection = false;
            mScript.blockConnectionTritronic = false;
            if (gameObject.GetComponent<Ex_Loader>() != null)
            {
                gameObject.GetComponent<Ex_Loader>().transform.localRotation = Quaternion.Euler(-101.19f, 0, 180);
                gameObject.GetComponent<Ex_Loader>().colliderLoader.enabled = false;
                gameObject.GetComponent<Ex_Loader>().mScriptController = gameObject.GetComponentInParent<Ex_Controller>();
                gameObject.GetComponent<Ex_Loader>().mScriptCar = gameObject.GetComponentInParent<Ex_CarController>();
            }
            connect_Bool = false;
        }
        else if(Input.GetKeyDown(connect) && connect_Bool == false)
        {
            mScript.blockConnection = true;
            //Mitle
            if (gameObject.GetComponentInChildren<Ex_Mites>() != null)
            {
                gameObject.GetComponentInChildren<Ex_Mites>().mScriptC = null;
            }
            mScript.ladleObjectCollider.GetComponent<MeshCollider>().enabled = false;
            if(checkPoint == 2)
            {
                mScriptTritronic.mScriptTritronic.rotor_B.GetComponent<BoxCollider>().enabled = false;
            }
            gameObject.GetComponentInParent<Ex_Hook>().mScriptConnection = null;
            mScript.blockTritronic_Bool = true;
            mScript.blockConnectionTritronic = true;
            mScript = null;
            mScriptTritronic = null;
            lookSound.PlayOneShot(lookSound.clip);
            if (gameObject.GetComponent<Ex_Loader>() != null)
            {
                gameObject.GetComponent<Ex_Loader>().mScriptController = null;
                gameObject.GetComponent<Ex_Loader>().mScriptCar = null;
                gameObject.GetComponent<Ex_Loader>().colliderLoader.enabled = true;
            }
            transform.parent = null;
            gameObject.AddComponent<Rigidbody>();
            gameObject.GetComponent<Rigidbody>().mass = 50;
            connect_Bool = true;
        }
    }
}
