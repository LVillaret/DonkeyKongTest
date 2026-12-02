using System;
using UnityEngine;

public class EnnemiesController : MonoBehaviour
{
    public float _damage = 1;
    
    private Rigidbody2D _rb;

    private JumpManController _jumpMan;

    private void Start() {
        _rb = GetComponent<Rigidbody2D>();
        _jumpMan = GetComponent<JumpManController>();
    }
   
}
