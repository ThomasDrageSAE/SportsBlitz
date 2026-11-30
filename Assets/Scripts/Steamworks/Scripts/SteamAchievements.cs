using UnityEngine;
using Helper.Blake;

public class SteamAchievementsManager : Singleton<SteamAchievementsManager>
{
    [SerializeField] private bool debug = false;

    public bool IsThisAchievementUnlocked(Achievements achievementID)
    {
        Steamworks.Data.Achievement achievement = new(achievementID.ToString());
        if (debug) Debug.Log($"Achievement {achievement} status: {achievement.State}");
        return achievement.State;

    }

    public void UnlockAchievement(Achievements achievementID)
    {
        Steamworks.Data.Achievement achievement = new(achievementID.ToString());
        achievement.Trigger();

        if (debug) Debug.Log($"Achievement Unlocked: {achievementID}");
    }

    public void ClearAchievement(Achievements achievementID)
    {
        Steamworks.Data.Achievement achievement = new(achievementID.ToString());
        achievement.Clear();

        if (debug) Debug.Log($"Achievement Cleared: {achievementID}");
    }
}

public enum Achievements
{
    ACH_FIRST_WIN,
    ACH_FIRST_KNOCKOUT,
    ACH_FIRST_GOAL,
    ACH_HIGHSCORE_10,

}