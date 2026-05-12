using UnityEngine;

public class CarkDonme : MonoBehaviour
{
    
    public float donmeHizi = 50f;

    void Update()
    {
        // Nesneyi kendi ekseninde saniyede 'donmeHizi' kadar döndürür
        transform.Rotate(0, 0, donmeHizi * Time.deltaTime);
    }
}