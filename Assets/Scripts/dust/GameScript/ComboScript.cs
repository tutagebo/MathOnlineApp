using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ComboScript : MonoBehaviour
{
    float time = 0;
    public Slider timeSlider;
    public static ComboScript instance;
    public TextMeshProUGUI scoreText,finalScore,countText,highScore;
    public GameObject timeUp,startCount;
    int score,scoreRecord;
    bool isStart = false;
    string guid;
    void Awake(){
        if (instance == null)instance = this;
    }

    void Start(){
        scoreRecord = int.Parse(PlayerPrefs.GetString("_combo_record_", "0"));
        guid = PlayerPrefs.GetString("_player_id_", "");
        countText.text = "3";
        StartCoroutine(StartCount());
    }
    void Update(){
        if(!isStart)return;
        time += Time.deltaTime;
        timeSlider.value = time/8;
        if(time>8&&isStart){
            Finish();
        }
    }
    public void AddCombo(){
        time=0;
        score++;
        scoreText.text = "Score\n" + score;
    }
    public void Miss(){
        Finish();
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
        finalScore.text = "Time up!!\n\nCombo\n"+score;
        if(score>scoreRecord){
            highScore.text = "HighCombo!!";
            SendHighCombo();
        }
        timeUp.SetActive(true);
        isStart = false;
    }
    void SendHighCombo(){
        PlayerPrefs.SetString("_combo_record_",score+"");
        HttpReqestObj httpObj = new HttpReqestObj{
            op = "hsr",
            table = "playerdata",
            data = new Dictionary<string, string>{
                {"high_combo",score+""},
                {"id",guid}
            }
        };
        StartCoroutine(NetWorkScript.instance.POST(httpObj,cb=>{}));
    }
}
