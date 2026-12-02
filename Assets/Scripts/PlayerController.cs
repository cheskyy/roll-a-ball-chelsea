using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody), typeof(PlayerInput))]
public sealed class PlayerController : MonoBehaviour
{
    [SerializeField] private OrbitGame game;
    [SerializeField] private float acceleration = 24f;
    [SerializeField] private float normalSpeed = 7.5f;
    [SerializeField] private float boostedSpeed = 13f;
    [SerializeField] private float boostDuration = 1.25f;
    [SerializeField] private float boostCooldown = 2f;

    private Rigidbody body;
    private Vector2 movement;
    private float boostEnd;
    private float nextBoost;

    public float BoostRemaining => Mathf.Max(0f, boostEnd - Time.time);
    public float CooldownRemaining => Mathf.Max(0f, nextBoost - Time.time);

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
        float speedLimit = BoostRemaining > 0f ? boostedSpeed : normalSpeed;
        if (planar.sqrMagnitude > speedLimit * speedLimit)
        {
            planar = planar.normalized * speedLimit;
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

    public bool TryBoost(Vector3 direction)
    {
        if (game.IsFinished || Time.time < nextBoost)
            return false;

        boostEnd = Time.time + boostDuration;
        nextBoost = Time.time + boostCooldown;
        body.linearVelocity = direction * boostedSpeed + Vector3.up * body.linearVelocity.y;
        return true;
    }

    public void Park()
    {
        body.isKinematic = true;
    }
}
