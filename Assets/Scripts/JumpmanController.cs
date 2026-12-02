using System;
using UnityEngine;

public class JumpmanController : MonoBehaviour
{
    [SerializeField] private float _speed = 5f;
    [SerializeField] private float  _jumpForce = 5f;
    
    private bool isGrounded;
    
    private Animator _animator;
    private Rigidbody2D _rb;
    
   
    private void Start() {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
    }

    private void Update() {
        
        float h  = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        
        _rb.linearVelocity = new Vector2(h * _speed, _rb.linearVelocityY);
        if (_rb.linearVelocityX > 0.1f)
        {
            _animator.SetBool("isWalking", true);
        }
        else
        {
            _animator.SetBool("isWalking", false);
        }
        
        
        Jump();
       
    }

    private void Jump() {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            _rb.AddForce(Vector2.up * _jumpForce);
            
        }
    }
    
   
}
