using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Eğer içinden geçen objenin etiketi "Player" ise
        if (other.CompareTag("Player"))
        {
            // Topun üzerindeki TopKontrol scriptine ulaş
            TopKontrol top = other.GetComponent<TopKontrol>();

            if (top != null)
            {
                // Topa bu Checkpoint'in konumunu yeni kayıt noktası olarak bildir
                
                Vector3 yeniNokta = new Vector3(transform.position.x, transform.position.y + 1f, transform.position.z);
                top.KayitNoktasiGuncelle(yeniNokta);

                //cp ye girince rengi yeşi olur
                GetComponent<Renderer>().material.color = Color.green;

                Debug.Log("Kayit Noktasi Gecildi!");
            }
        }
    }
}