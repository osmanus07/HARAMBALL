using UnityEngine;

public class CarkKontrol : MonoBehaviour
{
    [Header("Ayarlar")]
    public float donmeHizi = 50f;
    public Vector3 donmeEkseni = Vector3.up; // Çarkın hangi yöne döneceği (Y ekseni varsayılan)

    private Rigidbody rb;

    void Start()
    {
        // Fiziksel etkileşim için Rigidbody şart
        rb = GetComponent<Rigidbody>();

        // Çarkın fizik ayarlarını kodla sağlama alalım
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
        }
        else
        {
            Debug.LogError("Lütfen Çark objesine bir Rigidbody ekleyin!");
        }
    }

    void FixedUpdate()
    {
        // Sadece transform.Rotate kullanırsan top üzerinde kayar.
        // MoveRotation kullanırsan Unity topa "burası hareket ediyor" mesajı gönderir.
        Quaternion deltaRotation = Quaternion.Euler(donmeEkseni * donmeHizi * Time.fixedDeltaTime);
        rb.MoveRotation(rb.rotation * deltaRotation);
    }
}