using UnityEngine;

public class Asansor : MonoBehaviour
{
    public float mesafe = 5f; 
    public float hiz = 2f;    

    private Vector3 baslangicPozisyonu;

    void Start()
    {
        // Bloğun durduğu ilk yeri kaydedelim ki oradan hesap yapalım
        baslangicPozisyonu = transform.position;
    }

    void Update()
    {
        // PingPong fonksiyonu, verdiğin değerler arasında git-gel yapar
        float yeniY = Mathf.PingPong(Time.time * hiz, mesafe);

        // Sadece Y ekseninde hareket ettiriyoruz
        transform.position = baslangicPozisyonu + new Vector3(0, yeniY, 0);
    }
}