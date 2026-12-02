using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class OrbitGame : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private Pickup[] pickups;
    [SerializeField] private TMP_Text pickupCount;
    [SerializeField] private Image[] pickupSegments;
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private TMP_Text resultTitle;
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private Color mint;
    [SerializeField] private Color amber;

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
            SceneManager.LoadScene(gameObject.scene.buildIndex);
    }

    public void AddPickup()
    {
        if (IsFinished)
            return;

        collected++;
        UpdateScore();
        if (collected == pickups.Length)
        {
            player.Park();
            Finish("Misi selesai", "Semua kristal berhasil dikumpulkan.", mint);
        }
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
