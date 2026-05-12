using UnityEngine;

public class CikisKontrol : MonoBehaviour
{
    void Start()
    {
        // Fare imlecini görünür yapar
        Cursor.visible = true;

        // Fare kilidini kaldırır
        Cursor.lockState = CursorLockMode.None;
    }

    public void OyunuKapat()
    {
        Application.Quit();
        Debug.Log("Oyun kapatıldı, masaüstüne dönülüyor.");
    }
}