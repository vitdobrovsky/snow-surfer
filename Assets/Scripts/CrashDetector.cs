using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class CrashDetector : MonoBehaviour
{
    [SerializeField] TMP_Text collectedItemsText;
    int collectedItems = 0;
    private void Update()
    {
        collectedItemsText.text = $"Score: {collectedItems}";
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        int layerIndex = LayerMask.NameToLayer("Floor");
        if (collision.gameObject.layer == layerIndex)
        {
            Debug.Log("Player has crashed!");
            Invoke(nameof(ReloadScene), 1f);
        }
        if (collision.gameObject.CompareTag("CheckPoint"))
        {
            collectedItems++;
            Destroy(collision.gameObject);
        }
    }
    private void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}