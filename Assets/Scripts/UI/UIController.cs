using UnityEngine;
using TMPro;

// The in-game HUD: energy, Reactor level, time played and the deposit hint
public class UIController : MonoBehaviour
{
    [Header("Refs")]
    // Where the shown values come from
    [SerializeField] private Reactor reactor;
    [SerializeField] private PlayerInfo playerInfo;
    [SerializeField] private DifficultyManager difficultyManager;

    // Reactor level and timer texts
    [SerializeField] private TextMeshProUGUI reactorLevelText;
    [SerializeField] private TextMeshProUGUI timerText;

    [Header("Currencies")]
    // Energy text
    [SerializeField] private TextMeshProUGUI energyText;

    // Last values shown, so each text is only rebuilt when its value changes
    private int lastEnergy = -1;
    private int lastUpgradeLevel = -1;
    private string lastTimerText;

    // "Hold SPACE" hint on the lower part of the screen
    private TextMeshProUGUI depositPrompt;


    // Finds the player and the Reactor, and creates the deposit hint
    void Start()
    {
        playerInfo = FindAnyObjectByType<PlayerInfo>();
        reactor = FindAnyObjectByType<Reactor>();
        CreateDepositPrompt();
    }

    // Copies the energy text, so the hint matches the HUD and needs no editor setup.
    // It shares the energy text's parent, so it also hides when the game is paused.
    private void CreateDepositPrompt()
    {
        depositPrompt = Instantiate(energyText, energyText.transform.parent);
        depositPrompt.text = "Hold SPACE to Deposit";
        depositPrompt.alignment = TextAlignmentOptions.Center;

        RectTransform rect = depositPrompt.rectTransform;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.25f); // centered, a quarter up the screen
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(600f, 50f); // wide enough to stay on one line
        depositPrompt.enabled = false;
    }

    // Refreshes the HUD texts that changed
    void Update()
    {
        UpdateEnergy();
        UpdateLevels();
        UpdateTimer();
    }

    // Runs after every building's Update, so it knows if one offered a deposit this frame
    void LateUpdate()
    {
        depositPrompt.enabled = playerInfo.DepositOfferFrame == Time.frameCount
            && playerInfo.CurrentNumEnergy > 0;
    }

    // Shows the player's energy (only when it changed)
    private void UpdateEnergy()
    {
        if (playerInfo.CurrentNumEnergy == lastEnergy) return;
        lastEnergy = playerInfo.CurrentNumEnergy;
        energyText.text = lastEnergy.ToString();
    }

    // Shows the Reactor level (only when it changed)
    private void UpdateLevels()
    {
        if (reactor.currentUpgradeLevel == lastUpgradeLevel) return;
        lastUpgradeLevel = reactor.currentUpgradeLevel;
        reactorLevelText.text = $"Level Reached for Restoration: {reactor.currentUpgradeLevel} / {reactor.maxUpgradeLevel}";
    }

    // Shows the time played (the timer text only changes once a second)
    private void UpdateTimer()
    {
        if (difficultyManager.elapsedTimeStr == lastTimerText) return;
        lastTimerText = difficultyManager.elapsedTimeStr;
        timerText.text = lastTimerText;
    }
}
