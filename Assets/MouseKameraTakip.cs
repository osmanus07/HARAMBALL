using UnityEngine;

public class MouseKameraTakip : MonoBehaviour
{
    public Transform hedef; // Topun Transform'u
    public float fareHassasiyeti = 200f;
    public Vector3 mesafe; // Top ile kamera arasındaki mesafe (Örn: 0, 3, -5)

    private float xRotasyonu = 0f;
    private float yRotasyonu = 0f;

    void Start()
    {
        // Fareyi oyun ekranına hapseder ve gizler
        Cursor.lockState = CursorLockMode.Locked;
    }

    void LateUpdate()
    {
        // Fare hareketlerini alıyoruz
        float fareX = Input.GetAxis("Mouse X") * fareHassasiyeti * Time.deltaTime;
        float fareY = Input.GetAxis("Mouse Y") * fareHassasiyeti * Time.deltaTime;

        yRotasyonu += fareX;
        xRotasyonu -= fareY;

        // Kameranın yukarı-aşağı bakışını sınırla
        xRotasyonu = Mathf.Clamp(xRotasyonu, -20f, 60f);

        // Kameranın yeni rotasyonunu hesapla
        Quaternion rotasyon = Quaternion.Euler(xRotasyonu, yRotasyonu, 0);

        // Kamerayı topun etrafında döndürerek konumlandır
        transform.position = hedef.position + (rotasyon * mesafe);

        // Kamera her zaman topa baksın
        transform.LookAt(hedef.position + Vector3.up * 0.5f);
    }
}