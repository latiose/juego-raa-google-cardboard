using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GazeInputEscena : MonoBehaviour
{
    public string nextScene;

    private bool isLooked = false;
    public float timerDuration = 3f;
    private float lookTimer = 0f;

    public Text infoText;
    public float hideDelay = 7f;

    void Start()
    {
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        Scene scene = SceneManager.GetActiveScene();
       
        if (scene.name == "Menu")
        {
            if (PlayerPrefs.GetInt("HasSeenText", 0) == 0)
            {
                if (infoText != null)
                {
                    infoText.gameObject.SetActive(true);
                    Canvas.ForceUpdateCanvases();
                    StartCoroutine(HideTextAfterSeconds(hideDelay));
                }

                PlayerPrefs.SetInt("HasSeenText", 1);
                PlayerPrefs.Save();
            }
            else if (infoText != null)
            {
                infoText.gameObject.SetActive(false);
            }

            StartCoroutine(RestorePlayerPosition());
        }
    }

    void OnEnable()
    {
        Scene scene = SceneManager.GetActiveScene();

        if (scene.name == "Menu")
        {
            StartCoroutine(RestorePlayerPosition());
        }
    }

    IEnumerator RestorePlayerPosition()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
            yield break;

        if (PlayerPrefs.HasKey("LastScene"))
        {
            string lastScene = PlayerPrefs.GetString("LastScene", "");

            if (lastScene == "Game")
            {
                if (PlayerPrefs.HasKey("BeforeGameX"))
                {
                    float x = PlayerPrefs.GetFloat("BeforeGameX");
                    float y = PlayerPrefs.GetFloat("BeforeGameY");
                    float z = PlayerPrefs.GetFloat("BeforeGameZ");

                    Vector3 targetPos = new Vector3(x, y, z);
                    CharacterController cc = player.GetComponent<CharacterController>();
                    if (cc != null)
                    {
                        cc.enabled = false;
                        player.transform.position = targetPos;
                        cc.enabled = true;
                    }
                    else
                    {
                        player.transform.position = targetPos;
                    }

                    PlayerPrefs.DeleteKey("BeforeGameX");
                    PlayerPrefs.DeleteKey("BeforeGameY");
                    PlayerPrefs.DeleteKey("BeforeGameZ");
                    PlayerPrefs.Save();
                }
            }
        }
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

    public void setIsLooked(bool looked)
    {
        isLooked = looked;
    }

    public void OnPointerClick()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (!string.IsNullOrEmpty(nextScene))
        {
            if (SceneManager.GetActiveScene().name == "Menu" && nextScene == "Game")
            {
                if (player != null)
                {
                    Vector3 pos = player.transform.position;
                    PlayerPrefs.SetFloat("BeforeGameX", pos.x);
                    PlayerPrefs.SetFloat("BeforeGameY", pos.y);
                    PlayerPrefs.SetFloat("BeforeGameZ", pos.z);
                    PlayerPrefs.Save();
                }
            }

            string currentScene = SceneManager.GetActiveScene().name;
            PlayerPrefs.SetString("LastScene", currentScene);
            PlayerPrefs.Save();
            SceneManager.LoadScene(nextScene);
        }
    }

    IEnumerator HideTextAfterSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        if (infoText != null)
            infoText.gameObject.SetActive(false);
    }
}
