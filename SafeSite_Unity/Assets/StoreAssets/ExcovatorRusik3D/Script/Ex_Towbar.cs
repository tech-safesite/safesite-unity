using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex_Towbar : MonoBehaviour
{
    private Ex_CarController mScriptCar;
    private Ex_Controller mScriptController;
    private Ex_ConnectionBody mScriptCB;
    public KeyCode connectionTrailer = KeyCode.J;
    [HideInInspector]
    public bool connectionTrailerBool = true;
    public KeyCode upTowbarKey = KeyCode.Z;
    public KeyCode downTowbarKey = KeyCode.X;
    public Transform towbarA;
    public float moveUp = 0;
    public float moveDown = 0;
    public float speed = 0.2f;
    private Vector3 _movUp;
    private Vector3 _movDown;
    public Transform towbarB;
    [HideInInspector]
    public bool towbarB_Bool = true;
    public float distanceRayCast = 0.15f;
    private bool blockConnection = false;
    private GameObject _trailer;
    public GameObject _collider;
    private bool iSPlayingCoroutine = true;

     void Start()
    {
        mScriptCB = gameObject.GetComponentInParent<Ex_ConnectionBody>();
        mScriptCar = gameObject.GetComponentInParent<Ex_CarController>();
        mScriptController = gameObject.GetComponentInParent<Ex_Controller>();
        _movUp = new Vector3(towbarA.localPosition.x, moveUp, towbarA.localPosition.z);
        _movDown = new Vector3(towbarA.localPosition.x, moveDown, towbarA.localPosition.z);
    }
    void Update()
    {
        if (mScriptCar != null)
        {
            if (Input.GetKeyDown(connectionTrailer) && connectionTrailerBool == true && blockConnection == true)
            {
                _collider.SetActive(false);
                _trailer.GetComponent<Ex_Trailer>()._collider.SetActive(false);
                _trailer.GetComponent<Ex_Trailer>().supoort_Bool = false;
                towbarB.localPosition = new Vector3(towbarB.localPosition.x, -0.001f, towbarB.localPosition.z);
                _trailer.AddComponent<ConfigurableJoint>();
                _trailer.GetComponent<ConfigurableJoint>().xMotion = ConfigurableJointMotion.Locked;
                _trailer.GetComponent<ConfigurableJoint>().yMotion = ConfigurableJointMotion.Locked;
                _trailer.GetComponent<ConfigurableJoint>().zMotion = ConfigurableJointMotion.Locked;
                _trailer.GetComponent<ConfigurableJoint>().angularXMotion = ConfigurableJointMotion.Limited;
                _trailer.GetComponent<ConfigurableJoint>().angularYMotion = ConfigurableJointMotion.Limited;
                _trailer.GetComponent<ConfigurableJoint>().angularZMotion = ConfigurableJointMotion.Limited;
                _trailer.GetComponent<ConfigurableJoint>().anchor = new Vector3(0.005f, -0.15f, 3.53f);
                _trailer.GetComponent<ConfigurableJoint>().connectedBody = mScriptCar.GetComponent<Rigidbody>();
                SoftJointLimit sof_Y = new SoftJointLimit();
                sof_Y.limit = 80;
                _trailer.GetComponent<ConfigurableJoint>().angularYLimit = sof_Y;
                SoftJointLimitSpring sprin = new SoftJointLimitSpring();
                sprin.spring = 45;
                _trailer.GetComponent<ConfigurableJoint>().angularXLimitSpring = sprin;
                SoftJointLimit sof_X = new SoftJointLimit();
                sof_X.limit = -45;
                SoftJointLimit sof_Z = new SoftJointLimit();
                sof_Z.limit = 3;
                _trailer.GetComponent<ConfigurableJoint>().angularZLimit = sof_Z;
                _trailer.GetComponent<ConfigurableJoint>().lowAngularXLimit = sof_X;
                mScriptCar.mScriptDis.connectionTrailer_A.enabled = false;
                mScriptCar.mScriptDis.connectionTrailer_B.enabled = false;
                mScriptCar.mScriptDis.connectionTrailer_C.enabled = false;
                StopCoroutine("ConnectedTrailerOnIcon");
                _trailer.GetComponent<Ex_Trailer>().connected_Bool = true;
                _trailer.GetComponent<Ex_Trailer>().mScriptCar = mScriptCar;
                connectionTrailerBool = false;
            }
            else if (Input.GetKeyDown(connectionTrailer) && connectionTrailerBool == false)
            {
                towbarB.localPosition = new Vector3(towbarB.localPosition.x, 0.08171722f, towbarB.localPosition.z);
                DestroyImmediate(_trailer.GetComponent<ConfigurableJoint>());
                _trailer.GetComponent<Ex_Trailer>().connected_Bool = false;
                _trailer.GetComponent<Ex_Trailer>().mScriptCar = null;
                _trailer.GetComponent<Ex_Trailer>().supoort_Bool = true;
                _trailer.GetComponent<Ex_Trailer>().StartCoroutine("ActiveCollider");
                iSPlayingCoroutine = true;
                _trailer = null;
                StartCoroutine("ActiveCollider");
                connectionTrailerBool = true;
            }
            if (connectionTrailerBool == true)
            {
                MoveTowbar();
                Ray _ray = new Ray(towbarB.position, transform.TransformDirection(Vector3.down));
                RaycastHit _hit;
                int layerTrailer = (1 << 12);
                if (Physics.Raycast(_ray, out _hit, 0.11f, layerTrailer))
                {
                    mScriptCar.mScriptDis.connectionTrailer_A.enabled = true;
                    mScriptCar.mScriptDis.connectionTrailer_C.enabled = true;
                    if (iSPlayingCoroutine == true)
                    {
                        StartCoroutine("ConnectedTrailerOnIcon");
                    }
                    iSPlayingCoroutine = false;
                    _trailer = _hit.collider.GetComponentInParent<Ex_Trailer>().gameObject;
                    blockConnection = true;
                }
                else
                {
                    mScriptCar.mScriptDis.connectionTrailer_A.enabled = false;
                    mScriptCar.mScriptDis.connectionTrailer_B.enabled = false;
                    mScriptCar.mScriptDis.connectionTrailer_C.enabled = false;
                    StopCoroutine("ConnectedTrailerOnIcon");
                    iSPlayingCoroutine = true;
                    blockConnection = false;
                }
            }
        }
    }
    IEnumerator ActiveCollider()
    {
        yield return new WaitForSeconds(2);
        _collider.SetActive(false);
    }
    IEnumerator ConnectedTrailerOnIcon()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.3f);
            mScriptCar.mScriptDis.connectionTrailer_B.enabled = true;
            mScriptCar.mScriptDis.connectionTrailer_C.rectTransform.rotation = Quaternion.Euler(0, 0, -37.79f);
            yield return new WaitForSeconds(0.3f);
            mScriptCar.mScriptDis.connectionTrailer_B.enabled = false;
            mScriptCar.mScriptDis.connectionTrailer_C.rectTransform.rotation = Quaternion.Euler(0, 0, 0);
        }
    }
    // -37.79
    public void MoveTowbar()
    {
        if (mScriptCar.pover_Bool == false && mScriptController.excavatorOn_Bool == true)
        {
            if (Input.GetKey(upTowbarKey))
            {
                towbarA.transform.localPosition = Vector3.MoveTowards(towbarA.transform.localPosition, _movUp, speed * Time.deltaTime);
            }
            if (Input.GetKey(downTowbarKey))
            {
                towbarA.transform.localPosition = Vector3.MoveTowards(towbarA.transform.localPosition, _movDown, speed * Time.deltaTime);
            }
        }
    }
}
