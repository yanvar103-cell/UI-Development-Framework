using System.Collections.Generic;
using UnityEngine;
using TMPro;

// Put this on any GameObject in the ProfileScreen scene.
// UI: an InputField (new name), a Dropdown (saved profiles),
//     Save + Load buttons, a status text and a "current profile" text.
// Buttons: Save -> OnSaveClicked, Load -> OnLoadClicked (set in OnClick in the Inspector)
public class ProfileScreen : MonoBehaviour
{
    [SerializeField] private TMP_InputField _nameInput;
    [SerializeField] private TMP_Dropdown _profileDropdown;
    [SerializeField] private TMP_Text _currentProfileText;
    [SerializeField] private TMP_Text _statusText;
    [SerializeField] private int _maxNameLength = 12;

    private void Start()
    {
        _nameInput.characterLimit = _maxNameLength;
        RefreshUI();
        _statusText.text = "";
    }

    // PUBLIC: Save button
    public void OnSaveClicked()
    {
        string name = _nameInput.text.Trim();   // Trim removes spaces at the start/end

        if (name == "")
        {
            _statusText.text = "Please enter a name.";
            return;
        }
        if (name.Contains(",") || name.Contains("_"))
        {
            // ',' separates names in the saved list, '_' separates name and key
            _statusText.text = "Name can't contain ',' or '_'.";
            return;
        }
        if (ProfileManager.ProfileExists(name))
        {
            _statusText.text = "\"" + name + "\" already exists. Choose it and press Load.";
            return;
        }

        ProfileManager.CreateProfile(name);
        _nameInput.text = "";
        _statusText.text = "Profile \"" + name + "\" saved and loaded.";
        RefreshUI();
    }

    // PUBLIC: Load button
    public void OnLoadClicked()
    {
        if (_profileDropdown.options.Count == 0)
        {
            _statusText.text = "No saved profiles yet. Create one first.";
            return;
        }

        string name = _profileDropdown.options[_profileDropdown.value].text;
        ProfileManager.LoadProfile(name);
        _statusText.text = "Profile \"" + name + "\" loaded.";
        RefreshUI();
    }

    private void RefreshUI()
    {
        List<string> profiles = ProfileManager.GetProfiles();

        _profileDropdown.ClearOptions();
        _profileDropdown.AddOptions(profiles);

        // Select the active profile in the dropdown, if it's in the list
        int index = profiles.IndexOf(ProfileManager.CurrentProfile);
        if (index >= 0)
            _profileDropdown.value = index;
        _profileDropdown.RefreshShownValue();

        _currentProfileText.text = "Current profile: " + ProfileManager.CurrentProfile;
    }
}
