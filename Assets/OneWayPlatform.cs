using UnityEngine;

public class OneWayPlatform : MonoBehaviour
{
    private Collider platformCollider;
    private Collider playerCollider;

    void Start()
    {
        platformCollider = GetComponent<Collider>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerCollider = playerObj.GetComponent<Collider>();

            Physics.IgnoreCollision(platformCollider, playerCollider, true);
        }
    }

    void Update()
    {
        if (playerCollider == null) return;

        float gotChan = playerCollider.bounds.min.y;

        float matSan = platformCollider.bounds.max.y;

        bool daLeoLenTren = gotChan > (matSan - 0.05f);

        if (daLeoLenTren)
        {
            Physics.IgnoreCollision(platformCollider, playerCollider, false);
        }
        else
        {
            Physics.IgnoreCollision(platformCollider, playerCollider, true);
        }
    }
}