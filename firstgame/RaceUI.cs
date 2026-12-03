using UnityEngine;
using TMPro; // TextMEshPro
using System; //буквально 

public class RaceUI : MonoBehaviour
{
    public RaceManager raceManager; //переменная для ссылк на РейсМанаджер

    public TMP_Text lapText;
    public TMP_Text timerText;

    void Update()
    {
        if (raceManager == null)
            return;

        lapText.text = "LAP" + raceManager.CurrentLap + "/" + raceManager.TotalLaps;

        timerText.text = TimeSpan.FromSeconds(raceManager.ElapsedTime).ToString(@"mm\:ss\.fff"); //превращает обычные секунды в формат. время
    }

}
