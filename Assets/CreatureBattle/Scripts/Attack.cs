using UnityEngine;



public abstract class Attack : ScriptableObject
{
    [SerializeField] private string attackName;
    [SerializeField] private eElement attackElement;
    [SerializeField] private int damageAmount;

    public string AttackName => attackName;
    public eElement AttackElement => attackElement;
    public int DamageAmount => damageAmount;
    public abstract void TryAttack(string attackElement, int damageAmount, GameObject target);
}

