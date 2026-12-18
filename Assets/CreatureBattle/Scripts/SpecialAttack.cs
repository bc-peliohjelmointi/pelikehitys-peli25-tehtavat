using UnityEngine;


//tämä komento tekee Unityn Create -menuun oman alavalikon "MonsterGame", jonka alta voi luoda Special Attack -assetin.
// tämä toimii koska tämä luokka on perinyt Attack-luokalta myös ScriptableObjectin ominaisuudet.
[CreateAssetMenu(menuName = "MonsterGame/Special Attack")]
public class SpecialAttack : BasicAttack
{

    //tällä luokalla on perittävien ominaisuuksien lisäksi mpCost, joka kuluttaa magiapisteitä.
    [SerializeField] private int mpCost;

  

    public override void TryAttack(string attackElement, int damageAmount, GameObject target)
    {

    }
}
