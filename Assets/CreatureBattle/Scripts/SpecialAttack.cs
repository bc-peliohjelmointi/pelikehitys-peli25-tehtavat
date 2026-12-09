using UnityEngine;
[CreateAssetMenu(menuName = "MonsterGame/Special Attack")]
public class SpecialAttack : BasicAttack
{
    [SerializeField] private int mpCost;

  

    public override void TryAttack(string attackElement, int damageAmount, GameObject target)
    {

    }
}
