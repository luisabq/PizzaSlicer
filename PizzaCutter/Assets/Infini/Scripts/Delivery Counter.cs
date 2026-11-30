using UnityEngine;
using TMPro;

public class DeliveryCounter : MonoBehaviour
{
    public TextMeshProUGUI counterText;
    public static int totalDeliveryCount = 0;

    private static DeliveryCounter instance;

    [SerializeField] private AudioClip deliverSound;
    [Range(0f, 1f)][SerializeField] private float deliverVolume = 1.0f;

    private void Awake()
    {
        instance = this;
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