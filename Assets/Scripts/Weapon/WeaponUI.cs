using UnityEngine;
using TMPro;

public class WeaponUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WeaponController weaponController;
    [SerializeField] private TMP_Text weaponText;

    [Header("Display Settings")]
    [SerializeField] private bool useUppercase = true;

    private WeaponDefinition lastWeapon;

    private void OnEnable()
    {
        RefreshWeaponUI();
    }

    private void Update()
    {
        if (weaponController == null)
            return;

        if (lastWeapon != weaponController.CurrentWeapon)
        {
            RefreshWeaponUI();
        }
    }

    private void RefreshWeaponUI()
    {
        if (weaponController == null || weaponText == null)
            return;

        lastWeapon = weaponController.CurrentWeapon;

        if (lastWeapon == null)
        {
            weaponText.text = "NO WEAPON";
            return;
        }

        string weaponName = lastWeapon.weaponName;

        weaponText.text = useUppercase
            ? weaponName.ToUpperInvariant()
            : weaponName;
    }
}