using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class InputRebind : MonoBehaviour
{
    [SerializeField] InputActionAsset inputActions;
    [SerializeField] string actionMapName = "Player";
    [SerializeField] string actionName = "Reload";
    [SerializeField] string listeningText = "Press any key...";
    [SerializeField] Button rebindButton;
    [SerializeField] TMP_Text rebindButtonText; 

    InputAction reloadAction;

    private void Awake()
    {
        reloadAction = inputActions.FindActionMap(actionMapName).FindAction(actionName);
        reloadAction.Enable();

        LoadRebinds();
        UpdateButtonLabel();

        rebindButton.onClick.AddListener(StartRebind);
    }

    void StartRebind()
    {
        rebindButtonText.text = listeningText;

        reloadAction.Disable();

        reloadAction.PerformInteractiveRebinding()
            .WithCancelingThrough("<Keyboard>/escape") 
            .OnComplete(operation =>
            {
                operation.Dispose();
                reloadAction.Enable();
                SaveRebinds();
                UpdateButtonLabel();
            })
            .Start();
    }

    void UpdateButtonLabel()
    {
        string keyName = InputControlPath.ToHumanReadableString(
            reloadAction.bindings[0].effectivePath,
            InputControlPath.HumanReadableStringOptions.OmitDevice);
        rebindButtonText.text = keyName;
    }

    void SaveRebinds()
    {
        string rebindsJson = inputActions.SaveBindingOverridesAsJson();
        PlayerPrefs.SetString("keybinds", rebindsJson);
    }

    void LoadRebinds()
    {
        if (PlayerPrefs.HasKey("keybinds"))
        {
            string rebindsJson = PlayerPrefs.GetString("keybinds");
            inputActions.LoadBindingOverridesFromJson(rebindsJson);
        }
    }

    public void ResetBinding()
    {
        reloadAction.RemoveAllBindingOverrides();
        SaveRebinds();
        UpdateButtonLabel();
    }
}

