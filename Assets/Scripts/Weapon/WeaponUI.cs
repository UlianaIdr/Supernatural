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

    private void OnEnable() => RefreshWeaponUI(true);

    private void Update() => RefreshWeaponUI(false);

    private void RefreshWeaponUI(bool force)
    {
        if (weaponController == null)
            return;

        var weapon = weaponController.CurrentWeapon;
        if ((!force && lastWeapon == weapon) || weaponText == null)
            return;

        lastWeapon = weapon;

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