using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TopKontrol : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    public float hareketHizi = 20f;
    public float maxHiz = 8f;
    public float ziplamaGucu = 7f;
    public float yerdeSuruklenme = 5f;
    public float havadaKontrol = 0.5f;

    [Header("Yeniden Doğma Ayarları")]
    private Vector3 mevcutKayitNoktasi;

    private Rigidbody rb;
    private bool yerdeMi;
    private bool teleportEdiliyor = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        mevcutKayitNoktasi = transform.position;
    }

    void Update()
    {
        // ZIPLAMA
        if (Input.GetKeyDown(KeyCode.Space) && yerdeMi)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * ziplamaGucu, ForceMode.Impulse);
        }

        // TELEPORT (L TUŞU)
        if (Input.GetKeyDown(KeyCode.L) && !teleportEdiliyor)
        {
            StartCoroutine(TeleportEt());
        }
    }

    void FixedUpdate()
    {
        HareketEt();
        HiziSinirla();
        SuruklenmeUygula();
    }

    void HareketEt()
    {
        float yatay = Input.GetAxis("Horizontal");
        float dikey = Input.GetAxis("Vertical");

        if (Camera.main == null) return;

        Vector3 kameraIleri = Camera.main.transform.forward;
        Vector3 kameraSag = Camera.main.transform.right;

        kameraIleri.y = 0;
        kameraSag.y = 0;

        Vector3 hareketYonu = (kameraIleri.normalized * dikey) + (kameraSag.normalized * yatay);
        float kontrol = yerdeMi ? 1f : havadaKontrol;

        rb.AddForce(hareketYonu * hareketHizi * kontrol, ForceMode.Acceleration);
    }

    void HiziSinirla()
    {
        Vector3 yatayHiz = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);

        if (yatayHiz.magnitude > maxHiz)
        {
            Vector3 sinirliHiz = yatayHiz.normalized * maxHiz;
            rb.linearVelocity = new Vector3(sinirliHiz.x, rb.linearVelocity.y, sinirliHiz.z);
        }
    }

    void SuruklenmeUygula()
    {
        if (rb == null) return;
        rb.linearDamping = yerdeMi ? yerdeSuruklenme : 0f;
    }

    IEnumerator TeleportEt()
    {
        teleportEdiliyor = true;

        rb.isKinematic = true;
        yield return new WaitForFixedUpdate();

        transform.position = new Vector3(166.67f, -10.0f, 414f);

        yield return new WaitForFixedUpdate();

        rb.isKinematic = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        yield return new WaitForSeconds(0.2f);
        teleportEdiliyor = false;

        Debug.Log("Teleport başarılı!");
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Zemin") && !teleportEdiliyor)
        {
            YenidenBaslat();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Zemin") && !teleportEdiliyor)
        {
            YenidenBaslat();
        }

        if (other.CompareTag("Finish"))
        {
            SceneManager.LoadScene(2);
        }
    }

    public void YenidenBaslat()
    {
        transform.position = mevcutKayitNoktasi;

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        Debug.Log("Respawn oldu");
    }

    public void KayitNoktasiGuncelle(Vector3 yeniNokta)
    {
        mevcutKayitNoktasi = yeniNokta;
    }

    private void OnCollisionStay(Collision collision)
    {
        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y > 0.5f)
            {
                yerdeMi = true;
                return;
            }
        }
        yerdeMi = false;
    }

    private void OnCollisionExit(Collision collision)
    {
        yerdeMi = false;
    }
}