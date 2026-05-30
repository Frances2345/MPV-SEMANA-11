using UnityEngine;

public class Bomb : MonoBehaviour
{
    public float explosionForce = 500f;
    public float explosionRadius = 5f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.AddExplosionForce(explosionForce, transform.position, explosionRadius, 1f, ForceMode.Impulse);
                Debug.Log("Bomba explotó con " + explosionForce + " de fuerza");
            }
            Destroy(gameObject);
        }
    }
}
