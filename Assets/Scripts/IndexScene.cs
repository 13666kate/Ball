using UnityEngine;
using UnityEngine.SceneManagement;

namespace WildBall.SceneRun
{
    public class IndexScene : MonoBehaviour
    {

        private void Start()
        {
            
        }
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        public void GoToLavel(int index)
        {
            SceneManager.LoadScene(index);
            Debug.Log($"Переход на сцену с индексом {index} ");
        }

        public void RestartScene()
        {
            Scene curentScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(curentScene.name);
        }

        public void Pause()
        {
            Time.timeScale = 0f;
        }

        public void RePause()
        {
            Time.timeScale = 1f;
        }

    }
}
