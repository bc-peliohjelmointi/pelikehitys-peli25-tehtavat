using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AttackPanel : MonoBehaviour
{

    [SerializeField] private Button attackButton1;
    [SerializeField] private TMP_Text attackButtonText1;    
    [SerializeField] private Button attackButton2;
    [SerializeField] private TMP_Text attackButtonText2;
    [SerializeField] private BattleManager battleManager;
    [SerializeField] private BeeCeeMonController beeceeMonController1;
    [SerializeField] private BeeCeeMonController beeceeMonController2;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text mpText;


    private float beeceeMonHealth1;
    private float beeceeMonMP1;
    private float beeceeMonHealth2;
    private float beeceeMonMP2;



    private string attackName1;
    private string attackName2;


    

    // Update is called once per frame
    void Update()
    {
        
    }

    public void RefreshPanel()
    {
        attackButtonText1.text = battleManager.ActiveAttack1.AttackName;
        attackButtonText2.text = battleManager.ActiveAttack2.AttackName;
        nameText.text = battleManager.ActiveContoller.Name;
        hpText.text = $"HP:{battleManager.ActiveContoller.Health} / {battleManager.ActiveContoller.MaxHealth}";
        mpText.text = $"MP: {battleManager.ActiveContoller.Mp}";

        
    }

    public void Attack1Clicked()
    {

        if (battleManager.CurrentState == BattleManager.BattleState.EnemyTurn) { return; }
        if (battleManager.CurrentState == BattleManager.BattleState.PlayerTurn)
        {
            battleManager.ChangeState(BattleManager.BattleState.SelectEnemy);
        }

        battleManager.chosenAttack = battleManager.ActiveContoller.Attack1;

        
    }
    public void Attack2Clicked()
    {

        if (battleManager.CurrentState == BattleManager.BattleState.EnemyTurn) { return; }
        if (battleManager.CurrentState == BattleManager.BattleState.PlayerTurn)
        {
            battleManager.ChangeState(BattleManager.BattleState.SelectEnemy);
        }

        battleManager.chosenAttack = battleManager.ActiveContoller.Attack2;

        
    }

    public void DamageNumber(int damage)
    {

    }
}
