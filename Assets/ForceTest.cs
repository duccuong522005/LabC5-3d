using UnityEngine;

public class ForceTest : MonoBehaviour
{
    public float jumpForce = 5f;  
    public float pushForce = 5f;    
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

            Debug.Log(gameObject.name + " đã nhảy!");
        }

        if (Input.GetKeyDown(KeyCode.F))
        {
            rb.AddForce(transform.forward * pushForce, ForceMode.Impulse);
            Debug.Log(gameObject.name + " đã lướt tới!");
        }
    }
}