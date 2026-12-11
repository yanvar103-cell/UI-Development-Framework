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
        get { return PlayerPrefs.GetString(CurrentProfileKey, DefaultProfile); }
    }

    public static string Key(string key)
    {
        return CurrentProfile + "_" + key;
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
}
