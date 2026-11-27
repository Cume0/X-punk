using UnityEngine;
using UnityEngine.Animations.Rigging;

public class WeaponSocket : MonoBehaviour
{
    public void Initialize(WeaponInfo weaponInfo, Pawn owner)
    {
        GameObject spawnedWeapon = Instantiate(weaponInfo.weaponPrefab, transform);

        spawnedWeapon.transform.localPosition = Vector3.zero;
        spawnedWeapon.transform.localRotation = Quaternion.identity;

        RangedWeapon spawnedWeaponScript = spawnedWeapon.GetComponent<RangedWeapon>();

        spawnedWeaponScript.Initialize(weaponInfo, owner);
        
        CharacterWeaponIK characterWeaponIK = owner.GetComponentInChildren<CharacterWeaponIK>();
        if (characterWeaponIK == null)
        {
            print("CharacterWeaponIK component not found on the owner.");
            return;
        }

        characterWeaponIK.SetWeaponGrips(spawnedWeaponScript.leftGripTransform, spawnedWeaponScript.rightGripTransform, owner.rigBuilder);
    }
}