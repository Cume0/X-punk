
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class CharacterWeaponIK : MonoBehaviour
{
    [SerializeField] private TwoBoneIKConstraint leftArmIK;
    [SerializeField] private TwoBoneIKConstraint rightArmIK;
    
    public void SetWeaponGrips(Transform leftGrip, Transform rightGrip, RigBuilder rigBuilder)
    {
        var leftData = leftArmIK.data;
        leftData.target = leftGrip;
        leftArmIK.data = leftData;

        var rightData = rightArmIK.data;
        rightData.target = rightGrip;
        rightArmIK.data = rightData;

        leftArmIK.weight = 1f;
        rightArmIK.weight = 1f;

        rigBuilder.Build();
    }

}
