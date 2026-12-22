using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Ex_BlockArrowDisplay : MonoBehaviour
{
  //  [HideInInspector]
    public bool blockDisplayArrow = true;
 
    private void OnTriggerEnter2D(Collider2D collision)
    {
        blockDisplayArrow = false;
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        blockDisplayArrow = true;
    }
}
