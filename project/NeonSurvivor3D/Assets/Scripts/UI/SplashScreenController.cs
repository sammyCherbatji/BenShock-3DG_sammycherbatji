using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class SplashScreenController : MonoBehaviour
{
    [Header("Splash Settings")]
    public float displayDuration = 4f;
    public float fadeDuration = 1f;

    [Header("UI References")]
    public Image splashImage;

    private void Start()
    {
        StartCoroutine(PlaySplashScreen());
    }

    private IEnumerator PlaySplashScreen()
    {
        Color imageColor = splashImage.color;

        imageColor.a = 0f;
        splashImage.color = imageColor;

        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            imageColor.a = Mathf.Clamp01(timer / fadeDuration);
            splashImage.color = imageColor;
            yield return null;
        }

        imageColor.a = 1f;
        splashImage.color = imageColor;

        yield return new WaitForSeconds(displayDuration);

        timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            imageColor.a = 1f - Mathf.Clamp01(timer / fadeDuration);
            splashImage.color = imageColor;
            yield return null;
        }

        SceneManager.LoadScene("MainMenu");
    }
}