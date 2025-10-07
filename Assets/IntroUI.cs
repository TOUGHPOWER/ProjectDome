using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class IntroUI : MonoBehaviour
{
    private Animator animator;

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        ShowIntro();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonUp("Fire1") && animator.GetBool("ShowIntro"))
        {
            DisableIntro();
        }
    }

    public void ShowIntro()
    {
        animator.SetBool("ShowIntro", true);
        Time.timeScale = 0f;
    }

    public void DisableIntro()
    {
        animator.SetBool("ShowIntro", false);
        Time.timeScale = 1f;
    }


}
