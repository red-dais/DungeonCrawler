using UnityEngine;

public class BattleManager : MonoBehaviour
{
    public static BattleManager Instance;

    [Header("Return Position Settings")]
    public Vector3 returnPosition;
    public Quaternion returnRotation;
    public bool returningFromBattle = false;

    private void Awake()
    {
       
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); 
        }
        else
        {
            Destroy(gameObject); 
        }
    }

    
    public void SavePlayerPosition(GameObject player)
    {
        returnPosition = player.transform.position;
        returnRotation = player.transform.rotation;
    }

    
    public void ClearSavedPosition()
    {
        returnPosition = Vector3.zero;
        returnRotation = Quaternion.identity;
        returningFromBattle = false;
    }
}
