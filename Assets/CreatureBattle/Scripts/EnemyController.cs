using UnityEngine;

public class EnemyController : MonoBehaviour
{

    [SerializeField] private EnemyType[] enemyType;
    [SerializeField] private BattleManager battleManager;
    [SerializeField] private ElementType ownElement;

    [SerializeField] private float health = 50;
    [SerializeField] private float maxHealth = 50;
    [SerializeField] private Attack enemyAttack;
    public Attack EnemyAttack
    {
        get { return enemyAttack; }
    }

    public float DamageTaken;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    //vahingonottometodi. tässä on switchillä toteutetut kertoimet eri elementeille. koska pelissä on vain tuli ja vesi tällä hetkellä, maa ja tuuli on jätetty tyhjäksi. jos haluat tehdä niille elementeille hyökkäyksiä tai otuksia, täytä ne switchiin.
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
                    damage *= 0.5f;
                }
                if (ownElement == ElementType.Water)
                {
                    damage *= 0f;
                }
                if (ownElement == ElementType.Wind)
                {
                    damage *= 1.5f;
                }
                break;
            case ElementType.Water:
                if (ownElement == ElementType.Fire)
                {
                    damage *= 1.5f;
                }
                if (ownElement == ElementType.Water)
                {
                    damage *= 0.5f;
                }
                if (ownElement == ElementType.Wind)
                {
                    damage *= 0f;
                }
                
                break;
            case ElementType.Earth:
                break;
            case ElementType.Wind:
                break;

                
        }
        DamageTaken = damage;
        health -= damage;
        
    }
}
