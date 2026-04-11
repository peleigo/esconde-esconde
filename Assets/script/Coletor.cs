using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Coletor : MonoBehaviour
{
    public GameManeiger gameManager;


    private void OnTriggerEnter(Collider other)
    {
        switch (other.tag)
        {
            case "Collectible":
                gameManager.AddPoints(1);
                Destroy(gameObject);
                break;
        }
        if (other.gameObject.tag == "Player" && other.GetComponent<NetworkObject>().HasInputAuthority)
        {
            

            // Pega a referência do jogador local para saber quem pontuou
            PlayerRef localPlayer = other.GetComponent<NetworkObject>().InputAuthority;

            // Chama o RPC no dono do objeto (StateAuthority)
            RPC_Dono(localPlayer);
        }
    }
}