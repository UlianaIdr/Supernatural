using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponSwitcher : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WeaponController weaponController;
    [SerializeField] private PlayerHealth playerHealth;

    [Header("Input Actions")]
    [SerializeField] private InputActionReference nextWeaponAction;
    [SerializeField] private InputActionReference previousWeaponAction;

    [Header("Standalone Testing")]
    [SerializeField] private bool autoConfigureTestLevel;
    [SerializeField] private LevelDefinition testLevel;

    [Header("Current Level Settings")]
    [SerializeField] private int currentLevel;
    [SerializeField] private bool allowWeaponSwitching;
    [SerializeField] private bool gameplayEnabled;

    [Header("Available Weapons")]
    [SerializeField] private List<WeaponDefinition> availableWeapons = new();

    [Header("Debug")]
    [SerializeField] private int currentWeaponIndex = -1;
    [SerializeField] private bool showDebugLogs;

    private InputAction rightA;
    private InputAction rightB;

    public int CurrentLevel => currentLevel;
    public bool AllowWeaponSwitching => allowWeaponSwitching;
    public bool GameplayEnabled => gameplayEnabled;
    public int AvailableWeaponCount => availableWeapons.Count;
    public LevelDefinition CurrentDefinition { get; private set; }

    public event Action<WeaponDefinition> OnWeaponSwitched;
    public event Action<int> OnWeaponAvailabilityChanged;

    private bool CanSwitch => gameplayEnabled && allowWeaponSwitching &&
        availableWeapons.Count > 1 && weaponController != null &&
        (playerHealth == null || !playerHealth.IsDead);

    private void Awake()
    {
        if (weaponController == null)
            weaponController = GetComponent<WeaponController>();
        if (playerHealth == null)
            playerHealth = FindFirstObjectByType<PlayerHealth>();

        ResetWeapons();
    }

    private void OnEnable()
    {
        // Keep both directions independent of the menu and locomotion action maps.
        rightA ??= new InputAction("CycleForward", InputActionType.Button,
            "<XRController>{RightHand}/primaryButton");
        rightB ??= new InputAction("CycleBackward", InputActionType.Button,
            "<XRController>{RightHand}/secondaryButton");
        rightA.Enable();
        rightB.Enable();
    }

    private void OnDisable()
    {
        rightA?.Disable();
        rightB?.Disable();
    }

    private void OnDestroy()
    {
        rightA?.Dispose();
        rightB?.Dispose();
    }

    private void Start()
    {
        if (autoConfigureTestLevel && testLevel != null)
            ConfigureLevel(testLevel);
    }

    private void Update()
    {
        if (!CanSwitch)
            return;

        bool forward = Pressed(rightA, nextWeaponAction);
        bool backward = Pressed(rightB, previousWeaponAction);
        if (forward != backward)
            Cycle(forward ? 1 : -1);
    }

    private static bool Pressed(InputAction button, InputActionReference fallback)
    {
        if (button.controls.Count > 0)
            return button.WasPressedThisFrame();

        var action = fallback != null ? fallback.action : null;
        return action != null && action.enabled && action.WasPressedThisFrame();
    }

    public void ConfigureLevel(LevelDefinition definition)
    {
        ResetWeapons();
        CurrentDefinition = definition;
        if (definition == null)
        {
            Debug.LogError("WeaponSwitcher: level definition is missing.", this);
            return;
        }

        currentLevel = definition.levelNumber;
        if (definition.availableWeapons != null)
        {
            foreach (var weapon in definition.availableWeapons)
            {
                if (weapon != null && weapon.weaponPrefab != null && !availableWeapons.Contains(weapon))
                    availableWeapons.Add(weapon);
            }
        }

        if (availableWeapons.Count == 0)
        {
            Debug.LogError($"WeaponSwitcher: no valid weapons for level {currentLevel}.", this);
            return;
        }

        allowWeaponSwitching = definition.allowWeaponSwitching && availableWeapons.Count > 1;
        int index = availableWeapons.IndexOf(definition.startingWeapon);
        if (index < 0)
        {
            Debug.LogWarning("WeaponSwitcher: starting weapon is not available. Using the first weapon.", this);
            index = 0;
        }

        EquipWeaponByIndex(index);
        gameplayEnabled = true;
        OnWeaponAvailabilityChanged?.Invoke(availableWeapons.Count);
        if (showDebugLogs)
            Debug.Log($"WeaponSwitcher: level {currentLevel} | Available weapons: {availableWeapons.Count} | " +
                      $"Switching: {allowWeaponSwitching}");
    }

    public void SelectNextWeapon()
    {
        if (CanSwitch)
            Cycle(1);
    }

    public void SelectPreviousWeapon()
    {
        if (CanSwitch)
            Cycle(-1);
    }

    private void Cycle(int step)
    {
        // The controller can also equip a weapon directly.
        int index = Mathf.Max(0, availableWeapons.IndexOf(weaponController.CurrentWeapon));
        int count = availableWeapons.Count;
        EquipWeaponByIndex((index + step + count) % count);
    }

    public void SelectWeapon(WeaponDefinition weapon)
    {
        if (CanSwitch && weapon != null)
            EquipWeaponByIndex(availableWeapons.IndexOf(weapon));
    }

    private void EquipWeaponByIndex(int index)
    {
        if (weaponController == null)
        {
            Debug.LogError("WeaponSwitcher: WeaponController is missing.", this);
            return;
        }

        if (index < 0 || index >= availableWeapons.Count)
            return;

        var weapon = availableWeapons[index];
        if (weapon == null || weapon.weaponPrefab == null)
            return;

        currentWeaponIndex = index;
        if (weaponController.CurrentWeapon != weapon)
            weaponController.EquipWeapon(weapon);

        OnWeaponSwitched?.Invoke(weapon);
        if (showDebugLogs)
            Debug.Log($"Weapon equipped: {weapon.weaponName}");
    }

    public bool IsWeaponAvailable(WeaponDefinition weapon) =>
        weapon != null && availableWeapons.Contains(weapon);

    public void SetGameplayEnabled(bool value)
    {
        gameplayEnabled = value;
        if (showDebugLogs)
            Debug.Log($"Weapon switching enabled: {value}");
    }

    private void ResetWeapons()
    {
        gameplayEnabled = false;
        allowWeaponSwitching = false;
        currentWeaponIndex = -1;
        availableWeapons.Clear();
    }

    public void ClearAvailableWeapons()
    {
        ResetWeapons();
        currentLevel = 0;
        CurrentDefinition = null;
        OnWeaponAvailabilityChanged?.Invoke(0);
    }
}
