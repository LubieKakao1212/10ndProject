using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Elympics;
using Spawning;


namespace MatchController
{
    public class ScoreboardManager : ElympicsMonoBehaviour, IInitializable
    {
        [SerializeField] private PlayerData[] players;
        public PlayerData[] Players => players;
        [SerializeField] private int victoryTreshold = 10; // NOTE TO SELF, move that to GameStateController
        private List<PlayerRespawner> respawners = new List<PlayerRespawner>();
        //private List<int> scores = new List<int>();

        public ElympicsList<ElympicsInt> scoresFrags = null;
        public ElympicsList<ElympicsInt> scoresDeaths = null;
        public ElympicsInt WinnerPlayerId { get; } = new ElympicsInt(-1);
        [SerializeField] private ScoreBdDisplay scoreBoardDisplay = null;
        public void Initialize()
        {
            scoresFrags = new ElympicsList<ElympicsInt>(() => new ElympicsInt(0));
            scoresDeaths = new ElympicsList<ElympicsInt>(() => new ElympicsInt(0));

            foreach(PlayerData player in players)
            {
                respawners.Add(player.GetComponent<PlayerRespawner>());
                scoresFrags.Add().Value = 0;
                scoresDeaths.Add().Value = 0;
                respawners[respawners.Count - 1].HasBeenKilled += AddScore;

                scoreBoardDisplay.AddScoreboardEntry();

                scoreBoardDisplay.UpdatePlayerScoreDisplay(respawners.Count - 1, 0, 0);

                
                scoresFrags[respawners.Count - 1].ValueChanged += (vOld, vNew) =>
                {
                    if (vOld != vNew)
                    {
                        for(int i = 0; i < scoresFrags.Count; i++)
                        {
                            scoreBoardDisplay.UpdatePlayerScoreDisplay(i, scoresFrags[i].Value, scoresDeaths[i].Value);//just works
                        }
                    }
                };
                scoresDeaths[respawners.Count - 1].ValueChanged += (vOld, vNew) =>
                {
                    if (vOld != vNew)
                    {
                        for(int i = 0; i < scoresDeaths.Count; i++)
                        {
                            scoreBoardDisplay.UpdatePlayerScoreDisplay(i, scoresFrags[i].Value, scoresDeaths[i].Value);//just works
                        }
                    }
                };
            }
        }

        void AddScore(int victim, int killer)
        {
            scoresDeaths[victim].Value += 1;
            if(victim == killer || killer == -1)//suicide
            {
                scoresFrags[victim].Value -= 1;
                if(scoresFrags[victim].Value < 0)
                    scoresFrags[victim].Value = 0;
                return;
            } 

            scoresFrags[killer].Value += 1;
            Debug.Log(killer + " has earned a frag, current kill count: " + scoresFrags[killer].Value + "; " + (victoryTreshold - scoresFrags[killer].Value) + " kills to win");
            if(scoresFrags[killer].Value >= victoryTreshold)
            {
                WinnerPlayerId.Value = killer;
                Debug.Log(killer + " has reachend the required score " + WinnerPlayerId.Value);
            }
            //UpdatePlayerScoreDisplay(index);
        }

        /*void AddFrag(int index, bool removeKill = false)
        {
            if(removeKill)//suicide
            {
                scoresFrags[index].Value -= 1;
                if(scoresFrags[index].Value < 0)
                    scoresFrags[index].Value = 0;
                return;
            } 

            scoresFrags[index].Value += 1;
            Debug.Log(index + " has earned a frag, current kill count: " + scoresFrags[index].Value + "; " + (victoryTreshold - scoresFrags[index].Value) + " kills to win");
            if(scoresFrags[index].Value >= victoryTreshold)
            {
                WinnerPlayerId.Value = index;
                Debug.Log(index + " has reachend the required score " + WinnerPlayerId.Value);
            }
        }*/

        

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