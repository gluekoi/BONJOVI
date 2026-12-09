using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class TENUmberButton : MonoBehaviour

{
    public TMP_InputField CharHolder;
    public GameObject button1;
    public GameObject button2;
    public GameObject button3;
    public GameObject button4;
    public GameObject button5;
    public GameObject button6;
    public GameObject button7;
    public GameObject button8;
    public GameObject button9;
    public GameObject button0;
    public GameObject Clearbutton;
    public GameObject Enterbutton;

    public GameObject keypadPannel;
    
    public Animator WhenDoorAnim; 

    public GameObject RigorMortis;
    public GameObject LivorMortis;
    


    public void bt1()
    {
        CharHolder.text = CharHolder.text + "1";
    }
    public void bt2()
    {
        CharHolder.text = CharHolder.text + "2";
    }
    public void bt3()
    {
        CharHolder.text = CharHolder.text + "3";
    }
    public void bt4()
    {
        CharHolder.text = CharHolder.text + "4";
    }
     public void bt5()
    {
        CharHolder.text = CharHolder.text + "5";
    }
    public void bt6()
    {
        CharHolder.text = CharHolder.text + "6";
    }
    public void bt7()
    {
        CharHolder.text = CharHolder.text + "7";
    }
    public void bt8()
    {
        CharHolder.text = CharHolder.text + "8";
    }
     public void bt9()
    {
        CharHolder.text = CharHolder.text + "9";
    }
    public void bt0()
    {
        CharHolder.text = CharHolder.text + "0";
    }
    public void clearEvent()
    {
        CharHolder.text = null;
    }
    public void enterEvent()
    {
        if (CharHolder.text =="0230")
        {
            Debug.Log("Success");
            WhenDoorAnim.Play("WhenDoorAnim");
            keypadPannel.SetActive(false);
          
        }

        else 
        {
            Debug.Log("Failed");
        }
    }
}