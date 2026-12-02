using System;
using UnityEngine;
using UnityEngine.InputSystem.XInput;

public class JumpManController : MonoBehaviour
{
    [SerializeField] private float _speed = 5f;
    [SerializeField] private float  _jumpForce = 5f;
   
    
    public float _health = 1f;
    
    private bool _isGrounded;
    private bool _isClimbing;
    private bool _facingRight = true;
    private float _gravity;
    
    private Animator _animator;
    private Rigidbody2D _rb;
    private EnnemiesController _ennemies;
   
    

    private Vector2 _movement;
    
   
    private void Start() {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _ennemies = GetComponent<EnnemiesController>();
        _isGrounded = false;
    }

    private void Update() {
        _movement.y = Input.GetAxisRaw("Vertical");
        _movement.x = Input.GetAxisRaw("Horizontal");
        if (_movement.x < 0 && _facingRight)
        {
            Flip();
        }
        else if (_movement.x > 0 && !_facingRight)
        {
            Flip();
        }
       
        
        float h  = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        
        _rb.linearVelocity = new Vector2(h * _speed, _rb.linearVelocityY);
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
        }
        else
        {
            _animator.SetBool("isJumping", false);
        }
        
        if(_health <= 0f)
        {
            Death();
        }
        
        if (_isClimbing)
        {
            _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, _movement.y * _speed);
        }
        _rb.gravityScale = _isClimbing ? 0f : _gravity;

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
    /*private void CheckCollision()
    {
        _isGrounded = false;
        _isClimbing = false;

        float skinWidth = 0.1f;

        Vector2 size = boxCollider.bounds.size;
        size.y += skinWidth;
        size.x /= 2f;

        int amount = Physics2D.OverlapBoxNonAlloc(transform.position, size, 0f, overlaps);

        for (int i = 0; i < amount; i++)
        {
            if (overlaps[i] == boxCollider) continue;

            GameObject hit = overlaps[i].gameObject;

            if (hit.layer == LayerMask.NameToLayer("Ground"))
            {
                bool isBelow = overlaps[i].bounds.max.y <= boxCollider.bounds.min.y + skinWidth;

                if (isBelow) _isGrounded = true;

                Physics2D.IgnoreCollision(overlaps[i], boxCollider, !isBelow);
            }
            else if (hit.layer == LayerMask.NameToLayer("Ladder"))
            {
                _isClimbing = true;
            }
        }
    }*/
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
