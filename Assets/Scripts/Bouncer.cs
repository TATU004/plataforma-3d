using UnityEngine;

public class Bouncer : MonoBehaviour
{
    [SerializeField] private float fuerzaImpulso = 15f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Impulsar(collision.gameObject);
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        Impulsar(collision.gameObject);
    }

    private void Impulsar(GameObject objeto)
    {
        Rigidbody2D rb = objeto.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);

            rb.AddForce(Vector2.up * fuerzaImpulso, ForceMode2D.Impulse);
        }
    }
}