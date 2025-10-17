using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    [Range(0.5f, 5f)]
    public float duration = 1f;

    public Dictionary<string, LoadSceneMode> dics = new Dictionary<string, LoadSceneMode>();
    public void InitDictionary()
    {
        dics.Add("MainScene",LoadSceneMode.Additive);
        dics.Add("LevelScene", LoadSceneMode.Additive);
    }

    

    
    IEnumerator Start()
    {
        
        InitDictionary();
        foreach (var scene in dics) 
        {
            yield return StartCoroutine(LoadScene(scene.Key , scene.Value));
            
        }
        StartCoroutine(Fade(0));
        
    }
    IEnumerator LoadScene(string sceneName , LoadSceneMode mode)
    {
        yield return SceneManager.LoadSceneAsync(sceneName, mode);
        Scene loadScene = SceneManager.GetSceneAt(SceneManager.sceneCount - 1);
        SceneManager.SetActiveScene(loadScene);
    }

    IEnumerator Fade(float finalAlpha)
    {
        SceneManager.SetActiveScene(SceneManager.GetSceneByName("LevelScene"));
        canvasGroup.blocksRaycasts = true;

        float fadespeed = Mathf.Abs(canvasGroup.alpha -  finalAlpha) * duration;

        while(!Mathf.Approximately(canvasGroup.alpha, finalAlpha))
        {
            canvasGroup.alpha = Mathf.MoveTowards(canvasGroup.alpha, finalAlpha, fadespeed * Time.deltaTime);

            yield return null;
        }
        canvasGroup.blocksRaycasts = false;

        SceneManager.UnloadSceneAsync("FadeInScene");
    }

    
    
}
