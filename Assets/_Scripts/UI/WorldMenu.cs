using UnityEngine;
using UnityEngine.InputSystem;

public class WorldMenu : Singleton<WorldMenu>
{
    [Header("UI Elements")]
    [SerializeField] private GameObject menuRoot;

    [Header("Other References")]
    [SerializeField] private Transform canvasRoot;
    [SerializeField] private Transform body;

    public bool InMenu { get; set; }
    private InputAction action;

    protected override void Awake()
    {
        base.Awake();
        action = InputSystem.actions.FindAction("Menu");
    }

    private void OnEnable() => action.performed += OnMenuPerformed;
    private void OnDisable() => action.performed -= OnMenuPerformed;

    private void OnMenuPerformed(InputAction.CallbackContext context)
    {
        if (!enabled) return;
        if (context.ReadValue<float>() < 0.5f)
            return;
        if (InMenu)
            CloseMenu();
        else
            OpenMenu();
    }

    public void OpenMenu()
    {
        if (!enabled) return;
        GazeSlowdown.Instance.ActivateSlowdown();
        // Rotate Canvas to face the player
        Vector3 euler = canvasRoot.rotation.eulerAngles;
        euler.y = body.eulerAngles.y;
        canvasRoot.eulerAngles = euler;
        
        menuRoot.SetActive(true);
        InMenu = true;
    }

    public void CloseMenu()
    {
        if (!enabled) return;
        menuRoot.SetActive(false);
        InMenu = false;
        GazeSlowdown.Instance.ResetSlowdown();
    }

    public void CloseApplication() => Application.Quit();


}
