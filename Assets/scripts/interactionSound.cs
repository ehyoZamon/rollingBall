using UnityEngine;

public class interactionSound : MonoBehaviour
{
    private GameObject Sound;
    void Awake(){
        Sound=GameObject.FindGameObjectWithTag("crashSound");
    }

    public void OnCollisionEnter(Collision collision){
            Debug.Log("There is collision");
            Sound.GetComponent<AudioSource>().Play();
        
    }
}
