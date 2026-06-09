using UnityEngine;
using UnityEngine.UI; // Diperlukan untuk UI Image (Health Bar)
using TMPro; // Diperlukan untuk UI TextMeshPro (Score)

public class PlayerManager : MonoBehaviour
{
    [Header("UI Score Settings")]
    public TextMeshProUGUI scoreText; 
    private int score = 0;

    [Header("UI Health Settings")]
    public float maxHealth = 100f;
    private float currentHealth;
    public Image healthBarFill; 

    void Start()
    {
        currentHealth = maxHealth;
        UpdateScoreUI();
        UpdateHealthUI();
    }

    private void OnTriggerEnter(Collider other)
    {
        bool scoreChanged = false;

        if (other.gameObject.CompareTag("Merah"))
        {
            score += 30;
            Destroy(other.gameObject);
            scoreChanged = true;
        }
        else if (other.gameObject.CompareTag("Kuning"))
        {
            score += 20;
            Destroy(other.gameObject);
            scoreChanged = true;
        }
        else if (other.gameObject.CompareTag("Hijau"))
        {
            score += 10;
            Destroy(other.gameObject);
            scoreChanged = true;
        }
        else if (other.gameObject.CompareTag("Biru"))
        {
            Destroy(other.gameObject);
        }
        else if (other.gameObject.CompareTag("Hitam"))
        {
            Destroy(other.gameObject);
        }

        if (scoreChanged)
        {
            UpdateScoreUI();
            Debug.Log("Score Bertambah! Skor Sekarang: " + score);
        }
    }

    public void TakeDamage(float damageAmount)
    {
        currentHealth -= damageAmount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth); 
        
        UpdateHealthUI();
        Debug.Log("Player Kena Damage! Sisa Darah: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }

    void UpdateHealthUI()
    {
        if (healthBarFill != null)
            healthBarFill.fillAmount = currentHealth / maxHealth;
    }

    void Die()
    {
        Debug.Log("Player telah mati!");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            TakeDamage(10f);
        }
    }
}