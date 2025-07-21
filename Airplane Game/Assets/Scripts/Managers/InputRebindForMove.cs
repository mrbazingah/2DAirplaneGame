using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class InputRebindForMove : MonoBehaviour
{
    [Header("Input Settings")]
    [SerializeField] InputActionAsset inputActions;
    [SerializeField] string actionMapName = "Player";
    [SerializeField] string actionName = "Move";

    [Header("UI Elements - Primary (WASD)")]
    [SerializeField] Button upWButton;
    [SerializeField] TMP_Text upWButtonText;

    [SerializeField] Button downSButton;
    [SerializeField] TMP_Text downSButtonText;

    [SerializeField] Button leftAButton;
    [SerializeField] TMP_Text leftAButtonText;

    [SerializeField] Button rightDButton;
    [SerializeField] TMP_Text rightDButtonText;

    [Header("UI Elements - Secondary (Arrow keys)")]
    [SerializeField] Button upArrowButton;
    [SerializeField] TMP_Text upArrowButtonText;

    [SerializeField] Button downArrowButton;
    [SerializeField] TMP_Text downArrowButtonText;

    [SerializeField] Button leftArrowButton;
    [SerializeField] TMP_Text leftArrowButtonText;

    [SerializeField] Button rightArrowButton;
    [SerializeField] TMP_Text rightArrowButtonText;

    [Header("UI Settings")]
    [SerializeField] string listeningText = "Press any key...";

    private InputAction moveAction;
    private InputActionRebindingExtensions.RebindingOperation currentRebindOperation;

    // Dynamic binding mapping - will be populated at runtime
    private Dictionary<string, int> bindingIndices = new Dictionary<string, int>();

    void Awake()
    {
        if (inputActions == null)
        {
            Debug.LogError("InputActionAsset is null!");
            return;
        }

        var actionMap = inputActions.FindActionMap(actionMapName);
        if (actionMap == null)
        {
            Debug.LogError($"Action map '{actionMapName}' not found!");
            return;
        }

        moveAction = actionMap.FindAction(actionName);
        if (moveAction == null)
        {
            Debug.LogError($"Action '{actionName}' not found in map '{actionMapName}'.");
            return;
        }

        LoadRebinds();
        PopulateBindingIndices();
        UpdateAllButtonLabels();
        SetupButtonListeners();
    }

    void OnEnable()
    {
        if (moveAction != null)
            moveAction.Enable();
    }

    void OnDisable()
    {
        if (currentRebindOperation != null)
        {
            currentRebindOperation.Cancel();
            currentRebindOperation.Dispose();
            currentRebindOperation = null;
        }

        if (moveAction != null)
            moveAction.Disable();
    }

    void PopulateBindingIndices()
    {
        bindingIndices.Clear();

        for (int i = 0; i < moveAction.bindings.Count; i++)
        {
            var binding = moveAction.bindings[i];

            // Skip composite bindings (they have no path)
            if (binding.isComposite)
                continue;

            // Map based on binding names or paths
            if (binding.name == "up" || binding.path.Contains("w"))
                bindingIndices["upW"] = i;
            else if (binding.name == "up" || binding.path.Contains("upArrow"))
                bindingIndices["upArrow"] = i;
            else if (binding.name == "down" || binding.path.Contains("s"))
                bindingIndices["downS"] = i;
            else if (binding.name == "down" || binding.path.Contains("downArrow"))
                bindingIndices["downArrow"] = i;
            else if (binding.name == "left" || binding.path.Contains("a"))
                bindingIndices["leftA"] = i;
            else if (binding.name == "left" || binding.path.Contains("leftArrow"))
                bindingIndices["leftArrow"] = i;
            else if (binding.name == "right" || binding.path.Contains("d"))
                bindingIndices["rightD"] = i;
            else if (binding.name == "right" || binding.path.Contains("rightArrow"))
                bindingIndices["rightArrow"] = i;
        }

        // Debug output to help you verify the mapping
        Debug.Log("Binding indices found:");
        foreach (var kvp in bindingIndices)
        {
            Debug.Log($"{kvp.Key}: {kvp.Value} - {moveAction.bindings[kvp.Value].effectivePath}");
        }
    }

    void SetupButtonListeners()
    {
        if (upWButton != null)
            upWButton.onClick.AddListener(() => StartRebind("upW", upWButton, upWButtonText));
        if (upArrowButton != null)
            upArrowButton.onClick.AddListener(() => StartRebind("upArrow", upArrowButton, upArrowButtonText));
        if (downSButton != null)
            downSButton.onClick.AddListener(() => StartRebind("downS", downSButton, downSButtonText));
        if (downArrowButton != null)
            downArrowButton.onClick.AddListener(() => StartRebind("downArrow", downArrowButton, downArrowButtonText));
        if (leftAButton != null)
            leftAButton.onClick.AddListener(() => StartRebind("leftA", leftAButton, leftAButtonText));
        if (leftArrowButton != null)
            leftArrowButton.onClick.AddListener(() => StartRebind("leftArrow", leftArrowButton, leftArrowButtonText));
        if (rightDButton != null)
            rightDButton.onClick.AddListener(() => StartRebind("rightD", rightDButton, rightDButtonText));
        if (rightArrowButton != null)
            rightArrowButton.onClick.AddListener(() => StartRebind("rightArrow", rightArrowButton, rightArrowButtonText));
    }

    void StartRebind(string bindingKey, Button button, TMP_Text buttonText)
    {
        if (!bindingIndices.ContainsKey(bindingKey))
        {
            Debug.LogError($"Binding key '{bindingKey}' not found in indices.");
            return;
        }

        int bindingIndex = bindingIndices[bindingKey];

        if (bindingIndex >= moveAction.bindings.Count)
        {
            Debug.LogError("Binding index out of range.");
            return;
        }

        // Cancel any existing rebind operation
        if (currentRebindOperation != null)
        {
            currentRebindOperation.Cancel();
            currentRebindOperation.Dispose();
        }

        buttonText.text = listeningText;
        button.interactable = false;

        // Don't disable the entire action, just the specific binding
        currentRebindOperation = moveAction.PerformInteractiveRebinding(bindingIndex)
            .WithCancelingThrough("<Keyboard>/escape")
            .WithControlsExcluding("<Mouse>/leftButton")
            .WithControlsExcluding("<Mouse>/rightButton")
            .WithControlsExcluding("<Mouse>/middleButton")
            .OnComplete(operation =>
            {
                var newBinding = moveAction.bindings[bindingIndex];
                string newPath = newBinding.effectivePath;

                if (IsBindingDuplicate(newPath, bindingIndex))
                {
                    Debug.LogWarning($"Key {newPath} is already bound to another action. Rebind cancelled.");

                    // Remove the duplicate binding
                    moveAction.RemoveBindingOverride(bindingIndex);

                    // Show error message to user (you might want to add a UI element for this)
                    buttonText.text = "Duplicate!";
                    StartCoroutine(ResetButtonTextAfterDelay(buttonText, bindingIndex, 1f));
                }
                else
                {
                    SaveRebinds();
                    UpdateButtonLabel(bindingIndex, buttonText);
                }

                CleanupRebindOperation(operation);
                button.interactable = true;
            })
            .OnCancel(operation =>
            {
                CleanupRebindOperation(operation);
                UpdateButtonLabel(bindingIndex, buttonText);
                button.interactable = true;
            })
            .Start();
    }

    void CleanupRebindOperation(InputActionRebindingExtensions.RebindingOperation operation)
    {
        if (operation != null)
        {
            operation.Dispose();
            if (currentRebindOperation == operation)
                currentRebindOperation = null;
        }
    }

    System.Collections.IEnumerator ResetButtonTextAfterDelay(TMP_Text buttonText, int bindingIndex, float delay)
    {
        yield return new WaitForSeconds(delay);
        UpdateButtonLabel(bindingIndex, buttonText);
    }

    bool IsBindingDuplicate(string newBindingPath, int currentBindingIndex)
    {
        if (string.IsNullOrEmpty(newBindingPath))
            return false;

        // Check all bindings in the current action
        for (int i = 0; i < moveAction.bindings.Count; i++)
        {
            if (i == currentBindingIndex)
                continue;

            var binding = moveAction.bindings[i];
            if (binding.isComposite)
                continue;

            string existingPath = binding.effectivePath;

            // Normalize paths for comparison
            if (NormalizeBindingPath(existingPath) == NormalizeBindingPath(newBindingPath))
            {
                return true;
            }
        }

        // Also check other actions in the same action map for conflicts
        var actionMap = inputActions.FindActionMap(actionMapName);
        foreach (var action in actionMap.actions)
        {
            if (action == moveAction)
                continue;

            for (int i = 0; i < action.bindings.Count; i++)
            {
                var binding = action.bindings[i];
                if (binding.isComposite)
                    continue;

                string existingPath = binding.effectivePath;

                if (NormalizeBindingPath(existingPath) == NormalizeBindingPath(newBindingPath))
                {
                    Debug.LogWarning($"Binding conflicts with {action.name} action");
                    return true;
                }
            }
        }

        return false;
    }

    string NormalizeBindingPath(string path)
    {
        if (string.IsNullOrEmpty(path))
            return string.Empty;

        // Remove device prefixes and normalize
        return path.Replace("<Keyboard>/", "").Replace("<Mouse>/", "").ToLower();
    }

    void UpdateAllButtonLabels()
    {
        foreach (var kvp in bindingIndices)
        {
            TMP_Text textComponent = GetTextComponentForKey(kvp.Key);
            if (textComponent != null)
                UpdateButtonLabel(kvp.Value, textComponent);
        }
    }

    TMP_Text GetTextComponentForKey(string key)
    {
        return key switch
        {
            "upW" => upWButtonText,
            "upArrow" => upArrowButtonText,
            "downS" => downSButtonText,
            "downArrow" => downArrowButtonText,
            "leftA" => leftAButtonText,
            "leftArrow" => leftArrowButtonText,
            "rightD" => rightDButtonText,
            "rightArrow" => rightArrowButtonText,
            _ => null
        };
    }

    void UpdateButtonLabel(int bindingIndex, TMP_Text buttonText)
    {
        if (bindingIndex >= moveAction.bindings.Count)
        {
            buttonText.text = "N/A";
            return;
        }

        string effectivePath = moveAction.bindings[bindingIndex].effectivePath;
        string readableName = InputControlPath.ToHumanReadableString(
            effectivePath,
            InputControlPath.HumanReadableStringOptions.OmitDevice);

        buttonText.text = string.IsNullOrEmpty(readableName) ? "Unbound" : readableName;
    }

    void SaveRebinds()
    {
        string rebindsJson = inputActions.SaveBindingOverridesAsJson();
        PlayerPrefs.SetString("move_rebinds", rebindsJson);
        PlayerPrefs.Save();
    }

    void LoadRebinds()
    {
        if (PlayerPrefs.HasKey("move_rebinds"))
        {
            string rebindsJson = PlayerPrefs.GetString("move_rebinds");
            inputActions.LoadBindingOverridesFromJson(rebindsJson);
        }
    }

    public void ResetBinding(string bindingKey)
    {
        if (!bindingIndices.ContainsKey(bindingKey))
        {
            Debug.LogError($"Binding key '{bindingKey}' not found.");
            return;
        }

        int bindingIndex = bindingIndices[bindingKey];
        moveAction.RemoveBindingOverride(bindingIndex);
        SaveRebinds();

        TMP_Text textComponent = GetTextComponentForKey(bindingKey);
        if (textComponent != null)
            UpdateButtonLabel(bindingIndex, textComponent);
    }

    public void ResetAllBindings()
    {
        moveAction.RemoveAllBindingOverrides();
        SaveRebinds();
        UpdateAllButtonLabels();
    }
}