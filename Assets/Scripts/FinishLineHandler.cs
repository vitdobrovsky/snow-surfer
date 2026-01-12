using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishLineHandler : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        int layerIndex = LayerMask.NameToLayer("Player");
        if (collision.gameObject.layer == layerIndex)
        {
            Debug.Log("Finish Line Crossed!");
            Invoke(nameof(ReloadScene), 1f);
        }
    }
    private void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}