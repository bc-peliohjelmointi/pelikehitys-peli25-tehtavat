using UnityEngine;


//tämä on abstrakti Attack-luokka, josta voidaan periyttää muita hyökkäystyyppejä, kuten BasicAttack ja SpecialAttack
//nämä uudet luokat tulevat perimään nämä kaikki tässä alla määritellyt asiat, kuten kentät ja ominaisuudet
//miksi abstract? se tarkoittaa vain, että tämä on kantaluokka, josta ei suoraan voi luoda olioita.
//miksi ScriptableObject? Koska halutaan että BasicAttack ja SpecialAttack perivät myös sen ominaisuuden, ja niistä voi sitten
//tehdä assetteja Unityn puolella käyttämällä [CreateAssetMenu()] -komentoa. Tähän palataan niiden luokkien skripteissä tarkemmin.

public abstract class Attack : ScriptableObject
{
    [SerializeField] private string attackName;
    [SerializeField] private ElementType attackElement;
    [SerializeField] private int damageAmount;


    //tässä on käytetty lyhennettyjä versioita. Saman saa jos tekee vaikkapa public string AttackName { get {return attackName;} }.
    // sillä tehdään yläpuolella olevista privateista muillekin luettavat public-versiot. Näin ei ole riskiä että vahingossa vaikkapa joku muu skripti kirjoittaa nämä yli.
    public string AttackName => attackName;
    public ElementType AttackElement => attackElement;
    public int DamageAmount => damageAmount;
    public abstract void TryAttack(string attackElement, int damageAmount, GameObject target);
}

