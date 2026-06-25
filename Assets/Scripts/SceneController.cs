using UnityEngine;
using UnityEngine.SceneManagement;

[System.Obsolete("Obsolete class")]
public class SceneController : MonoBehaviour
{
    public void SceneChange(string name)
    {
        SceneManager.LoadScene(name);
        Time.timeScale = 1f;
    }
}
