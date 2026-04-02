using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class TVSignOffController : MonoBehaviour
{
    [Header("Countdown")]
    public float secondsBeforeFade = 10f;
    public TMP_Text countdownText;

    [Header("Fade")]
    public Image blackFadeImage;
    public float fadeDuration = 3f;

    [Header("Quit")]
    public bool quitApplication = true;

    private float timer;

    void Start()
    {
        timer = secondsBeforeFade;

        if (blackFadeImage != null)
        {
            Color c = blackFadeImage.color;
            c.a = 0;
            blackFadeImage.color = c;
        }
    }

    void Update()
    {
        timer -= Time.deltaTime;

        // Update countdown text
        if (countdownText != null)
        {
            int t = Mathf.CeilToInt(timer);
            countdownText.text = "Station signing off in " + t + "...";
        }

        if (timer <= 0)
        {
            StartCoroutine(FadeToBlack());
            enabled = false;
        }
    }

    IEnumerator FadeToBlack()
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Clamp01(elapsed / fadeDuration);

            Color c = blackFadeImage.color;
            c.a = alpha;
            blackFadeImage.color = c;

            yield return null;
        }

        yield return new WaitForSeconds(1.5f);

        if (quitApplication)
        {
            Debug.Log("Application quitting (works in build, not in editor).");
            Application.Quit();
        }
    }
}
