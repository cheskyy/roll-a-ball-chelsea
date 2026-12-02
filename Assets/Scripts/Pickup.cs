using UnityEngine;

public sealed class Pickup : MonoBehaviour
{
    [SerializeField] private Transform crystal;
    [SerializeField] private GameObject marker;

    private void Update()
    {
        crystal.Rotate(0f, 77f * Time.deltaTime, 0f, Space.World);
    }

    public bool TryCollect()
    {
        if (!isActiveAndEnabled)
            return false;

        marker.SetActive(false);
        gameObject.SetActive(false);
        return true;
    }
}
