using UnityEngine;
using UnityEngine.Tilemaps;

public class GlideGuide : MonoBehaviour
{
    Evrim evolution;
    Player swimmer;
    static bool Turkish => PlayerPrefs.GetInt("Devolved.Turkish", Application.systemLanguage == SystemLanguage.Turkish ? 1 : 0) == 1;
    public static string T(string english, string turkish) => Turkish ? turkish : english;
    int collectedFood, retainedDna, nextDna;
    float addedSpeed, addedGlide, summaryUntil;

    public void Begin(Evrim owner)
    {
        evolution = owner;
        swimmer = owner.player.GetComponent<Player>();
        var ground = GameObject.Find("Grid/ForeGround");
        var map = ground ? ground.GetComponent<Tilemap>() : null;
        if (!map) return;
        var cell = map.WorldToCell(owner.respawnpos.position + Vector3.right * 6);
        int floor = 0;
        while (floor++ < 12 && !map.HasTile(cell)) cell.y--;
        var tile = map.GetTile(cell);
        if (!tile) return;
        cell.y++;
        // The solid row below catches a released glide. Reuse the authored ground tile and collider.
        for (int i = 0; i < 5; i++) map.SetTile(cell + Vector3Int.right * i, tile);
        var top = map.GetCellCenterWorld(cell + Vector3Int.right * 3) + Vector3.up * 1.25f;
        Toplanabilir first = null;
        float best = float.PositiveInfinity;
        foreach (var pickup in FindObjectsOfType<Toplanabilir>())
        {
            Vector3 offset = pickup.transform.position - owner.respawnpos.position;
            if (!pickup.isDna || pickup.sonDNA || offset.x <= 0 || Mathf.Abs(offset.y) > 5 || offset.x >= best) continue;
            first = pickup; best = offset.x;
        }
        if (first) first.transform.position = top;
    }

    public void Generation(int food, int dna, int remaining, float speed, float glide)
    {
        collectedFood = food; retainedDna = dna; nextDna = remaining;
        addedSpeed = speed; addedGlide = glide;
        summaryUntil = Time.unscaledTime + 8f;
    }

    void OnGUI()
    {
        if (!evolution || !swimmer) return;
        var button = new Rect(Screen.width - 73, Screen.height - 38, 66, 30);
        if (GUI.Button(button, Turkish ? "English" : "Türkçe"))
        {
            PlayerPrefs.SetInt("Devolved.Turkish", Turkish ? 0 : 1); PlayerPrefs.Save();
            foreach (var sign in FindObjectsOfType<Tutorial>()) sign.RefreshSign();
            UIController.instance.UpdateJenarasyon(evolution.olumsayisi);
            UIController.instance.UpdateEvrimIcinGerekenDnaText(3 - evolution.buElToplananDnaSayisi);
        }
        float width = Mathf.Min(510, Screen.width - 88);
        if (Time.unscaledTime < summaryUntil)
        {
            string target = evolution.evrimno < 3
                ? T("Next evolution: ", "Sonraki evrim: ") + nextDna + " DNA"
                : T("Next: reach the surface", "Hedef: su yüzeyine ulaş");
            GUI.Box(new Rect(8, Screen.height - 89, width, 80),
                T("Food ", "Yemek ") + collectedFood + T("  ·  DNA kept ", "  ·  Korunan DNA ") + retainedDna +
                "\n" + T("Speed +", "Hız +") + addedSpeed.ToString("0.##") + T(" units/s  ·  Glide +", " birim/sn  ·  Süzülme +") +
                addedGlide.ToString("0.##") + T(" units", " birim") + "\n" + target);
        }
        else
        {
            bool ready = swimmer.Ground;
            bool gliding = swimmer.StateMachine.CurrentState == swimmer.suzulmeState;
            string state = gliding ? T("Gliding", "Süzülüyor") : ready ? T("Glide ready", "Süzülme hazır") :
                T("Land to recharge", "Yenilemek için yere in");
            string hint = Vector2.Distance(swimmer.transform.position, evolution.respawnpos.position) < 18
                ? T("  ·  Hold W/Up to glide. Release the controls to drop.", "  ·  W/Yukarı ile süzül. İniş için tuşları bırak.") : "";
            GUI.Box(new Rect(8, Screen.height - 39, width, 31), state + hint);
        }
    }
}
