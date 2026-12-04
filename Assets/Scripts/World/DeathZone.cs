using UnityEngine;

public class DeathZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Rigidbody rb = other.GetComponent<Rigidbody>();

            // Reset velocity so player doesn't keep falling
            if (rb != null)
                rb.linearVelocity = Vector3.zero;

            PlayerController player = other.GetComponent<PlayerController>();

            if (player != null)
            {
                player.Die();
                return;
            }
        }

        if (other.CompareTag("Wild") || other.CompareTag("Tamed"))
        {
            Runic runic = other.GetComponent<Runic>();

            Debug.Log(runic.gameObject + " has fallen out of the world.");

            runic.Die();
        }
    }
}