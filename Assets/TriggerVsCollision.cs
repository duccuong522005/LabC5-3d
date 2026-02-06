using UnityEngine;

public class TriggerVsCollision : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("<color=red>Va chạm CỨNG với:</color> " + collision.gameObject.name);

        GetComponent<Renderer>().material.color = Color.red;
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("<color=green>Đi xuyên qua TRIGGER:</color> " + other.gameObject.name);

        GetComponent<Renderer>().material.color = Color.green;
    }
}