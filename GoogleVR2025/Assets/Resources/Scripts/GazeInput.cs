using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GazeInput : MonoBehaviour
{
    private bool isLooked = false;
    public float timerDuration = 3;
    private float lookTimer = 0;

    public Light spotLight1;
    public Light spotLight2;
    public Light faroLight; 

    public GameObject pared;
    public AudioSource audio;
    public Text infoText;
    public float hideDelay = 7;

    public Camera mainCamera;         
    public Camera cinematicCamera;    
    public float cinematicDuration = 5; 

    IEnumerator HideTextAfterSeconds(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        if (infoText != null)
            infoText.gameObject.SetActive(false);
    }

    void Start()
{
    Screen.sleepTimeout = SleepTimeout.NeverSleep;
   
    if (mainCamera != null && !mainCamera.CompareTag("MainCamera"))
    {
        mainCamera.tag = "MainCamera";
        Debug.Log("Tag MainCamera asignado automáticamente");
    }
    
    if (PlayerPrefs.GetInt("FusibleColocado", 0) == 1)
    {
        if (spotLight1 != null)
            spotLight1.range = 15;

        if (spotLight2 != null)
            spotLight2.range = 15;

        if (pared != null)
            pared.SetActive(false);
    }

    GameObject fusible = GameObject.FindGameObjectWithTag("Fusible");
    if (fusible != null && PlayerPrefs.GetInt("TieneFusible", 0) == 1)
        fusible.SetActive(false);

    GameObject antorcha = GameObject.FindGameObjectWithTag("Antorcha");
    if (antorcha != null && PlayerPrefs.GetInt("TieneAntorcha", 0) == 1)
        antorcha.SetActive(false);

    if (mainCamera != null)
        mainCamera.enabled = true;
    if (cinematicCamera != null)
        cinematicCamera.enabled = false;

        if (faroLight != null)
            faroLight.enabled = false;
    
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
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 10f))
        {
            GameObject target = hit.collider.gameObject;

            if (target.CompareTag("Fusible"))
            {
                PlayerPrefs.SetInt("TieneFusible", 1);
                PlayerPrefs.Save();
                target.SetActive(false);
            }
            else if (target.CompareTag("Antorcha"))
            {
                PlayerPrefs.SetInt("TieneAntorcha", 1);
                PlayerPrefs.Save();
                target.SetActive(false);
            }
            else if (target.CompareTag("Panel"))
            {
                if (PlayerPrefs.GetInt("TieneFusible", 0) == 1)
                {
                    PlayerPrefs.SetInt("TieneFusible", 0);
                    PlayerPrefs.SetInt("FusibleColocado", 1);
                    PlayerPrefs.Save();

                    if (spotLight1 != null)
                        spotLight1.range = 15;
                    if (spotLight2 != null)
                        spotLight2.range = 15;
                    if (pared != null)
                        pared.SetActive(false);
                    if (audio != null)
                        audio.Play();
                }
                else
                {
                    ShowInfo("Primero debería de buscar el fusible");
                }
            }
            else if (target.CompareTag("Brasero"))
            {
                if (PlayerPrefs.GetInt("TieneAntorcha", 0) == 1 && PlayerPrefs.GetInt("FusibleColocado", 0) == 1)
                {
                    PlayerPrefs.SetInt("TieneAntorcha", 0);
                    PlayerPrefs.Save();
                    StartCoroutine(CinematicSequence());
                }
                else if (PlayerPrefs.GetInt("FusibleColocado", 0) == 0)
                {
                    ShowInfo("No puedo subir hasta que encuentre el fusible");
                }
                else
                {
                    ShowInfo("Tengo que buscar una manera de encenderlo");
                }
            }
        }
    }

    void ShowInfo(string message)
    {
        if (infoText != null)
        {
            infoText.text = message;
            infoText.gameObject.SetActive(true);
            Canvas.ForceUpdateCanvases();
            StartCoroutine(HideTextAfterSeconds(hideDelay));
        }
    }

IEnumerator CinematicSequence()
{
 
    
    GameObject gvr = GameObject.FindWithTag("gvr");
    if (gvr != null)
    {
        gvr.SetActive(false);
        Debug.Log("GVR desactivado");
    }
    
    if (mainCamera != null)
    {
        mainCamera.enabled = false;
        // IMPORTANTE: Mantener el tag en la cámara cinemática
        if (cinematicCamera != null)
            cinematicCamera.tag = "MainCamera";
    }
    
    if (cinematicCamera != null)
        cinematicCamera.enabled = true;

    yield return new WaitForSeconds(1.5f);

    if (faroLight != null)
    {
        faroLight.enabled = true;
        faroLight.intensity = 0f;
        float elapsed = 0f;
        while (elapsed < 2f)
        {
            elapsed += Time.deltaTime;
            faroLight.intensity = Mathf.Lerp(0, 5, elapsed / 2);
            yield return null;
        }
    }

    yield return new WaitForSeconds(cinematicDuration);

    SceneManager.LoadScene("Final");
   
}
}
