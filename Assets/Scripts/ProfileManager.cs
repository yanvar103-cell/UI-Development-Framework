using System.Collections.Generic;
using UnityEngine;

// Static helper, NOT attached to any GameObject.
// Keeps a list of profile names and which one is active.
// Every stat key goes through Key(), so each profile has its own stats:
//   ProfileManager.Key("BestScore_Game1")  ->  "Ali_BestScore_Game1"
public static class ProfileManager
{
    private const string ProfileListKey = "ProfileList";        // saved as "Ali,Bek,Guest"
    private const string CurrentProfileKey = "CurrentProfile";
    public const string DefaultProfile = "Guest";               // used if no profile was chosen

    public static string CurrentProfile
    {
        get { return PlayerPrefs.GetString(CurrentProfileKey, DefaultProfile); }//Read the saved text under the key "CurrentProfile". If nothing is saved yet, return "Guest"
    }

    public static string Key(string key)
    {
        return KeyFor(CurrentProfile, key);//KeyFor joins the three parts: profile name + _ + key
    }

    // Same as Key(), but for any profile (used when deleting a profile that isn't active)
    public static string KeyFor(string profile, string key)
    {
        return profile + "_" + key;
    }

    // PlayerPrefs can't store a list, so names are saved in ONE string with commas
    public static List<string> GetProfiles()
    {
        List<string> profiles = new List<string>();
        string saved = PlayerPrefs.GetString(ProfileListKey, "");
        if (saved != "")
            profiles.AddRange(saved.Split(','));
        return profiles;
    }

    public static bool ProfileExists(string name)
    {
        return GetProfiles().Contains(name);
    }

    // Adds a new profile and makes it the active one
    public static void CreateProfile(string name)
    {
        List<string> profiles = GetProfiles();
        if (!profiles.Contains(name))
            profiles.Add(name);

        PlayerPrefs.SetString(ProfileListKey, string.Join(",", profiles));
        LoadProfile(name);
    }

    // Makes an existing profile the active one
    public static void LoadProfile(string name)
    {
        PlayerPrefs.SetString(CurrentProfileKey, name);
        PlayerPrefs.Save();
    }

    // Removes a profile from the list and deletes all its stats.
    // If it was the active profile, the game switches back to Guest.
    public static void DeleteProfile(string name)
    {
        List<string> profiles = GetProfiles();
        profiles.Remove(name);
        PlayerPrefs.SetString(ProfileListKey, string.Join(",", profiles));

        GameResult.DeleteStats(name);

        if (CurrentProfile == name)
            PlayerPrefs.SetString(CurrentProfileKey, DefaultProfile);

        PlayerPrefs.Save();
    }
}
