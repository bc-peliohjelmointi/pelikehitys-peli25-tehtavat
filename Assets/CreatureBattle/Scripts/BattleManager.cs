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

    public void ChangeState(BattleState newState)
    {
        currentState = newState;
    }
}
