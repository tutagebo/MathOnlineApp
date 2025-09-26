using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuScript : MonoBehaviour
{
    private const string playerIdKey = "_player_id_";
    string guid;
    [NonSerialized]public HttpReternObj playerData;
    public static MainMenuScript instance;
    void Awake(){
        if (instance == null){
            instance = this;
        }else{
            Destroy(gameObject);
        }
    }
    void Start(){
        guid = PlayerPrefs.GetString(playerIdKey, "");
    }
    public void ToOnline(){
        void a(Scene next, LoadSceneMode mode){
            OnlineMenuManager manager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<OnlineMenuManager>();
            manager.playerData = playerData;
            SceneManager.sceneLoaded -= a;
        }
        SceneManager.sceneLoaded += a;
        SceneManager.LoadSceneAsync("OnlineScene");
    }
    public void ToScoreAtk(){
        SceneManager.LoadSceneAsync("ScoreAtkScene");
    }
    public void ToCombo(){
        SceneManager.LoadSceneAsync("ComboScene");
    }
    public void ToRanking(){
        SceneManager.LoadSceneAsync("RankingScene");
    }
}
