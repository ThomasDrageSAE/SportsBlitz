using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class IntroManager : MonoBehaviour
{
    public string nextSceneName;
    public AudioClip clickSound;
    private AudioSource audioSource;
    private bool clicked = false;

    void Start()
    {
        audioSource = gameObject.GetComponent<AudioSource>();
    }

    void Update()
    {
        if (!clicked && Mouse.current.leftButton.wasPressedThisFrame)
        {
            clicked = true;
            StartCoroutine(PlayClickAndLoad());
        }
    }

    private System.Collections.IEnumerator PlayClickAndLoad()
    {

        if (clickSound != null)
            audioSource.PlayOneShot(clickSound);


        if (MusicManager.Instance != null)
            MusicManager.Instance.PlayMusic();


        yield return new WaitForSeconds(0.5f);

        SceneManager.LoadScene(nextSceneName);
    }
}