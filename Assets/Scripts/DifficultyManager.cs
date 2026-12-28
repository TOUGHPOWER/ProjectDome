using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DifficultyManager : MonoBehaviour
{
    // How much enemy stats are multiplied by (1 = normal strength)
    [SerializeField] private float difficultyIncModifier;

    // Added to the modifier each time the difficulty goes up
    [SerializeField] private float modifierIncreaseValue;

    // Names of the difficulties, in order: Easy, Medium, Hard
    [SerializeField] private string[] difficulties;

    // Name of the current difficulty (shown in the Inspector)
    [SerializeField] private string currentDifficulty;

    // Minute of play when each difficulty starts
    private const float MediumStartMinute = 2f;
    private const float HardStartMinute = 3f;

    // Position of the current difficulty in the difficulties array (0 = Easy)
    private int currentDifficultyIndex;

    // Total time played, in seconds
    private float elapsedTime;

    // Whole seconds shown last time, so the timer text is only rebuilt once a second
    private int lastTotalSeconds = -1;

    // Time played as text (hh:mm:ss), shown by the UI
    public string elapsedTimeStr {private set; get; }

    // Time played split into hours, minutes and seconds
    public int elapsedTimeHours { private set; get; }
    public int elapsedTimeMinutes { private set; get; }
    public int elapsedTimeSeconds { private set; get; }

    [SerializeField] List<GameObject> enemyPrefabs;


    // Starts the timer at 0 on the first difficulty
    void Start()
    {
        elapsedTime = 0f;
        currentDifficultyIndex = 0;
        currentDifficulty = difficulties[0];
    }

    // Counts time and checks if the difficulty should go up
    void Update()
    {
        RunTimer();
        UpdateDifficulty();
    }

    // Adds this frame's time. The hh:mm:ss values and text are only
    // rebuilt when a new second starts (building text every frame creates garbage)
    private void RunTimer()
    {
        elapsedTime += Time.deltaTime;

        int totalSeconds = Mathf.FloorToInt(elapsedTime);
        if (totalSeconds == lastTotalSeconds) return;
        lastTotalSeconds = totalSeconds;

        elapsedTimeHours = totalSeconds / 3600;
        elapsedTimeMinutes = (totalSeconds % 3600) / 60;
        elapsedTimeSeconds = totalSeconds % 60;
        elapsedTimeStr = string.Format("{0:00}:{1:00}:{2:00}", elapsedTimeHours, elapsedTimeMinutes, elapsedTimeSeconds);
    }

    // Moves to a harder difficulty when its start minute is reached
    private void UpdateDifficulty()
    {
        // Total minutes played (doesn't go back to 0 after an hour)
        float elapsedMinutes = elapsedTime / 60f;

        // Find which difficulty this time belongs to
        int newDifficultyIndex = 0;
        if (elapsedMinutes >= HardStartMinute)
        {
            newDifficultyIndex = 2;
        }
        else if (elapsedMinutes >= MediumStartMinute)
        {
            newDifficultyIndex = 1;
        }

        // Only go up, and only once per difficulty
        if (newDifficultyIndex > currentDifficultyIndex)
        {
            currentDifficultyIndex = newDifficultyIndex;
            currentDifficulty = difficulties[currentDifficultyIndex];
            difficultyIncModifier += modifierIncreaseValue;
        }
    }

    // Scales a newly spawned enemy once. Call it right after Instantiate,
    // before the enemy's Start() runs, so the health change is used.
    public void UpdateEnemyStats(BaseEnemy enemyScript)
    {
        enemyScript.StartingMaxHealth = Mathf.RoundToInt(enemyScript.StartingMaxHealth * difficultyIncModifier);

        enemyScript.Damage = Mathf.RoundToInt(enemyScript.Damage * difficultyIncModifier);

        // Speed is a float, so it isn't rounded
        enemyScript.Agent.speed *= difficultyIncModifier;
    }


}
