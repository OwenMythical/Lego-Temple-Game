using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayer : MonoBehaviour
{
    public GameObject Player;
    public int Distance;

    // Update is called once per frame
    void Update()
    {
        gameObject.transform.position = Player.transform.position + new Vector3(0, Distance, 0);
    }
}
