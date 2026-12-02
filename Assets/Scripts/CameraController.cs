using UnityEngine;

public sealed class CameraController : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField, Range(0f, 1f)] private float followAmount = 0.17f;

    private Vector3 home;

    private void Awake()
    {
        home = transform.position;
    }

    private void LateUpdate()
    {
        if (player == null)
            return;

        Vector3 follow = new Vector3(player.position.x, 0f, player.position.z);
        Vector3 destination = home + follow * followAmount;
        transform.position = Vector3.Lerp(transform.position, destination, 1f - Mathf.Exp(-5f * Time.deltaTime));
    }
}
