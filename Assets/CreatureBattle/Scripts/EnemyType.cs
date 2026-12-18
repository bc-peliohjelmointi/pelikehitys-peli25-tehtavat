using UnityEngine;

//tämä luokka on scriptableobject, josta voidaan tällä komennolla luoda Unityn Create-valikon kautta Enemy Type -assetteja.
[CreateAssetMenu(menuName = "MonsterGame/Enemy Type")]
public class EnemyType : ScriptableObject
{
    [SerializeField] private eElement element;

}
