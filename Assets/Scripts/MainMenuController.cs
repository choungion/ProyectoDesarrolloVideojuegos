using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    [Header("Panel Extras")]
    [SerializeField] private GameObject extrasPanel;

    [SerializeField] private CanvasGroup extrasCanvas;
    [SerializeField] private float fadeDuration = 0.15f;

    private Coroutine fadeRoutine;

    private void Awake()
    {
        if (extrasPanel != null)
        {
            extrasPanel.SetActive(false);
        }

    }

    private void Update()
    {
        if (extrasPanel != null && extrasPanel.activeSelf &&
            Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CloseExtras();
        }
    }


    public void PlayGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }    

    public void QuitGame()
    {
        print("Saliendo del juego");
        Application.Quit();
    }

    public void OpenExtras()
    {
        if (extrasPanel == null)
        {
            Debug.LogWarning("No hay panel de extras");
            return;
        }

        extrasPanel.SetActive(true);
        extrasPanel.transform.SetAsLastSibling();

        if (extrasCanvas != null)
        {
            extrasCanvas.blocksRaycasts = true;
            FadeTo(1f);
        }
    }

    public void CloseExtras()
    {
        if (extrasPanel == null || !extrasPanel.activeSelf)
        {
            Debug.LogWarning("No hay panel de extras o no está activo");
            return;
        }

        if (extrasCanvas != null)
            FadeTo(0f, deactivateAtEnd: true);
        else
            extrasPanel.SetActive(false);
    }

    private void FadeTo(float target, bool deactivateAtEnd = false)
    {
        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        fadeRoutine = StartCoroutine(FadeRoutine(target, deactivateAtEnd));
    }

    private IEnumerator FadeRoutine(float target, bool deactivateAtEnd)
    {
        float start = extrasCanvas.alpha;
        float t = 0f;

        while (t < fadeDuration)
        {
            t += Time.unscaledDeltaTime;
            extrasCanvas.alpha = Mathf.Lerp(start, target, t / fadeDuration);
            yield return null;
        }

        extrasCanvas.alpha = target;
        extrasCanvas.blocksRaycasts = target > 0.5f;

        if (deactivateAtEnd)
            extrasPanel.SetActive(false);

        fadeRoutine = null;
    }
}
