using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(BoxCollider2D))]
public class LevelExitTrigger : MonoBehaviour
{
    public enum TransitionMode
    {
        LoadSceneByName,
        MoveWithinScene
    }

    [Header("Modo de transición")]
    [SerializeField] private TransitionMode mode = TransitionMode.MoveWithinScene;

    [Header("Música al cambiar de nivel")]
    [SerializeField] private AudioClip nextLevelMusic;
    [SerializeField] [Range(0f, 1f)] private float musicVolume = 0.5f;

    [Header("Si cambias de escena")]
    [SerializeField] private string nextSceneName = "NivelFinal";

    [Header("Si mueves dentro de la misma escena")]
    [SerializeField] private Transform targetSpawnPoint;
    [SerializeField] private GameObject currentLevelRoot;
    [SerializeField] private GameObject nextLevelRoot;
    [SerializeField] private Transform cinemachineCamera;
    [SerializeField] private Vector3 cameraOffset = new Vector3(0f, 0f, -10f);

    private bool triggered;

    private void Reset()
    {
        GetComponent<BoxCollider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered || !other.CompareTag("Player")) return;
        triggered = true;

        if (MusicFader.Instance != null && nextLevelMusic != null)
        {
            MusicFader.Instance.PlayMusicWithFade(nextLevelMusic, musicVolume);
        }

        if (mode == TransitionMode.LoadSceneByName)
        {
            if (!string.IsNullOrEmpty(nextSceneName))
            {
                SceneManager.LoadScene(nextSceneName);
            }
        }
        else if (mode == TransitionMode.MoveWithinScene && targetSpawnPoint != null)
        {
            Rigidbody2D rb = other.GetComponent<Rigidbody2D>();
            if (rb != null) rb.velocity = Vector2.zero;

            other.transform.position = targetSpawnPoint.position;

            if (currentLevelRoot != null) currentLevelRoot.SetActive(false);
            if (nextLevelRoot != null) nextLevelRoot.SetActive(true);

            if (cinemachineCamera != null)
            {
                cinemachineCamera.position = targetSpawnPoint.position + cameraOffset;
            }
        }
    }
}