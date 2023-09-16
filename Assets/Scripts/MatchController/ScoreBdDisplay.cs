using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScoreBdDisplay : MonoBehaviour
{
    private struct displayText{
        public TextMeshProUGUI nameDisplay;
        public TextMeshProUGUI fragDisplay;
        public TextMeshProUGUI deathDisplay;
        public TextMeshProUGUI kdrDisplay;//kdr - kill/death ratio
    }
    [SerializeField] private RectTransform scoreboardObject1 = null;
    //[SerializeField] private RectTransform scoreboardObject2 = null;
    [SerializeField] private GameObject playerPanelPrefab = null;//get net ID

    private List<displayText> playerScoreDisplays = new List<displayText>();
    
    // Start is called before the first frame update
    public void AddScoreboardEntry()
    {
        RectTransform newUiElement = Instantiate(playerPanelPrefab, scoreboardObject1).GetComponent<RectTransform>();
        displayText newEntryText;
        newEntryText.nameDisplay = newUiElement.GetChild(0).GetComponent<TextMeshProUGUI>();
        newEntryText.fragDisplay = newUiElement.GetChild(1).GetComponent<TextMeshProUGUI>();
        newEntryText.deathDisplay = newUiElement.GetChild(2).GetComponent<TextMeshProUGUI>();
        newEntryText.kdrDisplay = newUiElement.GetChild(3).GetComponent<TextMeshProUGUI>();

        playerScoreDisplays.Add(newEntryText);
        newUiElement.localPosition = new Vector3 (0, (playerScoreDisplays.Count - 1) * -30, 0);
        
        
        Debug.Log("Adding stuff");
    }


    public void UpdatePlayerScoreDisplay(int index, int frags, int deaths)
    {
        playerScoreDisplays[index].nameDisplay.text = "player" + (index + 1);
        playerScoreDisplays[index].fragDisplay.text = frags.ToString();
        playerScoreDisplays[index].deathDisplay.text = deaths.ToString();

        float newKDR = frags/(deaths+1);
        newKDR = (float)Mathf.RoundToInt(newKDR * 10) / 10;
        playerScoreDisplays[index].kdrDisplay.text = newKDR.ToString();
    }
}
