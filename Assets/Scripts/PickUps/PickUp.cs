using UnityEngine;

public class PickUp : MonoBehaviour
{
    Collider _collider;

    private void OnEnable()
    {
        if (_collider == null)
            _collider = GetComponent<BoxCollider>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<PlaneInput>())
        {
            //trigger error event
            EventManager.Broadcast(Events.ErrorWindowEvent);

            Destroy(gameObject);
        }
    }
}
