using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GazeInputFinal : MonoBehaviour
{



    private bool isLooked = false;
    public float timerDuration = 3f;
    private float lookTimer = 0f;



    void Start()
    {
        
    
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        
    }

 void Update()
    {
        if (isLooked)
        {
            lookTimer += Time.deltaTime;

            if (lookTimer > timerDuration)
            {
                lookTimer = 0f;
                OnPointerClick();
            }
        }
        else
        {
            lookTimer = 0f;
        }
    }

    public void OnPointerClick()
    {

    }
    public void setIsLooked(bool looked)
    {
        isLooked = looked;
    }
    public void ChangeScene()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        SceneManager.LoadScene("Menu");
    }

	public void ExitGame()
	{
        
		Application.Quit();
	}
  
}
