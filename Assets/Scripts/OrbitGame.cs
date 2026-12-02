using TMPro;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class OrbitGame : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private GameObject enemy;
    [SerializeField] private Pickup[] pickups;
    [SerializeField] private TMP_Text pickupCount;
    [SerializeField] private Image[] pickupSegments;
    [SerializeField] private TMP_Text boostStatus;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text resultTitle;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private Color mint;
    [SerializeField] private Color amber;
    [SerializeField] private Color coral;

    private int collected;

    public bool IsFinished { get; private set; }

    private void Start()
    {
        UpdateScore();
    }

    private void Update()
    {
        bool restart = Keyboard.current?.rKey.wasPressedThisFrame == true
            || Gamepad.current?.startButton.wasPressedThisFrame == true;
        if (restart)
        {
            SceneManager.LoadScene(gameObject.scene.buildIndex);
            return;
        }

        if (IsFinished)
            return;

        if (player.BoostRemaining > 0f)
        {
            boostStatus.text = "AKTIF";
            boostStatus.color = mint;
        }
        else if (player.CooldownRemaining > 0f)
        {
            boostStatus.text = "ISI ULANG";
            boostStatus.color = amber;
        }
        else
        {
            boostStatus.text = "SIAP";
            boostStatus.color = mint;
        }
    }

    public void AddPickup()
    {
        if (IsFinished)
            return;

        collected++;
        UpdateScore();
        if (collected == pickups.Length)
        {
            Destroy(enemy);
            player.Park();
            Finish("Misi selesai", "Semua kristal berhasil dikumpulkan.", mint);
        }
    }

    public void Lose()
    {
        if (IsFinished)
            return;

        Destroy(player.gameObject);
        enemy.GetComponent<EnemyMovement>().enabled = false;
        var agent = enemy.GetComponent<NavMeshAgent>();
        if (agent.isOnNavMesh)
            agent.isStopped = true;
        Finish("Tertangkap", "Drone menyusul bola. Coba lagi.", coral);
    }

    private void UpdateScore()
    {
        pickupCount.text = $"{collected:00} / {pickups.Length:00}";
        for (int i = 0; i < collected; i++)
            pickupSegments[i].color = amber;
    }

    private void Finish(string title, string message, Color accent)
    {
        IsFinished = true;
        resultTitle.text = title;
        resultTitle.color = accent;
        resultText.text = message;
        resultPanel.SetActive(true);
    }
}
