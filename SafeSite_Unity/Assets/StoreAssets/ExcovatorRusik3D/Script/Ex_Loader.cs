using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex_Loader : MonoBehaviour
{
    private Ex_Connections mScript;
    [HideInInspector]
    public Ex_Controller mScriptController;
    [HideInInspector]
    public Ex_CarController mScriptCar;
    public KeyCode upKey = KeyCode.Alpha1;
    public KeyCode downKey = KeyCode.Alpha2;
    public float speed = 5;
    public float pitchSound = 1f;
    private float _pitchEx = 0;
    public Transform leftLoader;
    public float upPosition_Left = 0;
    public float downPosition_Left = 0;
    private Vector3 posUp_Left;
    private Vector3 posDown_Left;
    public Transform rightLoader;
    public float upPosition_Right = 0;
    public float downPosition_Right = 0;
    private Vector3 posUp_Right;
    private Vector3 posDown_Right;
    public BoxCollider colliderLoader;

     void Start()
    {
        posUp_Left = new Vector3(upPosition_Left, leftLoader.localPosition.y, leftLoader.localPosition.z);
        posDown_Left = new Vector3(downPosition_Left, leftLoader.localPosition.y, leftLoader.localPosition.z);
        posUp_Right = new Vector3(upPosition_Right, rightLoader.localPosition.y, rightLoader.localPosition.z);
        posDown_Right = new Vector3(downPosition_Right, rightLoader.localPosition.y, rightLoader.localPosition.z);
        mScript = gameObject.GetComponent<Ex_Connections>();
    }
    void Update()
    {
        AnimationLoader();
    }
    public void SoundPitch()
    {
        if (mScript != null)
        {
            mScriptCar.engineSound.pitch = Mathf.Lerp(mScriptCar.engineSound.pitch, _pitchEx, Time.deltaTime * 10);
        }
    }
    public void AnimationLoader()
    {
        if(mScript.connect_Bool == false && mScriptController.excavatorOn_Bool == false)
        {
            if (Input.GetKey(upKey))
            {
                leftLoader.localPosition = Vector3.MoveTowards(leftLoader.localPosition, posUp_Left, speed * Time.deltaTime);
                rightLoader.localPosition = Vector3.MoveTowards(rightLoader.localPosition, posUp_Right, speed * Time.deltaTime);
                _pitchEx = pitchSound;
                SoundPitch();
            }
            else if (Input.GetKey(downKey))
            {
                leftLoader.localPosition = Vector3.MoveTowards(leftLoader.localPosition, posDown_Left, speed * Time.deltaTime);
                rightLoader.localPosition = Vector3.MoveTowards(rightLoader.localPosition, posDown_Right, speed * Time.deltaTime);
                _pitchEx = pitchSound;
                SoundPitch();
            }
        }
    }
}
