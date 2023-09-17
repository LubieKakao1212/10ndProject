using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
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
    [SerializeField] private RectTransform scoreboardObject2 = null;
    [SerializeField] private GameObject playerPanelPrefab = null;//get net ID

    private List<displayText> playerScoreDisplays = new List<displayText>();
    private List<displayText> finalPlayerScoreDisplays = new List<displayText>();
    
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

    //private void AddScorePanel(int Count, float offset);


    public void UpdatePlayerScoreDisplay(int index, int frags, int deaths)
    {
        playerScoreDisplays[index].nameDisplay.text = "player" + (index + 1);
        playerScoreDisplays[index].fragDisplay.text = frags.ToString();
        playerScoreDisplays[index].deathDisplay.text = deaths.ToString();

        float newKDR = frags/(deaths+1);
        newKDR = (float)Mathf.RoundToInt(newKDR * 10) / 10;
        playerScoreDisplays[index].kdrDisplay.text = newKDR.ToString();
    }

    //playerList.Sort((p1,p2)=>p1.score.CompareTo(p2.score));
    public void DetermineAndDisplayWinner()
    {
        Debug.Log("list:" + playerScoreDisplays);
        finalPlayerScoreDisplays.AddRange(playerScoreDisplays);
        Debug.Log("list:" + finalPlayerScoreDisplays);
        finalPlayerScoreDisplays.Sort(ComparePlayerScores);
        Debug.Log("list:" + finalPlayerScoreDisplays);
        int index = 0;
        foreach(displayText dt in finalPlayerScoreDisplays)
        {
            index++;
            RectTransform newUiElement = Instantiate(playerPanelPrefab, scoreboardObject2).GetComponent<RectTransform>();
            displayText newEntryText;
            TextMeshProUGUI victoryIndex;
            newEntryText.nameDisplay = newUiElement.GetChild(0).GetComponent<TextMeshProUGUI>();
            newEntryText.fragDisplay = newUiElement.GetChild(1).GetComponent<TextMeshProUGUI>();
            newEntryText.deathDisplay = newUiElement.GetChild(2).GetComponent<TextMeshProUGUI>();
            newEntryText.kdrDisplay = newUiElement.GetChild(3).GetComponent<TextMeshProUGUI>();
            victoryIndex = newUiElement.GetChild(4).GetComponent<TextMeshProUGUI>();

            newEntryText.nameDisplay.text = dt.nameDisplay.text;
            newEntryText.fragDisplay.text = dt.fragDisplay.text;
            newEntryText.deathDisplay.text = dt.deathDisplay.text;
            newEntryText.kdrDisplay.text = dt.kdrDisplay.text;
            victoryIndex.text = Convert.ToString(index, 2);

            switch(index % 10)
            {
                case 1:
                    if(index % 100 != 11)
                    {
                        victoryIndex.text += "st";
                    }
                    else
                    {
                        victoryIndex.text += "th";
                    }
                    break;
                case 2:
                    if(index % 100 != 12)
                    {
                        victoryIndex.text += "nd";
                    }
                    else
                    {
                        victoryIndex.text += "th";
                    }
                    break;
                case 3:
                    if(index % 100 != 13)
                    {
                        victoryIndex.text += "rd";
                    }
                    else
                    {
                        victoryIndex.text += "th";
                    }
                    break;
                default:
                    victoryIndex.text += "th";
                    break;
            }

            newUiElement.localPosition = new Vector3 (0, (index - 0) * -30, 0);
        }
    }

    static int ComparePlayerScores(displayText p1, displayText p2) //SCORE = frags^2 / (deaths + 1)
    {
        int helperInt;
        float p1Score; 
        int.TryParse(p1.fragDisplay.text, out helperInt);
        p1Score = helperInt*helperInt;
        int.TryParse(p1.deathDisplay.text, out helperInt);
        p1Score = p1Score/helperInt;

        float p2Score;
        int.TryParse(p2.fragDisplay.text, out helperInt);
        p2Score = helperInt*helperInt;
        int.TryParse(p2.deathDisplay.text, out helperInt);
        p2Score = p1Score/helperInt;

        return p1Score.CompareTo(p2Score);
    }
}
