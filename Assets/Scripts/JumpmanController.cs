using System;
using UnityEngine;

public class JumpmanController : MonoBehaviour
{
    [SerializeField] private float _speed = 5f;
    [SerializeField] private float  _jumpForce = 5f;
    private bool isGrounded;
    private Rigidbody2D _rb;

    private void Start() {
        _rb = GetComponent<Rigidbody2D>();
    }

    private void Update() {
        
        float h  = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        _rb.linearVelocity = new Vector2(h * _speed, _rb.linearVelocityY);

        _rb.linearVelocity = new Vector2(v * _jumpForce , _rb.linearVelocityY);
    }
    
   
}
