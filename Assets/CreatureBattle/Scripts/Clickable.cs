using UnityEngine;
using UnityEngine.EventSystems;

public class Clickable : MonoBehaviour, IPointerClickHandler

    
{
    [SerializeField] private BattleManager battleManager;
    public void OnPointerClick(PointerEventData eventData)
    {
        battleManager.OnCreatureClicked(this.gameObject);

        Debug.Log("Clicked" + this);
    }
}
