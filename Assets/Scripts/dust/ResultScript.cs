using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ResultScript : MonoBehaviourPunCallbacks
{
    public TextMeshProUGUI ResultText,RateText;
    public GameObject menuButton;
    bool gameResult;
    public void OnClickMenuButton(){
        SceneManager.LoadSceneAsync("OnlineScene");
    }
    IEnumerator Start(){
        gameResult = GameManager.instance.gameResult;
        Debug.Log(gameResult+":result");
        if(gameResult){
            ResultText.text = "You Win!!";
            ResultText.color = Color.red;
        }else{
            ResultText.text = "You Lose...";
            ResultText.color = Color.blue;
        }
        string dRate = (GameManager.instance.dRate>0)?"+"+GameManager.instance.dRate:""+GameManager.instance.dRate; //ルーム退出する前にレート計算
        RateText.text = "Rate "+dRate;
        PhotonNetwork.Disconnect();
        HttpReqestObj reqObj = new(){
            op="u",
            table="playerdata",
            id=PlayerPrefs.GetString("_player_id_", ""),
            data = new Dictionary<string, string>{
                {"rate","rate"+dRate}//サーバー側でrate=rate+dRateになる
            }
        };
        int rNum=0;
        yield return NetWorkScript.instance.POST(reqObj,(cb)=>{
            rNum = cb;
        });
    }
    // Photonから切断された時
    public override void OnDisconnected(DisconnectCause cause)
    {
        menuButton.SetActive(true);
    }
}
