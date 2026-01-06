using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    private Animator anim;
    private PlayerMovement movement;

    void Start()
    {
        anim = GetComponent<Animator>();
        movement = GetComponentInParent<PlayerMovement>();
    }

    void Update()
    {
        bool moving = movement.isMoving;

        anim.SetBool("Run", moving);
        anim.SetBool("Idle", !moving);
    }
}
