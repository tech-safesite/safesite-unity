using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex_CargoPiles : MonoBehaviour
{
    [HideInInspector]
    public Ex_Piles mScriptP;
    public float massPiles = 0;
    [HideInInspector]
    public bool destorConstanceForce = true;
    [HideInInspector]
    public float timeDestroyComponent = 0;
   

    void Start()
    {
        if (gameObject.GetComponent<Rigidbody>() != null)
        {
            gameObject.GetComponent<Rigidbody>().mass = massPiles;
        }
    }
     void Update()
    {
        if(destorConstanceForce == false)
        {
            timeDestroyComponent -= Time.deltaTime;
            if (timeDestroyComponent < 0)
            {
                DestroyImmediate(gameObject.GetComponent<ConstantForce>());
                destorConstanceForce = true;
            }
        }

    }
    public void AddConfigurableJoint()
    {
        if(gameObject.GetComponent<Rigidbody>() == null)
        {
            gameObject.AddComponent<Rigidbody>();
        }
        gameObject.GetComponent<Rigidbody>().mass = massPiles;
        gameObject.GetComponent<Rigidbody>().linearDamping = 1.1f;
        ConfigurableJoint jointPiles = gameObject.AddComponent<ConfigurableJoint>();
        jointPiles.xMotion = ConfigurableJointMotion.Locked;
        jointPiles.yMotion = ConfigurableJointMotion.Limited;
        jointPiles.zMotion = ConfigurableJointMotion.Locked;
        jointPiles.angularYMotion = ConfigurableJointMotion.Locked;
        jointPiles.connectedBody = mScriptP.pilesDetaliMolot_A.GetComponent<Rigidbody>();
        jointPiles.autoConfigureConnectedAnchor = false;
        jointPiles.connectedAnchor = new Vector3(mScriptP.anchorHook.localPosition.x, -1.6f, mScriptP.anchorHook.localPosition.z);
    }
}
