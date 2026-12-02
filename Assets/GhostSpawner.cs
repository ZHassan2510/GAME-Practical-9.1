using UnityEngine;

public class GhostSpawner : MonoBehaviour
{

    public GameObject ghostPrefab;
    public int numberOfGhosts = 3;

    public Transform player;

    public Transform housePoint;

    void Start()
    {
        
        for (int i = 0; i < numberOfGhosts; i++)
        {
            GameObject newGhost = Instantiate(ghostPrefab, housePoint.position,Quaternion.identity);

            GhostAi ai = newGhost.GetComponent<GhostAi>();
            ai.player = player;
            ai.housePoint = housePoint;

            //for loops once for each ghost, instantiates the ghost prefab at our house position
            //with default rotation(quaternion) and makes each new ghost called newghost
            //get component to get script of each new ghost in each loop and set player and house point every time for each new ghost.
        }
    }

    void Update()
    {
        
    }
}
