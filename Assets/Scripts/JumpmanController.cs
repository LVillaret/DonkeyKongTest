using System;
using UnityEngine;
using UnityEngine.InputSystem.XInput;

public class JumpManController : MonoBehaviour
{
    [SerializeField] private float _speed = 5f;
    [SerializeField] private float  _jumpForce = 5f;
   
    private bool _isGrounded;
    private bool _facingRight = true;
    private Animator _animator;
    private Rigidbody2D _rb;
    private EnnemiesController _ennemies;
    private Vector2 _movement;
    
    public float _health = 1f;
    
    private void Start() {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _ennemies = GetComponent<EnnemiesController>();
        _isGrounded = false;
    }

    private void Update() {
        _movement.y = Input.GetAxisRaw("Vertical");
        
        if (_movement.x < 0 && _facingRight)
        {
            Flip();
        }
        else if (_movement.x > 0 && !_facingRight)
        {
            Flip();
        }
        
        _rb.linearVelocity = new Vector2(_movement.x * _speed, _rb.linearVelocityY);
        if (_rb.linearVelocityX > 0.1f && _isGrounded)
        {
            _animator.SetBool("isWalking", true);
        }
        else  if (_rb.linearVelocityX < -0.1f && _isGrounded)
        {
            _animator.SetBool("isWalking", true);
        }
        else
        {
            _animator.SetBool("isWalking", false);
        }
        
        if (_isGrounded)
        {
            Jump();
            _movement.x = Input.GetAxisRaw("Horizontal");
        }
        else
        {
            
            _animator.SetBool("isJumping", false);
        }
        
        if(_health <= 0f)
        {
            Death();
        }
        
    }

  
    private void Jump() {
        
            if (Input.GetKeyDown(KeyCode.Space))
            {
                _rb.AddForce(Vector2.up * _jumpForce);
                _animator.SetBool("isJumping", true);
                _animator.SetBool("isWalking", false);
                _isGrounded = false;
                
            }
            
            
    }
    private void OnCollisionEnter2D(Collision2D collision) {
        if (collision.gameObject.CompareTag("Ground"))
        {
            _isGrounded = true;
        }
        else
        {
            _isGrounded = false;
        }

        if (collision.gameObject.CompareTag("Obstacle"))
        {
            _health -= _ennemies._damage;
            
            if(_health <= 0f)
            {
                Death();
            }
        }
    }
    
    private void Death() {
        _animator.SetBool("isDead", true);
        Debug.Log("Dead");
    }

    private void Flip() {
        
        Vector2 _currentScale = gameObject.transform.localScale;
        _currentScale.x *= -1;
        gameObject.transform.localScale = _currentScale;
        
        _facingRight = !_facingRight;
    }
    
}
