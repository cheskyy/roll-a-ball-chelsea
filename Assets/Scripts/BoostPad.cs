using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public sealed class BoostPad : MonoBehaviour
{
    [SerializeField] private ParticleSystem burst;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out PlayerController player) && player.TryBoost(transform.forward))
            burst.Play();
    }
}
