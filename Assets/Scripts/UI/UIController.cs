using UnityEngine;
using TMPro;

// The in-game HUD: energy, Reactor level and time played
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


    // Finds the player and the Reactor
    void Start()
    {
        playerInfo = FindAnyObjectByType<PlayerInfo>();
        reactor = FindAnyObjectByType<Reactor>();
    }

    // Refreshes the HUD texts that changed
    void Update()
    {
        UpdateEnergy();
        UpdateLevels();
        UpdateTimer();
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
