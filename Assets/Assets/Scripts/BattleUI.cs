using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.SceneManagement;

public class BattleUI : MonoBehaviour
{
    public TextMeshProUGUI playerHPText;
    public TextMeshProUGUI enemyHPText;
    public Button sunRayButton;
    public Button shockButton;
    public Button healButton;

    public BattleCharacter playerCharacter;
    public BattleCharacter enemyCharacter;

    public WinPopupUI popupUI;
    public string dungeonSceneName = "DungeonScene"; 

    private int playerHP = 100;
    public int enemyHP = 30;
    private bool isPlayerTurn = true;

    void Start()
    {
        UpdateUI();

        sunRayButton.onClick.AddListener(() => CastSpell("Sun Ray"));
        shockButton.onClick.AddListener(() => CastSpell("Shock"));
        healButton.onClick.AddListener(() => CastSpell("Heal"));

        UpdateButtonInteractable();

        SceneManager.sceneLoaded += OnDungeonLoaded;
    }

    void CastSpell(string spellName)
    {
        if (!isPlayerTurn) return;

        playerCharacter.PlayAttack();
        StartCoroutine(ApplySpellEffect(spellName));
    }

    IEnumerator ApplySpellEffect(string spellName)
    {
        yield return new WaitForSeconds(0.7f);

        switch (spellName)
        {
            case "Sun Ray":
                enemyHP -= 15;
                break;
            case "Shock":
                enemyHP -= 30;
                break;
            case "Heal":
                playerHP += 10;
                if (playerHP > 100) playerHP = 100;
                break;
        }

        UpdateUI();

        if (enemyHP <= 0)
        {
            StartCoroutine(HandleVictory());
            yield break;
        }

        isPlayerTurn = false;
        UpdateButtonInteractable();

        if (enemyHP > 0)
            StartCoroutine(EnemyTurn());
    }

    IEnumerator EnemyTurn()
    {
        yield return new WaitForSeconds(0.7f);

        enemyCharacter.PlayAttack();
        yield return new WaitForSeconds(0.7f);
        

        playerHP -= 10;
        if (playerHP < 0) playerHP = 0;

        UpdateUI();

        if (playerHP <= 0)
        {
            StartCoroutine(HandleDefeat());
            yield break;
        }

        isPlayerTurn = true;
        UpdateButtonInteractable();
    }

    void UpdateUI()
    {
        playerHPText.text = "HP: " + playerHP + "/100";
        enemyHPText.text = "Enemy HP: " + enemyHP;
    }

    void UpdateButtonInteractable()
    {
        sunRayButton.interactable = isPlayerTurn;
        shockButton.interactable = isPlayerTurn;
        healButton.interactable = isPlayerTurn;
    }

    IEnumerator HandleVictory()
    {
        if (popupUI != null)
            popupUI.ShowWinPopup("You defeated the enemy!");

        yield return new WaitForSeconds(2f);

        if (BattleManager.Instance != null)
            BattleManager.Instance.returningFromBattle = true;

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync("DungeonLevel1");
        while (!asyncLoad.isDone)
        {
            yield return null;
        }
    }

    IEnumerator HandleDefeat()
    {
        if (popupUI != null)
            popupUI.ShowWinPopup("You were defeated...");

        yield return new WaitForSeconds(2f);

        if (BattleManager.Instance != null)
            BattleManager.Instance.returningFromBattle = true;

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(dungeonSceneName);
        while (!asyncLoad.isDone)
        {
            yield return null;
        }
    }

    void OnDungeonLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == dungeonSceneName && BattleManager.Instance != null && BattleManager.Instance.returningFromBattle)
        {
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null)
            {
                player.transform.position = BattleManager.Instance.returnPosition;
                player.transform.rotation = BattleManager.Instance.returnRotation;
            }

            BattleManager.Instance.ClearSavedPosition();
        }
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnDungeonLoaded;
    }
}
