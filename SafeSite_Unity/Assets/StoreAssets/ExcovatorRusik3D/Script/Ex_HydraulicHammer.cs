using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ex_HydraulicHammer : MonoBehaviour
{
    public Transform pica;
    public float speed = 0.085f;
    public float contactDistance = 0;
    public AudioSource _sound;
    private bool _block = true;
    private Ex_Connections mScript;

     void Start()
    {
        if (gameObject.GetComponent<Ex_Connections>() != null)
        {
            mScript = gameObject.GetComponent<Ex_Connections>();
        }
    }
    IEnumerator Pica()
    {
        while (true)
        {
            yield return new WaitForSeconds(speed);
            pica.localPosition = new Vector3(-0.0008421676f, -1.434f, -0.12f);
            yield return new WaitForSeconds(speed);
            pica.localPosition = new Vector3(-0.0008421676f, -1.318f, -0.12f);
        }
    }
    void Update()
    {
        Debug.DrawRay(pica.position, transform.TransformDirection(-Vector3.up) * contactDistance, Color.red);
        Ray ray = new Ray(pica.position, transform.TransformDirection(-Vector3.up));
        RaycastHit hit;
        if(mScript.connect_Bool == false && Physics.Raycast(ray,out hit ,contactDistance))
        {
            StartCoroutine("Pica");
            if (_block == true)
            {
                _sound.Play();
                _block = false;
            }
        }
        else
        {
            StopCoroutine("Pica");
            _block = true;
            _sound.Stop();
        }
    }
}
