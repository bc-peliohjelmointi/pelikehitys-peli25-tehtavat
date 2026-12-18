using System;
using TMPro;
using UnityEngine;

public class BeeCeeMonController : MonoBehaviour
{
    [SerializeField] private ElementType ownElement;
    [SerializeField] private Attack attack1;
    [SerializeField] private Attack attack2;
    [SerializeField] private float health = 50f;
    [SerializeField] private float maxHealth = 50f;
    [SerializeField] private float mp = 20f;
    [SerializeField] private string name;

    public float DamageTaken;
    
    
   public float Health { get { return health; } }
   public float MaxHealth { get { return maxHealth; } }
   public float Mp { get { return mp; } }

    public string Name
    {
        get { return name;  }
    }

    public Attack Attack1
    {
        get { return attack1; }
    }

    public Attack Attack2
    {
        get { return attack2; }
    }
    private string attack1Name;
    private string attack2Name;

    public string Attack1Name
    {
        get { return attack1Name; }
    }
    public string Attack2Name { get { return attack2Name; } }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        attack1Name = attack1.AttackName;
        attack2Name = attack2.AttackName;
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
        DamageTaken = damage;
        health -= damage;
        
    }

 
}

