using System.Collections;
using System.Collections.Generic;
using System.Net.Sockets;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MatchingClient //: MonoBehaviour
{
    public void MatchStart(){
        ConnectUdp.instance.ConnectServer();
        ConnectUdp.instance.SendMessageServer("{\"code\":100,\"id\":\"aaabbbccc\",\"rank\":3}");
    }
    public void SwitchReceive(ReceiveData data){
        switch (data.code){
            case 101: {
                Debug.Log("Room Create");
                break;
            }
            case 102: {
                Debug.Log("Match Success");
                ConnectUdp.instance.SendMessageServer("{\"code\":103,\"rank\":3,\"id\":\""+data.id+"\"}");
                break;
            }
            // 103はサーバー側処理
            case 104: {
                Debug.Log("GameStart");
                SceneManager.LoadSceneAsync("MainScene");
                //GameStart
                break;
            }
        }
    }
}
