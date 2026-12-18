using UnityEngine;


//tämä komento tekee Unityn Create -menuun oman alavalikon "MonsterGame", jonka alta voi luoda Basic Attack -assetin.
// tämä toimii koska tämä luokka on perinyt Attack-luokalta myös ScriptableObjectin ominaisuudet.
[CreateAssetMenu(menuName = "MonsterGame/Basic Attack")]
public class BasicAttack : Attack
{
    
    
    //tämä metodi on kaikilla BasicAttackeilla. Tällä luokalla ei ole muita omia ominaisuuksia tai koodia, koska se perii kaiken Attackilta. SpecialAttackilla on lisäksi magiapisteet.

    public override void TryAttack(string attackElement, int damageAmount, GameObject target)
    {

    }

}
