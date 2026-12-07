using UnityEngine;
using TMPro;

public class ActivateAnimation : MonoBehaviour
{

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private bool isPlaying = false;

    public void OnClickPlayPauseBt(GameObject obj)
    {
        isPlaying = !isPlaying;

        Animator animator = obj.GetComponent<Animator>();
        animator.SetBool("ActivateAnim", true);

        if (isPlaying)
        {
            transform.GetChild(0).GetComponent<TMP_Text>().text = "Pause";
            animator.speed = 1.0f;
        }
        else
        {
            transform.GetChild(0).GetComponent<TMP_Text>().text = "Move Arm";
            animator.speed = 0.0f;
        }
    }

    public void OnClickResetBt(GameObject obj)
    {
        Animator animator = obj.GetComponent<Animator>();
        animator.ResetControllerState();
        transform.GetChild(0).GetComponent<TMP_Text>().text = "Move Arm";
        isPlaying = false;
    }
}
