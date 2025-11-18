using UnityEngine;
using UnityEngine.SceneManagement;

public class WelcomeController : MonoBehaviour
{
        public void OnStart()
    {
        SceneManager.LoadScene("SampleScene");
    }
}
