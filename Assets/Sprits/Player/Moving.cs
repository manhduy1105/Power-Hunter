using UnityEngine;
using UnityEngine.InputSystem;

public class Moving : MonoBehaviour
{
    
    public float speed = 5f;
    public bool isGround = true;
    public float JumpForce = 10f;


    private float timeDash;
    private bool isDAshing;
    private float lasttimeShift;
    private float timeDoubleShiift = 1f;
    public float SpeedDash = 100f;
    public float DashTimeDefault = 0.3f;
    private int DashDirection = 1;
    void Start()
    {
        
    }

    
    void Update()
    {
        var x = Input.GetAxis("Horizontal");
        // lướt sẽ không thể di chuyển
        if (isDAshing == true)
        {
            GetComponent<Rigidbody2D>().linearVelocity = new Vector2(DashDirection * SpeedDash * Time.deltaTime, 0);
            timeDash -= Time.deltaTime;
            if(timeDash <= 0 )
            {
                isDAshing = false;
                //GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
            }
            return; 

        }
        // di chuyển ngang
        
        if( x != 0 )
        {
            speed = 5f;
            transform.Translate(new Vector2 (x * speed * Time.deltaTime, 0));
        }
        if (x != 0 && Input.GetKey(KeyCode.LeftShift) )
        {
            speed = 7f;
            transform.Translate(new Vector2(x * speed * Time.deltaTime, 0));
        }
        
        // xoay người theo hướng di chuyển
        Vector3 currentLocalScale = transform.localScale;
        if (x > 0)
        {
            transform.localScale = new Vector3(Mathf.Abs(currentLocalScale.x),currentLocalScale.y,currentLocalScale.z);
            DashDirection = 1;
        }
        else if (x < 0)
        {

            transform.localScale = new Vector3(-Mathf.Abs(currentLocalScale.x), currentLocalScale.y, currentLocalScale.z);
            DashDirection = -1;
        }

        // nhảy
        if (Input.GetKeyDown(KeyCode.Space) && isGround == true)
        {
            isGround = false;
            GetComponent<Rigidbody2D>().AddForce (new Vector2(0,JumpForce),ForceMode2D.Impulse);
        }
        //luot bang an them 1 lan shidt
        if(Input.GetKeyDown(KeyCode.C)) 
            {
                if(Time.time - lasttimeShift < timeDoubleShiift)
                {
                

                isDAshing = true;
                timeDash = DashTimeDefault;
                

            }
                lasttimeShift = Time.time;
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
