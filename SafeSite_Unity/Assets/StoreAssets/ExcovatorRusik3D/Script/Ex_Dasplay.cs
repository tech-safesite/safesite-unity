using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Ex_Dasplay : MonoBehaviour
{
    public Canvas ex_Canves;
    private Ex_Controller mScriptControllir;
    private Ex_CarController mScriptCar;
    private Ex_BlockArrowDisplay mScriptBlock;
    public Image exArrow1;
    public Image exArrow2;
    private float motionSmoothing_Arrow1 = 0;
    private float motionSmoothing_Arrow2 = 0;
    private float blockArrowOff = 0;
    public Image pointer;
    public Text distanceText;
    public Image arrowDisplay_1;
    public Image arrowDisplay_2;
    [Header("Turns off icons at startup")]
    public Image [] panelIcon;
    public Image panelDisplay;
    public Image turnSignalLeft;
    public Image turnSignalRight;
    public Image light;
    public Image lightCabin;
    public Image displayTop_winA;
    public Image displayTop_winB;
    public Image displayDown_winA;
    public Image connectionTrailer_A;
    public Image connectionTrailer_B;
    public Image connectionTrailer_C;
    private bool turnSignal_Bool = true;
    public Text textArrow1;
    public Text textArrow2;
    public Text textArrowLadle;
    public Text textBody;
    public Image displayArrowLeft;
    public Image displayArrowRight;
    public Transform pontPointer;
    [HideInInspector]
    public float floatExArrow1 = 0;
    [HideInInspector]
    public float floatExArrow2 = 0;
    private float pointer_Yposition;
    [HideInInspector]
    public float floatArrowDisplay_1 = 0;
    public float speedArrowDisplay = 0.2f;
    [HideInInspector]
    public float _speedArrowDisplay = 0;
    public float _smoothArrowDisplay = 2.3f;
    //Fuel gauge, if the checkbox is checked, the excavator will stop when the fuel runs out
    [Header("Fuel gauge")]
    public bool fuelGauge = true;
    [HideInInspector]
    public float _flue = 0f;
    public float speedTimeFlue = 0;

    void Start()
    {
        mScriptControllir = gameObject.GetComponent<Ex_Controller>();
        mScriptCar = gameObject.GetComponent<Ex_CarController>();
        pointer_Yposition = pointer.rectTransform.position.y;
        mScriptBlock = exArrow2.GetComponent<Ex_BlockArrowDisplay>();

    }


    void Update()
    {
        if (mScriptCar.pover_Bool == false)
        {
            if (mScriptControllir.excavatorOn_Bool == true)
            {
                if (mScriptCar._speed == mScriptCar.maxAfterburner && mScriptCar.m_Vertical > 0 || mScriptCar.m_Vertical < 0)
                {
                    floatArrowDisplay_1 = 66.5f;
                }
                else
                {
                    floatArrowDisplay_1 = 29.1f;
                }
            }
            else if (mScriptControllir.excavatorOn_Bool == false)
            {
                AnimationDisplay();
                distanceText.text = mScriptControllir.checkDistance.ToString("0.0"+"m");
                if (mScriptControllir._pitchEx_Bool == false && mScriptControllir.checkDownKey_A == 1 || mScriptControllir.checkDownKey_B == 1)
                {
                    floatArrowDisplay_1 = 78.3f;
                }
                else floatArrowDisplay_1 = 29.1f;
            }
            //Fuel gauge
            if (fuelGauge == true)
            {
                if (mScriptCar.pover_Bool == false)
                {
                    _flue -= speedTimeFlue * Time.deltaTime;
                    if (_flue < -4)
                    {
                        floatArrowDisplay_1 = -4;
                        mScriptCar.engineSound.Stop();
                        if (!mScriptCar.engineSound.isPlaying)
                        {
                            mScriptCar.startStopEngine.PlayOneShot(mScriptCar.stopEngine);
                        }
                        mScriptCar.pover_Bool = true;
                    }
                }
            }
        }else if(mScriptCar.pover_Bool == true)
        {
            floatArrowDisplay_1 = -4;
        }
        Dashboard();
    }
    public void AnimationDisplay()
    {
            motionSmoothing_Arrow2 = Mathf.Lerp(motionSmoothing_Arrow2, floatExArrow2, 0.02f);
            motionSmoothing_Arrow1 = Mathf.Lerp(motionSmoothing_Arrow1, floatExArrow1, 0.02f);
        if (mScriptBlock.blockDisplayArrow == true)
        {
            //Arrow 1
            floatExArrow1 = Mathf.Clamp(floatExArrow1, mScriptControllir.minArrow0, mScriptControllir.maxArrow0);
            exArrow1.rectTransform.rotation = Quaternion.Euler(0, 0, motionSmoothing_Arrow1);
            blockArrowOff = motionSmoothing_Arrow1;
        }
            //Arrow 2
            floatExArrow2 = Mathf.Clamp(floatExArrow2, mScriptControllir.minArrow1, mScriptControllir.maxArrow1);
            exArrow2.transform.localRotation = Quaternion.Euler(0, 0, motionSmoothing_Arrow2);
            //Pointer
            Vector3 pos = new Vector3(pontPointer.position.x + 10, pointer_Yposition, 0);
            pointer.rectTransform.position = Vector3.MoveTowards(pointer.rectTransform.position, pos, mScriptControllir._speed * 4 * Time.deltaTime);
            //Text Distance
            Vector3 posText = new Vector3(pontPointer.position.x + 100f, pontPointer.position.y, 0);
            distanceText.rectTransform.position = Vector3.MoveTowards(distanceText.rectTransform.position, posText, mScriptControllir._speed * 4 * Time.deltaTime);
            //Pointer Scale
            pointer.rectTransform.sizeDelta = new Vector2(1.1f, distanceText.rectTransform.localPosition.y);
       if(floatExArrow1 > blockArrowOff)
        {
            mScriptBlock.blockDisplayArrow = true;
        }
    }
    public void Dashboard()
    {
        //Arrow Display 1
        floatArrowDisplay_1 = Mathf.Clamp(floatArrowDisplay_1, -4f, 80);
        var rotArrow1 = Quaternion.AngleAxis(floatArrowDisplay_1, -Vector3.forward);
        arrowDisplay_1.rectTransform.localRotation = Quaternion.Lerp(arrowDisplay_1.rectTransform.localRotation, rotArrow1, Time.deltaTime * _speedArrowDisplay / 0.5f);
        //Arrow Display 2
        _flue = Mathf.Clamp(_flue, -4, 98.34f);
        var rotArrow2 = Quaternion.AngleAxis(_flue, -Vector3.forward);
        arrowDisplay_2.rectTransform.localRotation = Quaternion.Lerp(arrowDisplay_2.rectTransform.localRotation, rotArrow2, Time.deltaTime * _speedArrowDisplay / 0.01f);
    }
}
