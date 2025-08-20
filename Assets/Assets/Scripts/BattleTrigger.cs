using UnityEngine;
using UnityEngine.SceneManagement; 

public class BattleTrigger : MonoBehaviour
{
    [Header("Battle Scene Settings")]
    public string battleSceneName = "BattleScene"; 

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Battle triggered!");

            
            if (BattleManager.Instance != null)
            {
                BattleManager.Instance.SavePlayerPosition(other.gameObject);
            }

            SceneManager.LoadScene(battleSceneName);
        }
    }
}
