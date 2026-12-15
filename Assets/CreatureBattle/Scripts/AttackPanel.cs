using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AttackPanel : MonoBehaviour
{

    [SerializeField] private Button attackButton1;
    [SerializeField] private TMP_Text attackButtonText1;    
    [SerializeField] private Button attackButton2;
    [SerializeField] private TMP_Text attackButtonText2;
    [SerializeField] private BeeCeeMonController beeceeMonController1;
    [SerializeField] private BeeCeeMonController beeceeMonController2;
    

    private float beeceeMonHealth1;
    private float beeceeMonMP1;
    private float beeceeMonHealth2;
    private float beeceeMonMP2;



    private string attackName1;
    private string attackName2;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        attackButtonText1.text = beeceeMonController1.Attack1Name;
        attackButtonText2.text = beeceeMonController1.Attack2Name;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
