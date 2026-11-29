using UnityEngine;
using TMPro; 

public class DeliveryCounter : MonoBehaviour
{
    public TextMeshProUGUI counterText; 
    private static int totalDeliveryCount = 0;

    [SerializeField] private AudioClip deliverSound;
    [Range(0f, 1f)][SerializeField] private float deliverVolume = 1.0f;


    private void Start()
    {
        UpdateTextUI(); 
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            totalDeliveryCount++;
            AudioSource.PlayClipAtPoint(deliverSound, transform.position, deliverVolume);
            UpdateTextUI(); 
        }
    }

    private void UpdateTextUI()
    {
        if (counterText != null)
        {
            counterText.text = "Deliveries: " + totalDeliveryCount;
        }
    }
}