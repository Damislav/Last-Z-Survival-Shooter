using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    public static PlayerAnimationController Instance;
    public Animator animator;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            animator = GetComponent<Animator>();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        ResetAnimationBools();
    }

    public void ResetAnimationBools()
    {
        animator.SetBool("Pistol", false);
        animator.SetBool("Rifle", false);
        animator.SetBool("Shotgun", false);
    }



}