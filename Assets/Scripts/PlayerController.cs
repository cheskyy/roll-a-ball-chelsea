using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(PlayerInput))]
public sealed class PlayerController : MonoBehaviour
{
    [SerializeField] private OrbitGame game;
    [SerializeField] private float acceleration = 24f;
    [SerializeField] private float normalSpeed = 7.5f;

    private Rigidbody body;
    private Vector2 movement;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
    }

    private void OnMove(InputValue input)
    {
        movement = Vector2.ClampMagnitude(input.Get<Vector2>(), 1f);
    }

    private void FixedUpdate()
    {
        if (game.IsFinished)
            return;

        body.AddForce(new Vector3(movement.x, 0f, movement.y) * acceleration, ForceMode.Acceleration);

        Vector3 velocity = body.linearVelocity;
        Vector3 planar = new Vector3(velocity.x, 0f, velocity.z);
        if (planar.sqrMagnitude > normalSpeed * normalSpeed)
        {
            planar = planar.normalized * normalSpeed;
            body.linearVelocity = new Vector3(planar.x, velocity.y, planar.z);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (game.IsFinished)
            return;

        if (other.TryGetComponent(out Pickup pickup) && pickup.TryCollect())
            game.AddPickup();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Enemy"))
            game.Lose();
    }

    public void Park()
    {
        body.isKinematic = true;
    }
}
