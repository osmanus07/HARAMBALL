using UnityEngine;

public class HareketliEngel : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    public float mesafe = 5f;
    public float hiz = 3f;
    public float zamanKaymasi = 0f;

    [Header("Eksen Seçimi")]
    public bool sagaSola = true;
    public bool tersineGit = false;

    private Vector3 baslangicPozisyonu;

    void Start()
    {
        baslangicPozisyonu = transform.position;
    }

    void Update()
    {
        float hareket = Mathf.PingPong((Time.time + zamanKaymasi) * hiz, mesafe);

        if (tersineGit) hareket = -hareket;

        if (sagaSola)
        {
            // X ekseninde hareket (Sağ-Sol)
            transform.position = baslangicPozisyonu + new Vector3(hareket, 0, 0);
        }
        else
        {
            // Z ekseninde hareket (İleri-Geri)
            transform.position = baslangicPozisyonu + new Vector3(0, 0, hareket);
        }
    }
}