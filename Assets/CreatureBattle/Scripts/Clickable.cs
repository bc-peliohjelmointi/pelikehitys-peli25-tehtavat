using UnityEngine;
using UnityEngine.EventSystems;

//tämä skripti kiinnitetään kaikkiin asioihin, joita pystyy klikkaamaan (paitsi Buttonit, niitä pystyy jo muutenkin)

//huomaa tässä luokan määrittelyssä oleva IPointerClickHandler. Se vaaditaan, että hiirellä pystyy klikkamaan asioita, jotka eivät ole UI-elementtejä. IPointerClickHandler
//vaatii aina tuon alla olevan OnPointerClick-metodin, jolla on aina oltava parametrina PointerEventData eventData. Tämä taas vaatii UnityEngine.EventSystems - namespacen käyttöön.
public class Clickable : MonoBehaviour, IPointerClickHandler

    
{
    //tähän kenttään laitetaan Unityn inspectorissa BattleManager-peliobjekti, johon on kiinnitetty BattleManager-skripti. Näin kaikki klikattavat asiat pystyvät kutsumaan BattleManagerin OnCreatureClicked-metodia. 
    [SerializeField] private BattleManager battleManager;



    public void OnPointerClick(PointerEventData eventData)
    {
        battleManager.OnCreatureClicked(this.gameObject);

        Debug.Log("Clicked" + this);
    }
}
