using UnityEngine;

public class SubSafe : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        Safe.Instance.OnCollisionEnter(collision);
    }
    void OnTriggerEnter(Collider other)
    {
        Safe.Instance.OnTriggerEnter(other);
    }
}
