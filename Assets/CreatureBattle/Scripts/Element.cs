using UnityEngine;


public enum ElementType
{
    Fire,
    Water,
    Earth,
    Wind,
    Neutral
}
[CreateAssetMenu(menuName = "MonsterGame/Element")]

public  class eElement : ScriptableObject

{
    [SerializeField] private ElementType attackElement;
    public ElementType AttackElement => attackElement;
}
