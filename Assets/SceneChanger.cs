using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    
    public void OyunaBasla()
    {
        
        SceneManager.LoadScene(1);
    }

    public void OyundanCik()
    {
        Application.Quit();
        Debug.Log("Oyun kapatıldı.");
    }
}