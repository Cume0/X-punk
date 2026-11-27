using System.Collections;
using UnityEngine;

public abstract  class BaseAction : MonoBehaviour
{
    public abstract bool IsValidTarget(Pawn attacker);
    public abstract bool IsValidTarget(Pawn attacker, Pawn target);
    public abstract IEnumerator Execute(Pawn attacker, System.Action onComplete);
    public abstract IEnumerator Execute(Pawn attacker, Pawn target, System.Action onComplete);
}
