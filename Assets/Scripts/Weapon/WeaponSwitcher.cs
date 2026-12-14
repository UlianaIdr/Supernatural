using UnityEngine;
using UnityEngine.InputSystem;
using System;
using System.Collections.Generic;

public class WeaponSwitcher : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WeaponController weaponController;
    [SerializeField] private PlayerHealth playerHealth;

    [Header("Input Actions")]
    [SerializeField] private InputActionReference nextWeaponAction;
    [SerializeField] private InputActionReference previousWeaponAction;

    [Header("Standalone Testing")]
    [SerializeField] private bool autoConfigureTestLevel = false;
    [SerializeField] private LevelDefinition testLevel;

    [Header("Current Level Settings")]
    [SerializeField] private int currentLevel;
    [SerializeField] private bool allowWeaponSwitching;
    [SerializeField] private bool gameplayEnabled;

    [Header("Available Weapons")]
    [SerializeField]
    private List<WeaponDefinition> availableWeapons = new();

    [Header("Debug")]
    [SerializeField] private int currentWeaponIndex = -1;
    [SerializeField] private bool showDebugLogs = false;

    private LevelDefinition currentDefinition;

    public int CurrentLevel => currentLevel;

    public bool AllowWeaponSwitching =>
        allowWeaponSwitching;

    public bool GameplayEnabled =>
        gameplayEnabled;

    public int AvailableWeaponCount =>
        availableWeapons.Count;

    public LevelDefinition CurrentDefinition =>
        currentDefinition;

    public event Action<WeaponDefinition>
        OnWeaponSwitched;

    public event Action<int>
        OnWeaponAvailabilityChanged;

    private void Awake()
    {
        if (weaponController == null)
        {
            weaponController =
                GetComponent<WeaponController>();
        }

        if (playerHealth == null)
        {
            playerHealth =
                FindFirstObjectByType<PlayerHealth>();
        }

        availableWeapons.Clear();

        currentWeaponIndex = -1;
        allowWeaponSwitching = false;
        gameplayEnabled = false;
    }

    // Own these actions so menu and locomotion maps cannot disable just one direction.
    private InputAction rightA;
    private InputAction rightB;

    private void OnEnable()
    {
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
        if (autoConfigureTestLevel &&
            testLevel != null)
        {
            ConfigureLevel(testLevel);
        }
    }

    private void Update()
    {
        if (!gameplayEnabled)
            return;

        if (playerHealth != null &&
            playerHealth.IsDead)
        {
            return;
        }

        if (!allowWeaponSwitching ||
            availableWeapons.Count <= 1)
        {
            return;
        }

        bool forward = Pressed(rightA, nextWeaponAction);
        bool backward = Pressed(rightB, previousWeaponAction);

        if (forward == backward)
            return;

        if (forward)
            SelectNextWeapon();
        else
            SelectPreviousWeapon();
    }

    private static bool Pressed(InputAction button, InputActionReference fallback)
    {
        if (button.controls.Count > 0)
            return button.WasPressedThisFrame();

        var action = fallback != null ? fallback.action : null;
        return action != null && action.enabled && action.WasPressedThisFrame();
    }

    public void ConfigureLevel(
        LevelDefinition definition)
    {
        gameplayEnabled = false;

        currentDefinition = definition;

        availableWeapons.Clear();

        currentWeaponIndex = -1;
        allowWeaponSwitching = false;

        if (definition == null)
        {
            Debug.LogError(
                "WeaponSwitcher: level definition is missing.",
                this
            );

            return;
        }

        currentLevel = definition.levelNumber;

        if (definition.availableWeapons != null)
        {
            foreach (WeaponDefinition weapon in
                     definition.availableWeapons)
            {
                if (weapon == null ||
                    weapon.weaponPrefab == null)
                {
                    continue;
                }

                if (!availableWeapons.Contains(weapon))
                {
                    availableWeapons.Add(weapon);
                }
            }
        }

        if (availableWeapons.Count == 0)
        {
            Debug.LogError(
                $"WeaponSwitcher: no valid weapons " +
                $"for level {currentLevel}.",
                this
            );

            return;
        }

        allowWeaponSwitching =
            definition.allowWeaponSwitching &&
            availableWeapons.Count > 1;

        int startingIndex = availableWeapons.IndexOf(
            definition.startingWeapon
        );

        if (startingIndex < 0)
        {
            startingIndex = 0;

            Debug.LogWarning(
                "WeaponSwitcher: starting weapon is " +
                "not available. Using the first weapon.",
                this
            );
        }

        EquipWeaponByIndex(startingIndex);

        gameplayEnabled = true;

        OnWeaponAvailabilityChanged?.Invoke(
            availableWeapons.Count
        );

        if (showDebugLogs)
        {
            Debug.Log(
                $"WeaponSwitcher: level {currentLevel} | " +
                $"Available weapons: {availableWeapons.Count} | " +
                $"Switching: {allowWeaponSwitching}"
            );
        }
    }

    public void SelectNextWeapon()
    {
        if (!CanSwitchWeapon())
            return;

        SynchronizeCurrentWeaponIndex();

        int nextIndex =
            (currentWeaponIndex + 1) %
            availableWeapons.Count;

        EquipWeaponByIndex(nextIndex);
    }

    public void SelectPreviousWeapon()
    {
        if (!CanSwitchWeapon())
            return;

        SynchronizeCurrentWeaponIndex();

        int previousIndex =
            (currentWeaponIndex - 1 +
             availableWeapons.Count) %
            availableWeapons.Count;

        EquipWeaponByIndex(previousIndex);
    }

    public void SelectWeapon(
        WeaponDefinition weapon)
    {
        if (!CanSwitchWeapon())
            return;

        if (weapon == null)
            return;

        int index = availableWeapons.IndexOf(weapon);

        if (index < 0)
            return;

        EquipWeaponByIndex(index);
    }

    private bool CanSwitchWeapon()
    {
        if (!gameplayEnabled ||
            !allowWeaponSwitching ||
            availableWeapons.Count <= 1 ||
            weaponController == null)
        {
            return false;
        }

        if (playerHealth != null &&
            playerHealth.IsDead)
        {
            return false;
        }

        return true;
    }

    private void SynchronizeCurrentWeaponIndex()
    {
        if (weaponController == null)
            return;

        int index = availableWeapons.IndexOf(
            weaponController.CurrentWeapon
        );

        currentWeaponIndex = index >= 0
            ? index
            : 0;
    }

    private void EquipWeaponByIndex(int index)
    {
        if (weaponController == null)
        {
            Debug.LogError(
                "WeaponSwitcher: WeaponController is missing.",
                this
            );

            return;
        }

        if (index < 0 ||
            index >= availableWeapons.Count)
        {
            return;
        }

        WeaponDefinition weapon =
            availableWeapons[index];

        if (weapon == null ||
            weapon.weaponPrefab == null)
        {
            return;
        }

        currentWeaponIndex = index;

        if (weaponController.CurrentWeapon != weapon)
        {
            weaponController.EquipWeapon(weapon);
        }

        OnWeaponSwitched?.Invoke(weapon);

        if (showDebugLogs)
        {
            Debug.Log(
                $"Weapon equipped: {weapon.weaponName}"
            );
        }
    }

    public bool IsWeaponAvailable(
        WeaponDefinition weapon)
    {
        return weapon != null &&
               availableWeapons.Contains(weapon);
    }

    public void SetGameplayEnabled(bool value)
    {
        gameplayEnabled = value;

        if (showDebugLogs)
        {
            Debug.Log(
                $"Weapon switching enabled: {value}"
            );
        }
    }

    public void ClearAvailableWeapons()
    {
        gameplayEnabled = false;
        allowWeaponSwitching = false;

        currentWeaponIndex = -1;
        currentLevel = 0;

        currentDefinition = null;

        availableWeapons.Clear();

        OnWeaponAvailabilityChanged?.Invoke(0);
    }
}