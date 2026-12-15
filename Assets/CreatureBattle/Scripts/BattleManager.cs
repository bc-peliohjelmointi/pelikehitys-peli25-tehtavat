using System.Collections;
using UnityEngine;

public class BattleManager : MonoBehaviour
{

    [SerializeField] private GameObject fireMonster;
    [SerializeField] private GameObject waterMonster;
    [SerializeField] private GameObject beeceeMon1;
    [SerializeField] private GameObject beeceeMon2;
    [SerializeField] private AttackPanel attackPanel;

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


    public enum BattleState
    {
        PlayerTurn,
        SelectEnemy,
        EnemyTurn,
        
    }

    private BattleState currentState = BattleState.PlayerTurn;

    public BattleState CurrentState { get { return currentState; } }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        enemyController1 = fireMonster.GetComponent<EnemyController>();
        enemyController2 = waterMonster.GetComponent<EnemyController>();
        activeController = beeceeMon1.GetComponent<BeeCeeMonController>();
        activeAttack1 = activeController.Attack1;
        activeAttack2 = activeController.Attack2;
        attackPanel.RefreshPanel(); 

        

    }

    // Update is called once per frame
    void Update()
    {
        if (currentState == BattleState.EnemyTurn)
        {
            EnemyTurn(activeEnemy.GetComponent<SpriteRenderer>(), activeCreature.transform);
        }
    }

    public void OnCreatureClicked(GameObject creature)
    {
        activeCreature = creature;

        if (currentState == BattleState.PlayerTurn)
        {
            if (creature.GetComponent<EnemyController>() != null) { return; }

            activeCreature = creature;
            activeController = creature.GetComponent<BeeCeeMonController>();
            activeAttack1 = activeController.Attack1;
            activeAttack2 = activeController.Attack2;
        }

        attackPanel.RefreshPanel();
    }

    public void OnEnemyClicked(GameObject enemy)
    {
        if (currentState== BattleState.SelectEnemy)
        {
            enemy.GetComponent<EnemyController>().TakeDamage(chosenAttack);
            ChangeState(BattleState.EnemyTurn);
        }


    }

    public void ChangeState(BattleState newState)
    {
        currentState = newState;
    }

    private IEnumerator EnemyTurn(SpriteRenderer attacker, Transform defender)
    {
        currentState = BattleState.EnemyTurn;
        yield return new WaitForSeconds(1f);
        yield return Flash(attacker);
        int chosenEnemy = Random.Range(0, 2);

        if (chosenEnemy == 0)
        {
            activeEnemy = fireMonster;
        }
        else if (chosenEnemy == 1)
        {
            activeEnemy = waterMonster;
        }
        activeCreature = beeceeMon1;
        yield return Flash(activeEnemy.GetComponent<SpriteRenderer>());
        yield return Shake(activeCreature.transform);
    }

    private IEnumerator Flash(SpriteRenderer sprite)
    {
        Color originalColor = sprite.color;

        sprite.color = Color.yellow;
        yield return new WaitForSeconds(0.12f);
        sprite.color = originalColor;

    }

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
