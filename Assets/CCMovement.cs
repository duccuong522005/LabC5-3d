using UnityEngine;

public class CCMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotateSpeed = 180f; 

    private CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal"); 
        float vertical = Input.GetAxis("Vertical");     

        transform.Rotate(0, horizontal * rotateSpeed * Time.deltaTime, 0);

        Vector3 forwardMove = transform.forward * vertical;

        controller.SimpleMove(forwardMove * moveSpeed);
    }
}