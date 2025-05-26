using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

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

    // Binding indexes for WASD and Arrow keys in the Move action bindings
    private readonly int bindingIndexUpW = 1;
    private readonly int bindingIndexUpArrow = 2;
    private readonly int bindingIndexDownS = 3;
    private readonly int bindingIndexDownArrow = 4;
    private readonly int bindingIndexLeftA = 5;
    private readonly int bindingIndexLeftArrow = 6;
    private readonly int bindingIndexRightD = 7;
    private readonly int bindingIndexRightArrow = 8;

    void Awake()
    {
        moveAction = inputActions.FindActionMap(actionMapName).FindAction(actionName);

        if (moveAction == null)
        {
            Debug.LogError($"Action '{actionName}' not found in map '{actionMapName}'.");
            return;
        }

        moveAction.Enable();

        LoadRebinds();
        UpdateAllButtonLabels();

        upWButton.onClick.AddListener(() => StartRebind(bindingIndexUpW, upWButton, upWButtonText));
        upArrowButton.onClick.AddListener(() => StartRebind(bindingIndexUpArrow, upArrowButton, upArrowButtonText));
        downSButton.onClick.AddListener(() => StartRebind(bindingIndexDownS, downSButton, downSButtonText));
        downArrowButton.onClick.AddListener(() => StartRebind(bindingIndexDownArrow, downArrowButton, downArrowButtonText));
        leftAButton.onClick.AddListener(() => StartRebind(bindingIndexLeftA, leftAButton, leftAButtonText));
        leftArrowButton.onClick.AddListener(() => StartRebind(bindingIndexLeftArrow, leftArrowButton, leftArrowButtonText));
        rightDButton.onClick.AddListener(() => StartRebind(bindingIndexRightD, rightDButton, rightDButtonText));
        rightArrowButton.onClick.AddListener(() => StartRebind(bindingIndexRightArrow, rightArrowButton, rightArrowButtonText));
    }

    void StartRebind(int bindingIndex, Button button, TMP_Text buttonText)
    {
        if (bindingIndex >= moveAction.bindings.Count)
        {
            Debug.LogError("Binding index out of range.");
            return;
        }

        buttonText.text = listeningText;
        button.interactable = false;

        moveAction.Disable();

        moveAction.PerformInteractiveRebinding(bindingIndex)
            .WithCancelingThrough("<Keyboard>/escape")
            .WithControlsExcluding("<Mouse>/leftButton")
            .OnComplete(operation =>
            {
                // Check for duplicate bindings here
                var newPath = moveAction.bindings[bindingIndex].overridePath;
                if (string.IsNullOrEmpty(newPath))
                    newPath = moveAction.bindings[bindingIndex].path;

                if (IsBindingDuplicate(newPath, moveAction, bindingIndex))
                {
                    Debug.LogWarning($"Key {newPath} is already bound to another action. Rebind cancelled.");

                    // Remove this override because of duplicate
                    moveAction.RemoveBindingOverride(bindingIndex);

                    UpdateButtonLabel(bindingIndex, buttonText);
                }
                else
                {
                    SaveRebinds();
                    UpdateButtonLabel(bindingIndex, buttonText);
                }

                operation.Dispose();
                moveAction.Enable();
                button.interactable = true;
            })
            .OnCancel(operation =>
            {
                operation.Dispose();
                moveAction.Enable();
                UpdateButtonLabel(bindingIndex, buttonText);
                button.interactable = true;
            })
            .Start();
    }

    bool IsBindingDuplicate(string newBindingPath, InputAction currentAction, int currentBindingIndex)
    {
        // Check all bindings in the whole InputActionAsset
        foreach (var map in inputActions.actionMaps)
        {
            foreach (var action in map.actions)
            {
                for (int i = 0; i < action.bindings.Count; i++)
                {
                    // Skip the binding we are rebinding now
                    if (action == currentAction && i == currentBindingIndex)
                        continue;

                    string effectivePath = action.bindings[i].effectivePath;

                    // Compare paths exactly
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

    void UpdateAllButtonLabels()
    {
        UpdateButtonLabel(bindingIndexUpW, upWButtonText);
        UpdateButtonLabel(bindingIndexUpArrow, upArrowButtonText);
        UpdateButtonLabel(bindingIndexDownS, downSButtonText);
        UpdateButtonLabel(bindingIndexDownArrow, downArrowButtonText);
        UpdateButtonLabel(bindingIndexLeftA, leftAButtonText);
        UpdateButtonLabel(bindingIndexLeftArrow, leftArrowButtonText);
        UpdateButtonLabel(bindingIndexRightD, rightDButtonText);
        UpdateButtonLabel(bindingIndexRightArrow, rightArrowButtonText);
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
    }

    void LoadRebinds()
    {
        if (PlayerPrefs.HasKey("move_rebinds"))
        {
            string rebindsJson = PlayerPrefs.GetString("move_rebinds");
            inputActions.LoadBindingOverridesFromJson(rebindsJson);
        }
    }

    public void ResetBinding(int bindingIndex, TMP_Text buttonText)
    {
        if (bindingIndex >= moveAction.bindings.Count)
        {
            Debug.LogError("Binding index out of range.");
            return;
        }

        moveAction.RemoveBindingOverride(bindingIndex);
        SaveRebinds();
        UpdateButtonLabel(bindingIndex, buttonText);
    }
}
