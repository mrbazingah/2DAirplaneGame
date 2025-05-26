using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class InputRebind : MonoBehaviour
{
    [Header("Input Settings")]
    [SerializeField] InputActionAsset inputActions;
    [SerializeField] string actionMapName = "Player";
    [SerializeField] string actionName = "Reload";
    [SerializeField] int bindingIndex = 0; // 0 = primary, 1 = secondary

    [Header("UI Elements")]
    [SerializeField] string listeningText = "Press any key...";
    [SerializeField] Button rebindButton;
    [SerializeField] TMP_Text rebindButtonText;

    private InputAction actionToRebind;

    void Awake()
    {
        actionToRebind = inputActions.FindActionMap(actionMapName).FindAction(actionName);

        if (actionToRebind == null)
        {
            Debug.LogError($"Action '{actionName}' not found in map '{actionMapName}'.");
            return;
        }

        actionToRebind.Enable();

        LoadRebinds();
        UpdateButtonLabel();

        rebindButton.onClick.AddListener(StartRebind);
    }

    void StartRebind()
    {
        if (bindingIndex >= actionToRebind.bindings.Count)
        {
            Debug.LogError("Binding index out of range.");
            return;
        }

        rebindButtonText.text = listeningText;

        rebindButton.interactable = false;

        if (UnityEngine.EventSystems.EventSystem.current != null)
            UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(null);

        actionToRebind.Disable();

        actionToRebind.PerformInteractiveRebinding(bindingIndex)
            .WithCancelingThrough("<Keyboard>/escape")
            .OnComplete(operation =>
            {
                var newPath = actionToRebind.bindings[bindingIndex].overridePath;
                if (string.IsNullOrEmpty(newPath))
                    newPath = actionToRebind.bindings[bindingIndex].path;

                if (IsBindingDuplicate(newPath, actionToRebind, bindingIndex))
                {
                    Debug.LogWarning($"Key {newPath} is already bound to another action. Rebind cancelled.");

                    actionToRebind.RemoveBindingOverride(bindingIndex);

                    UpdateButtonLabel();
                }
                else
                {
                    SaveRebinds();
                    UpdateButtonLabel();
                }

                operation.Dispose();
                actionToRebind.Enable();
                rebindButton.interactable = true;
            })
            .Start();
    }

    bool IsBindingDuplicate(string newBindingPath, InputAction currentAction, int currentBindingIndex)
    {
        foreach (var map in inputActions.actionMaps)
        {
            foreach (var action in map.actions)
            {
                for (int i = 0; i < action.bindings.Count; i++)
                {
                    if (action == currentAction && i == currentBindingIndex)
                        continue;

                    string effectivePath = action.bindings[i].effectivePath;

                    if (!string.IsNullOrEmpty(effectivePath) &&
                        effectivePath == newBindingPath)
                    {
                        return true;
                    }
                }
            }
        }
        return false;
    }

    void UpdateButtonLabel()
    {
        if (bindingIndex >= actionToRebind.bindings.Count)
        {
            rebindButtonText.text = "N/A";
            return;
        }

        string effectivePath = actionToRebind.bindings[bindingIndex].effectivePath;
        string readableName = InputControlPath.ToHumanReadableString(
            effectivePath,
            InputControlPath.HumanReadableStringOptions.OmitDevice);

        rebindButtonText.text = string.IsNullOrEmpty(readableName) ? "Unbound" : readableName;
    }

    void SaveRebinds()
    {
        string rebindsJson = inputActions.SaveBindingOverridesAsJson();
        PlayerPrefs.SetString("rebinds", rebindsJson);
    }

    void LoadRebinds()
    {
        if (PlayerPrefs.HasKey("rebinds"))
        {
            string rebindsJson = PlayerPrefs.GetString("rebinds");
            inputActions.LoadBindingOverridesFromJson(rebindsJson);
        }
    }
}
