using UnityEngine;

//tämä on enum, johon on lueteltu kaikki otusten ja hyökkäysten käyttämät elementit.
//enum on määritelty ennen luokan määrittelyä, jotta siihen voidaan viitata suoraan muissa luokissa. Eli ei tarvitse kirjoittaa eElement.ElementType, vaan pelkkä ElementType riittää.

public enum ElementType
{
    Fire,
    Water,
    Earth,
    Wind,
    Neutral
}

//tällä komennolla luodaan Unityn Create-valikkoon MonsterGame-alavaliikkon valinta "Element". Siitä voidaan luoda eri elementeille omat assetit. Siksi sen pitää olla myös ScriptableObject.
[CreateAssetMenu(menuName = "MonsterGame/Element")]

public  class eElement : ScriptableObject

{
    [SerializeField] private ElementType attackElement;
    public ElementType AttackElement => attackElement;
}
