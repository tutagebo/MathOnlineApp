using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting.AssemblyQualifiedNameParser;
using UnityEngine;
using UnityEngine.UI;

public class ScoreAtkScript : MonoBehaviour
{
    float time = 0;
    public Slider timeSlider;
    public static ScoreAtkScript instance;
    public TextMeshProUGUI scoreText,finalScore,countText,highScore;
    public GameObject timeUp,startCount;
    int score,scoreRecord;
    bool isStart = false;
    string guid;
    void Awake(){
        if (instance == null)instance = this;
    }

    void Start(){
        scoreRecord = int.Parse(PlayerPrefs.GetString("_score_record_", "0"));
        guid = PlayerPrefs.GetString("_player_id_", "");
        countText.text = "3";
        StartCoroutine(StartCount());
    }
    void Update(){
        if(!isStart)return;
        time += Time.deltaTime;
        timeSlider.value = time/60;
        if(time>60&&isStart){
            Finish();
        }
    }
    public void AddScore(int amount){
        score += amount;
        scoreText.text = "Score\n" + score;
    }
    IEnumerator StartCount(){
        yield return new WaitForSeconds(1);
        countText.text = "2";
        yield return new WaitForSeconds(1);
        countText.text = "1";
        yield return new WaitForSeconds(1);
        startCount.SetActive(false);
        isStart = true;
    }
    void Finish(){
        finalScore.text = "Time up!!\n\nScore\n"+score;
        if(score>scoreRecord){
            highScore.text = "HighScore!!";
            SendHighScore();
        }
        timeUp.SetActive(true);
        isStart = false;
    }
    void SendHighScore(){
        PlayerPrefs.SetString("_score_record_",score+"");
        HttpReqestObj httpObj = new HttpReqestObj{
            op = "hsr",
            table = "playerdata",
            data = new Dictionary<string, string>{
                {"high_score",score+""},
                {"id",guid}
            }
        };
        StartCoroutine(NetWorkScript.instance.POST(httpObj,cb=>{}));
    }
}
