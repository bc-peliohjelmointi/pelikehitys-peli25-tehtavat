using UnityEngine;



public abstract class Attack : ScriptableObject
{

    public abstract void TryAttack(string attackElement, int damageAmount, GameObject target);
}

