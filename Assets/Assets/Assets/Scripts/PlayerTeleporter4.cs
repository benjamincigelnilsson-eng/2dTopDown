using System.Collections;
using UnityEngine;



public class PlayerTeleporter4 : MonoBehaviour
{
    public Transform teleport;
    public GameObject player;
    private static bool cooldown = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!cooldown && collision.gameObject == player)
        {
            StartCoroutine(teleportcooldown());
        }

    }
    private IEnumerator teleportcooldown()
    {
        player.transform.position = teleport.transform.position;
        cooldown = true;
        yield return new WaitForSeconds(3);
        cooldown = false;
    }

}
