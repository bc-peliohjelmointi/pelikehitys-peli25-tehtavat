using UnityEngine;

public class BeeCeeMonController : MonoBehaviour
{
    [SerializeField] private ElementType beeceeMonElement;
    [SerializeField] private Attack attack1;
    [SerializeField] private Attack attack2;

    private string attack1Name;
    private string attack2Name;

    public string Attack1Name => attack1Name;
    public string Attack2Name => attack2Name;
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
}
