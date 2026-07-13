using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [Tooltip("El punto donde reaparecerá el jugador")]
    public Transform checkpointPlatform;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // OPCIÓN A: Si tu jugador usa un CharacterController
            CharacterController cc = other.GetComponent<CharacterController>();
            if (cc != null)
            {
                cc.enabled = false;
                other.transform.position = checkpointPlatform.position;
                cc.enabled = true;
                return;
            }

            
            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                other.transform.position = checkpointPlatform.position;
            }
        }
    }
}