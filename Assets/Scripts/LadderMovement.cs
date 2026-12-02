using System;
using UnityEngine;

public class LadderMovement : MonoBehaviour
{
    [SerializeField] private float _speed = 5f;

    private float vertical;
    private bool   _isLadder;
    private bool   _isClimbing;
    private Animator _animator;

    [SerializeField] private Rigidbody2D _rb;


    void Start() {
        _animator = GetComponent<Animator>();
    }
    private void Update() {

        vertical = Input.GetAxis("Vertical");
        if (_isLadder && Mathf.Abs(vertical) > 0f)
        {
            _isClimbing = true;
            _animator.SetBool("isClimbing", true);
            
        }
        else
        {
            _isClimbing = false;
            _animator.SetBool("isClimbing", false);
        }
        
    }

    private void FixedUpdate() {
        if (_isClimbing)
        {
            _rb.gravityScale = 0;
            _rb.linearVelocity = new Vector2(_rb.linearVelocityX, vertical* _speed);
        }
        else
        {
            _rb.gravityScale = 1;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision) {
        if (collision.CompareTag("Ladder"))
        {
            _isLadder = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision) {
        if (collision.CompareTag("Ladder"))
        {
            _isLadder = false;
            _isClimbing = false;
        }
    }
}
