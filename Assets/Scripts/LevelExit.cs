using System.Collections;
using System.Collections.Generic;
using UnityEditor.SearchService;
using UnityEngine.SceneManagement;
using UnityEngine;

public class LevelExit : MonoBehaviour
{
    [SerializeField] float levelLoadDelay = 1f;
     void OnTriggerEnter2D(Collider2D other)
    { 
        if (other.tag == "Player")
        {
            StartCoroutine(LoadNextLevel());
        }
        

    }

    IEnumerator LoadNextLevel()
    {
        yield return new WaitForSecondsRealtime(levelLoadDelay);
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextScenedex = currentSceneIndex + 1;

        if(nextScenedex == SceneManager.sceneCountInBuildSettings)
        {
            nextScenedex = 0;
        }

        FindObjectOfType<ScenePersist>().ResetScenePersist();
        SceneManager.LoadScene(nextScenedex);
    }
}




