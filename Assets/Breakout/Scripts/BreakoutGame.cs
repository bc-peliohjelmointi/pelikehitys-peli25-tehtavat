using UnityEngine;

/// <summary>
/// T‰m‰n luokan teht‰v‰ on pyˆritt‰‰ peli‰.
/// 
/// Kun peli alkaa sill‰ on monta teht‰v‰‰:
/// Alusta pisteet ja kentt‰ alkuarvoihin
/// Luo kent‰n mukaan paloja pelialueelle
/// Kuuntele jokaisen palan Destroy -tapahtumaa
/// Varmista ett‰ pallo l‰htee liikkeelle oikeasta paikasta
/// Kuuntele pallon Destroy tapahtumaa
/// 
/// Kun pala tuhotaan:
/// Soita ‰‰ni
/// Anna pelaajalle pisteit‰
/// Tarkista onko paloja en‰‰ j‰ljell‰
/// Kasvata kent‰n numeroa ja aloita seuraava kentt‰.
/// 
/// Kun pallo tuhotaan:
/// Soita ‰‰ni
/// Tarkista onko pelaajalla el‰mi‰ j‰ljell‰. Jos ei ole niin mene takaisin ensimm‰iseen kentt‰‰n.
/// Luo uusi pallo ja laita se liikkeelle
/// 
/// Kun pelaaja saa pisteit‰:
/// K‰ynnist‰ uusi Coroutine joka muuttaa pistetekstin lukua v‰hitellen nykyisest‰ arvosta kohti pelaajan oikeaa pistem‰‰r‰‰.
/// </summary>
public class BreakoutGame : MonoBehaviour
{
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
