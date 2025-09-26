using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestScript : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        //ConnectUdp.instance.ConnectServer();aaa
        MatchingClient client = new MatchingClient();
        client.MatchStart();
    }
}
