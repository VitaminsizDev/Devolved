using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class Tutorial : MonoBehaviour
{
    private CanvasGroup canvasGroup;
    
    // Start is called before the first frame update
    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        RefreshSign();
    }
    public void RefreshSign()
    {
        var title = transform.Find("Outline/Panel/Yazi");
        if (!title) return;
        var text = title.GetComponent<TMPro.TMP_Text>();
        if (!text) return;
        if (name == "HareketTutorial" || name == "HareketTutorial (1)")
        {
            text.text = GlideGuide.T("Move · A/D or Left/Right", "Hareket · A/D veya Sol/Sağ");
            var wrongKey = transform.Find("Outline/Panel/Panel/S/S/Text (TMP)");
            if (wrongKey) wrongKey.GetComponent<TMPro.TMP_Text>().text = "D";
        }
        else if (name == "ZiplamTutorial")
            text.text = GlideGuide.T("Hold W/Up to glide; release the controls to descend.", "W/Yukarı ile süzül, inmek için tuşları bırak.");
        else if (name == "EvrilmeDna")
            text.text = GlideGuide.T("Collect three DNA to evolve", "Evrilmek için üç DNA topla");
        else if (name == "OlmeTutorial2")
            text.text = GlideGuide.T("Start a new generation by dying or choosing Evolve", "Ölerek veya Evrim düğmesiyle yeni bir nesil başlat");
        else if (name == "OlmeTutorial")
            text.text = GlideGuide.T("Start a new generation to use the upgrades from food", "Yemekten gelen güçleri kullanmak için yeni nesli başlat");
        else if (name == "OlmeTutorial (2)")
            text.text = GlideGuide.T("Collect DNA, evolve and reach the surface", "DNA topla, evril ve su yüzeyine ulaş");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            canvasGroup.DOFade(0.9f, 1f);
        }
    }
    
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            canvasGroup.DOFade(0f, 1f);
        }
    }
}
