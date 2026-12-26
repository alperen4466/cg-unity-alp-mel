using UnityEngine;
public class Shield : MonoBehaviour
{
    public Mission game;
    void OnTriggerStay(Collider other)
    {
        if(other.name=="Beam")game.Hit();
    }
}
