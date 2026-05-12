using UnityEngine;

public class KameraKontrol : MonoBehaviour
{
    public Transform hedef; // Hierarchy'den Topu buraya sürükle
    public float fareHassasiyeti = 200f;
    public Vector3 mesafe = new Vector3(0, 3, -5); // Topun ne kadar arkasında duracak

    private float fareX, fareY;

    void Start()
    {
        
        Cursor.lockState = CursorLockMode.Locked;
    }

    void LateUpdate()
    {
        if (hedef == null) return;

        // Fare hareketlerini alıyoruz
        fareX += Input.GetAxis("Mouse X") * fareHassasiyeti * Time.deltaTime;
        fareY -= Input.GetAxis("Mouse Y") * fareHassasiyeti * Time.deltaTime;

        
        fareY = Mathf.Clamp(fareY, -20f, 60f);

        // Yeni rotasyonu ve pozisyonu hesapla
        Quaternion rotasyon = Quaternion.Euler(fareY, fareX, 0);
        transform.position = hedef.position + (rotasyon * mesafe);

        // Kamera her zaman topa baksın
        transform.LookAt(hedef.position + Vector3.up * 0.5f);
    }
}