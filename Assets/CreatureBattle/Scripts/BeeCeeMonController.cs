using UnityEngine;

public class BeeCeeMonController : MonoBehaviour
{
    [SerializeField] private ElementType beeceeMonElement;
    [SerializeField] private Attack attack1;
    [SerializeField] private Attack attack2;
    [SerializeField] private float health = 50f;
    [SerializeField] private float mp = 20f;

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

    public void TakeDamage(float amount, ElementType element)
    {
        switch (element)
        {
            case ElementType.Fire:
                if (beeceeMonElement == ElementType.Fire)
                {
                    amount = 0;
                }
                break;
            case ElementType.Water:


                break;
            case ElementType.Earth:
                break;
            case ElementType.Wind:
                break;
        }
        
    }
}

