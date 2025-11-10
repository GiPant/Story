using UnityEngine;

public class PlayAnimation : MonoBehaviour
{
    public AnimationClip animationClip; // Assign the animation clip in the Unity Editor

    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
        if (animator == null)
        {
            Debug.LogError("Animator component not found on the object!");
        }
    }

    void Update()
    {

    }
}
