using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TouchingDirections : MonoBehaviour
{
    public bool onWall = false;
    public float distanceToObstacle = 0.1f;

    private Vector2 castDirection;

    private RaycastHit2D[] hits = new RaycastHit2D[5];
    private Collider2D touchingCollider;
    public ContactFilter2D contactFilter;
    private Animator animator;

    [SerializeField]
    private bool _onGround;
    public bool OnGround
    {
        get { return _onGround; }
        set
        {
            _onGround = value;
            animator.SetBool(AnimationStrings.onGround, _onGround);
        }
    }

    private void Awake()
    {
        touchingCollider = GetComponent<Collider2D>();
        animator = GetComponent<Animator>();
    }

    private void FixedUpdate()
    {
        // Because the player rotates on the Y-axis, transform.right 
        // natively points in the exact direction the character faces.
        castDirection = transform.right;

        OnGround = touchingCollider.Cast(Vector2.down, contactFilter, hits, distanceToObstacle) > 0;
        onWall = touchingCollider.Cast(castDirection, contactFilter, hits, distanceToObstacle) > 0;

        
    }
}