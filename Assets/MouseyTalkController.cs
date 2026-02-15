using UnityEngine;

public class MouseyTalk : MonoBehaviour
{
    Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
        anim.SetBool("isTalking", true); // auto talk
    }
}
