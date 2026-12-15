using UnityEngine;

public class EnemyController : MonoBehaviour
{

    [SerializeField] private EnemyType[] enemyType;
    [SerializeField] private BattleManager battleManager;
    [SerializeField] private ElementType ownElement;

    [SerializeField] private float health = 50;
    [SerializeField] private float maxHealth = 50;
    [SerializeField] private Attack enemyAttack;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TakeDamage(Attack attack)
    {
        if (attack == null) { return; }
        ElementType element = attack.AttackElement;
        float damage = attack.DamageAmount;
        switch (element)
        {
            case ElementType.Fire:
                if (ownElement == ElementType.Fire)
                {
                    damage *= -1;
                }
                if (ownElement == ElementType.Water)
                {
                    damage *= 0f;
                }
                if (ownElement == ElementType.Wind)
                {
                    damage *= 2;
                }
                break;
            case ElementType.Water:
                if (ownElement == ElementType.Fire)
                {
                    damage *= 2;
                }
                if (ownElement == ElementType.Water)
                {
                    damage *= 0f;
                }
                if (ownElement == ElementType.Earth)
                {
                    damage *= 2;
                }
                break;
            case ElementType.Earth:
                break;
            case ElementType.Wind:
                break;

                
        }
        health -= damage;
    }
}
