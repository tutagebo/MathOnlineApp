using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CodeSwitch
{
    public void execute(ReceiveData data){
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
                //GameStart
                break;
            }
        }
    }
}
