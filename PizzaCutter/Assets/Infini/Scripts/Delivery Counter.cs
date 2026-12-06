using UnityEngine;
using TMPro;

public class DeliveryCounter : MonoBehaviour
{
    private const string HighScoreKey = "DeliveryHighScore";

    public TextMeshProUGUI counterText;
    [SerializeField] private TextMeshProUGUI highScoreText;


    public static int totalDeliveryCount = 0;
    public static int highScoreCount = 0;

    private static DeliveryCounter instance;

    [SerializeField] private AudioClip deliverSound;
    [Range(0f, 1f)][SerializeField] private float deliverVolume = 1.0f;

    private void Awake()
    {
        instance = this;
        highScoreCount = PlayerPrefs.GetInt(HighScoreKey, 0);

        GameObject deliveryObject = GameObject.FindGameObjectWithTag("Delivery");

        if (deliveryObject != null)
        {
            counterText = deliveryObject.GetComponent<TextMeshProUGUI>();
        }
    }

    private void Start()
    {
        instance.UpdateTextUI();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            totalDeliveryCount++;

            if (totalDeliveryCount > highScoreCount)
            {
                highScoreCount = totalDeliveryCount;
                PlayerPrefs.SetInt(HighScoreKey, highScoreCount);
                PlayerPrefs.Save();
            }

            AudioSource.PlayClipAtPoint(deliverSound, transform.position, deliverVolume);
            instance.UpdateTextUI();
        }
    }

    private void UpdateTextUI()
    {
        if (counterText != null)
        {
            counterText.text = "Deliveries: " + totalDeliveryCount;
        }

        if (highScoreText != null)
        {
            highScoreText.text = "Best: " + highScoreCount;
        }

    }

    public static void ResetCount()
    {
        totalDeliveryCount = 0;

        if (instance != null)
        {
            instance.UpdateTextUI();
        }

        Debug.Log("Delivery count reset");
    }
}