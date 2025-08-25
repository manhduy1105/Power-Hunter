using UnityEngine;
using UnityEngine.InputSystem;

public class Moving : MonoBehaviour
{
    
    public float speed = 5f;
    public bool isGround = true;
    public float JumpForce = 10f;
    
    void Start()
    {
        
    }

    
    void Update()
    {
        // di chuyển ngang
        var x = Input.GetAxis("Horizontal");
        if( x != 0 )
        {
            transform.Translate(new Vector2  (x* speed *  Time.deltaTime,0));
        }
        if (x != 0 && Input.GetKey(KeyCode.LeftShift) )
        {
            speed = 10f;
            transform.Translate(new Vector2(x * speed * Time.deltaTime, 0));
        }
        
        // xoay người theo hướng di chuyển
        Vector3 currentLocalScale = transform.localScale;
        if (x > 0)
        {
            transform.localScale = new Vector3(Mathf.Abs(currentLocalScale.x),currentLocalScale.y,currentLocalScale.z);
            
        }
        else if (x < 0)
        {

            transform.localScale = new Vector3(-Mathf.Abs(currentLocalScale.x), currentLocalScale.y, currentLocalScale.z);
        }

        // nhảy
        if (Input.GetKeyDown(KeyCode.Space) && isGround == true)
        {
            isGround = false;
            GetComponent<Rigidbody2D>().AddForce (new Vector2(0,JumpForce),ForceMode2D.Impulse);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if( collision.gameObject.CompareTag("Ground"))
        {
            isGround = true;
        }
    }
}
