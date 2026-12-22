using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex_Camera : MonoBehaviour
{
    //   public KeyCode menyHover = KeyCode.L;
    public KeyCode _camera = KeyCode.P;
    public Transform targetCam;
    [HideInInspector]
    public float distance = 6f;
    private float horizontal = 0f;
    private float h = 0f;
    private float vertical = 0f;
    private float v = 0f;
    public float speed = 2;
    public float smooth = 0.5f;
    private float yMinLi = 0f;
    private float yMaxLi = 90f;
    public float minDistanceX = 8.5f;
    public float maxDistanceX = 50f;
    private int _cameraNext = 1;
    public Transform pointCameraPanorama;
    public Transform pointCameraCabin;
    public Transform pointCameraArrow;
    public Transform pointLookCameraArrow;
    public Ex_Controller mScript;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    void LateUpdate()
    {
        if (_cameraNext == 1)
        {
                h += Input.GetAxis("Mouse X") * speed;
                horizontal = Mathf.Lerp(horizontal, h, Time.deltaTime * speed / smooth);
                v -= Input.GetAxis("Mouse Y") * speed;
                vertical = Mathf.Lerp(vertical, v, Time.deltaTime * speed / smooth);
                vertical = Mathf.Clamp(vertical, yMinLi, yMaxLi);
                Quaternion rotation = Quaternion.Euler(vertical, horizontal, 0);
                Vector3 position = rotation * new Vector3(0f, 0f, -distance) + targetCam.position;
                transform.rotation = rotation;
                transform.position = position;
        }
        //       if (Input.GetKeyDown(menyHover))
        //       {
        //           Cursor.lockState = CursorLockMode.None;
        //           Cursor.visible = true;
        //           _speed = 0;
        //       }
        //       else if (Input.GetKeyUp(menyHover))
        //       {
        //           Cursor.lockState = CursorLockMode.Locked;
        //           Cursor.visible = false;
        //           _speed = speed;
        //        }
        CameraArrow();
        ToggleCamera();
        ZoomCamera();
        CameraCab();
    }
    public void ToggleCamera()
    {
        if (Input.GetKeyDown(_camera))
        {
            _cameraNext++;
            if (_cameraNext > 3)
            {
                _cameraNext = 1;
            }

            if (_cameraNext == 1)
            {
                targetCam = pointCameraPanorama;
                distance = 8;
            }
            if (_cameraNext == 2)
            {
                targetCam = pointCameraCabin;
                distance = 0;
            }
            if (_cameraNext == 3)
            {
                targetCam = pointCameraArrow;
                distance = 0;
            }
        }
    }
    public void CameraCab()
    {
        if (_cameraNext == 2)
        {
            transform.position = pointCameraCabin.position;
            Quaternion ar = Quaternion.LookRotation(pointLookCameraArrow.position - transform.position, pointLookCameraArrow.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, ar, Time.deltaTime * 3);
        }
    }
    public void CameraArrow()
    {
        if (_cameraNext == 3)
        {
            transform.position = pointCameraArrow.position;
            Quaternion ar = Quaternion.LookRotation(pointLookCameraArrow.position - transform.position, pointLookCameraArrow.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, ar, Time.deltaTime * 5);
        }
    }
    public void ZoomCamera()
    {
        if (Input.GetAxis("Mouse ScrollWheel") > 0 && _cameraNext == 1)
        {
            --distance;
        }
        else if (Input.GetAxis("Mouse ScrollWheel") < 0 && _cameraNext == 1)
        {
            ++distance;
        }
    }
}
