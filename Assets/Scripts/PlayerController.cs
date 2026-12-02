using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float _speed;

    private Rigidbody _rb;
    
    void Start()
    {
        _rb = GetComponent<Rigidbody>();
    }

    void Update() {
        
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");
        Vector3 movement = new Vector3(h, 0f, v).normalized;
        
        _rb.linearVelocity = movement * _speed;
    }
    private void OnTriggerStay(Collider collision) {
        if (collision.gameObject.CompareTag("Arcade") && Input.GetKey(KeyCode.E) )
        {
                SceneManager.LoadScene("Game");
        }
    }
}
