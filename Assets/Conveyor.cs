using UnityEngine;

public class Conveyor : MonoBehaviour
{
    public float speed = 3.0f;
    public Vector3 direction = Vector3.forward;

    private void OnTriggerStay(Collider other)
    {
        Debug.Log("Đang chạm vào: " + other.name);

        var player = other.GetComponent<CharacterController>();
        if (player != null)
        {
            Debug.Log("Đã tìm thấy Player! Đang đẩy...");
            player.Move(direction * speed * Time.deltaTime);
        }
    }
}