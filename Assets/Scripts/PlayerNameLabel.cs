using UnityEngine;
using TMPro;

// Put this on a TextMeshPro text in any scene (e.g. ChooseGame) to show who is playing.
[RequireComponent(typeof(TMP_Text))]
public class PlayerNameLabel : MonoBehaviour
{
    [SerializeField] private string _prefix = "Player: ";

    private void Start()
    {
        GetComponent<TMP_Text>().text = _prefix + ProfileManager.CurrentProfile;
    }
}
