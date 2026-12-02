using UnityEngine;

public class CherryPickup : MonoBehaviour
{


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.transform.root.name == "Player")
            //sees if the thing on trigger has the player tag,  and if the collider that touched the cherry is a child
            //checks if the parent(root) is a player
        {
            //scan the scene and get an active ghost ais and add them to array all ghosts
            //then for eeach ghost in all ghosts on cherry eaten they go back to their home.
            GhostAi[] allGhosts = FindObjectsByType<GhostAi>();
            foreach(GhostAi g in allGhosts)
            {
                g.OnCherryEaten();
            }
                
            

            //if the trasnform the touched the cherry is the player, runs cherry eaten,and destorys the cherry.
            Destroy(gameObject);

        }

    }
    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
