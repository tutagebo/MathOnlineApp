using System.Net;
using System.Net.Sockets;
using UnityEngine;
using System.Threading;
using System.Collections;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Text;

public class ConnectUdp : MonoBehaviour
{
    const int port = 53458;
    const string ipStr = "133.18.194.212";
    UdpClient udpClient,clientSend;
    //int tickRate = 10;
    Thread receiveThread;
    public static ConnectUdp instance;
    void Awake(){
        if (instance == null){
            instance = this;
        }else{
            Destroy(gameObject);
        }
    }
    public void ConnectServer()
    {
        IPEndPoint receiveEP = new IPEndPoint(IPAddress.Any, port);
        udpClient = new UdpClient(receiveEP);

        receiveThread= new Thread(new ThreadStart(ThreadReceive));
        receiveThread.Start();
        print("受信セットアップ完了");
        
        udpClient.Connect(ipStr, port);
        //SendMessage();
        //StartCoroutine();
    }

    void ThreadReceive()
    {
        while (true)
        {
            IPEndPoint senderEP = null;
            byte[] receivedBytes = udpClient.Receive(ref senderEP);
            ReceiveMessage(senderEP, receivedBytes);
        }
    }

    void ReceiveMessage(IPEndPoint senderEP, byte[] message)
    {
        ReceiveData receiveData = ReceiveData.Deserialize(Encoding.UTF8.GetString(message));
        MatchingClient matchingClient = new();
        matchingClient.SwitchReceive(receiveData);
    }

    public void SendMessageServer(string msg)
    {
        //yield return new WaitForSeconds(1f / tickRate);
        //Debug.Log(msg);
        //送信処理
        byte[] sendBytes = Encoding.UTF8.GetBytes(msg);
        udpClient.SendAsync(sendBytes, sendBytes.Length);
        //Debug.Log("send success!");
    }
}
