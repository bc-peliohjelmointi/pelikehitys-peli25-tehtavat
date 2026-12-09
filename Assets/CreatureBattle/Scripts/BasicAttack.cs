using UnityEngine;
[CreateAssetMenu(menuName = "MonsterGame/Basic Attack")]
public class BasicAttack : Attack
{
    [SerializeField] private string attackElement;
    [SerializeField] private int damageAmount;

    public override void TryAttack(string attackElement, int damageAmount, GameObject target)
    {

    }

}
