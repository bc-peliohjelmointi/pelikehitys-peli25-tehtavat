using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.AdaptivePerformance.Provider;

public class BattleManager : MonoBehaviour
{

    [SerializeField] private GameObject fireMonster;
    [SerializeField] private GameObject waterMonster;
    [SerializeField] private GameObject beeceeMon1;
    [SerializeField] private GameObject beeceeMon2;
    [SerializeField] private AttackPanel attackPanel;
    [SerializeField] private GameObject damageNumber;

    public Attack chosenAttack;
 
    private GameObject activeCreature;
    private GameObject activeEnemy;

    private Attack activeAttack1;
    private Attack activeAttack2;

    public Attack ActiveAttack1
    {
        get { return activeAttack1; }
    }

    public Attack ActiveAttack2
    {
        get { return activeAttack2; }
    }

    private EnemyController enemyController1;
    private EnemyController enemyController2;

    private BeeCeeMonController activeController;
    public BeeCeeMonController ActiveContoller { get { return activeController; } }

    [SerializeField] private Canvas GameUI;

    // enum Battlestate kertoo eri metodeille, missä vaiheessa pelikierrosta mennään.
    public enum BattleState
    {
        PlayerTurn,
        SelectEnemy,
        EnemyTurn,
        
    }
    //currentState-muuttujaan tallennetaan tämän hetkinen pelikierroksen vaihe
    private BattleState currentState = BattleState.PlayerTurn;
    //public versio samasta muuttujasta, jotta muut skriptit voivat myös nähdä sen. pelkkä get, jotta eivät voi muuttaa sitä kuitenkaan.
    public BattleState CurrentState { get { return currentState; } }

    // Startissa haetaan tarvittavat komponentit muutujiin ja päivitetään hyökkäyspaneeli (se missä on hyökkäysnapit ja oman otuksen HP ja MP)
    void Start()
    {
        enemyController1 = fireMonster.GetComponent<EnemyController>();
        enemyController2 = waterMonster.GetComponent<EnemyController>();
        activeController = beeceeMon1.GetComponent<BeeCeeMonController>();
        activeAttack1 = activeController.Attack1;
        activeAttack2 = activeController.Attack2;
        activeCreature = beeceeMon1;
        attackPanel.RefreshPanel(); 

        

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //mitä tapahtuu kun otusta klikataan. klikattava otus voi olla oma otus tai vihollinen.
    public void OnCreatureClicked(GameObject creature)
    {
        
        //haetaan klikatun otuksen controller sekä hyökkäykset, jos klikattu otus on pelaajan otus. jos tila on pelaajan vuoro, mutta ei kohteen valinta, vain omien otusten klikkaaminen tekee mitään.
        if (currentState == BattleState.PlayerTurn)
        {
            if (creature.GetComponent<EnemyController>() != null) { return; }

            activeCreature = creature;
            activeController = creature.GetComponent<BeeCeeMonController>();
            activeAttack1 = activeController.Attack1;
            activeAttack2 = activeController.Attack2;
        }
        //haetaan klikatun otuksen controller, jos on jo klikattu pelajaan vuorolla jotain hyökkäystä, eli tila on vaihtunut tilaan "SelectEnemy".
        if (currentState == BattleState.SelectEnemy && creature.GetComponent<EnemyController>() != null)
        {
            creature.GetComponent<EnemyController>().TakeDamage(chosenAttack);
            GameObject number = Instantiate(damageNumber, new Vector3 (creature.transform.position.x, creature.transform.position.y + 1, creature.transform.position.z), creature.transform.rotation);
            StartCoroutine(Shake(creature.transform));
            number.GetComponent<TMP_Text>().text = $"{creature.GetComponent<EnemyController>().DamageTaken}";
            Destroy(number, 1f);
            Debug.Log("called" + chosenAttack);
            ChangeState(BattleState.EnemyTurn);

            int chosenEnemy = Random.Range(0, 2);

            if (chosenEnemy == 0)
            {
                activeEnemy = fireMonster;
            }
            else if (chosenEnemy == 1)
            {
                activeEnemy = waterMonster;
            }
            int randomTarget = Random.Range(0, 2);

            if (randomTarget == 0) 
                { activeCreature = beeceeMon1; }

            else if (randomTarget == 0) 
                { activeCreature = beeceeMon2; }

            StartCoroutine( EnemyTurn(activeEnemy.GetComponent<SpriteRenderer>(), activeCreature.transform));
        }



        attackPanel.RefreshPanel();
    }

    
    // metodi, joka vaihtaa tilaa.
    public void ChangeState(BattleState newState)
    {
        currentState = newState;
        Debug.Log("Changet state to" + newState);
    }

    //vihollisvuoron metodi. metodi on IEnumerator, jotta voidaan käyttää WatiForSeconds-metodia, eli odottaa jokin aika ennen suoritusta. Jos ei odotettaisi, koko vihollisvuoro kestäisi silmänräpäyksen.
    private IEnumerator EnemyTurn(SpriteRenderer attacker, Transform defender)
    {
        Debug.Log("Enemy turn commencing");

        yield return new WaitForSeconds(1f);
        yield return Flash(attacker);

        Attack activeEnemyAttack = activeEnemy.GetComponent<EnemyController>().EnemyAttack;

        BeeCeeMonController target = defender.GetComponent<BeeCeeMonController>();

        target.TakeDamage(activeEnemyAttack);

        GameObject number = Instantiate(
            damageNumber,
            defender.position + Vector3.up,
            Quaternion.identity
        );

        number.GetComponent<TMP_Text>().text = target.DamageTaken.ToString();

        Destroy(number, 1f);

        yield return Shake(defender);

        ChangeState(BattleState.PlayerTurn);
        attackPanel.RefreshPanel();
    }

    // väläyttää valittua SpriteRenderiä, tässä tapauksessa hyökkävää vihollista. Tätä metodia kutsutaan EnemyTurn -metodissa.
    private IEnumerator Flash(SpriteRenderer sprite)
    {
        Color originalColor = sprite.color;

        sprite.color = Color.yellow;
        yield return new WaitForSeconds(0.12f);
        sprite.color = originalColor;

    }

    // täräyttää iskua ottavaa spriteä. käytetään sekä vihollisen että oman otuksen saadessa vahinkoa.
    private IEnumerator Shake(Transform spriteTransform)
    {
        Vector3 originalPosition = spriteTransform.localPosition;
        Vector3 offset = Vector3.right * 0.1f;

        spriteTransform.localPosition = originalPosition + offset;
        yield return new WaitForSeconds(0.05f);
        spriteTransform.localPosition = originalPosition - offset;
        yield return new WaitForSeconds(0.05f);
        spriteTransform.localPosition = originalPosition;


    }

}
