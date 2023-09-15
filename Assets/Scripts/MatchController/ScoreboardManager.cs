using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Elympics;
using Spawning;
using UnityEngine.UI;
using TMPro;

namespace MatchController
{
    public class ScoreboardManager : ElympicsMonoBehaviour, IInitializable
    {
        [SerializeField] private PlayerData[] players;
        public PlayerData[] Players => players;
        [SerializeField] private RectTransform scoreboardObject = null;
        [SerializeField] private GameObject playerPanelPrefab = null;
        [SerializeField] private int victoryTreshold = 10; // NOTE TO SELF, move that to GameStateController
        private List<PlayerRespawner> respawners = new List<PlayerRespawner>();
        //private List<int> scores = new List<int>();
        private List<TextMeshProUGUI> playerScoreDisplays = new List<TextMeshProUGUI>();
        public ElympicsList<ElympicsInt> scores = null;
        public ElympicsInt WinnerPlayerId { get; } = new ElympicsInt(-1);
        public void Initialize()
        {
            scores = new ElympicsList<ElympicsInt>(() => new ElympicsInt(0));

            foreach(PlayerData player in players)
            {
                respawners.Add(player.GetComponent<PlayerRespawner>());
                scores.Add().Value = 0;
                respawners[respawners.Count - 1].HasBeenKilled += AddDeath;

                RectTransform newUiElement = Instantiate(playerPanelPrefab, scoreboardObject).GetComponent<RectTransform>();
                TextMeshProUGUI newText = newUiElement.GetChild(0).GetComponent<TextMeshProUGUI>();
                
                playerScoreDisplays.Add(newText);
                UpdatePlayerScoreDisplay(respawners.Count - 1);
                newUiElement.localPosition = new Vector3 (0, (respawners.Count - 1) * -30, 0);

                Debug.Log("Adding stuff");
                scores[respawners.Count - 1].ValueChanged += (vOld, vNew) =>
                {
                    if (vOld != vNew)
                    {
                        for(int i = 0; i < scores.Count; i++)
                        {
                            UpdatePlayerScoreDisplay(i);//just works
                        }
                    }
                };
            }
        }

        void AddDeath(int index)
        {
            scores[index].Value += 1;
            Debug.Log(index + " has died, current death count: " + scores[index].Value + "; " + (victoryTreshold - scores[index].Value) + " kills to win");
            if(scores[index].Value >= victoryTreshold)
            {
                WinnerPlayerId.Value = index;
                Debug.Log(index + " has reachend the required score " + WinnerPlayerId.Value);
            }
            //UpdatePlayerScoreDisplay(index);
        }

        void UpdatePlayerScoreDisplay(int index)
        {
            playerScoreDisplays[index].text = "player" + (index + 1) + ": " + scores[index];
            //Debug.Log("situation log updated " + index);
        }

        // Start is called before the first frame update
        void Start()
        {
            
        }

        // Update is called once per frame
        void Update()
        {
            
        }
    }
}