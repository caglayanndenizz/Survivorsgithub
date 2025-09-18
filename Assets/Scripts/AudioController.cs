using UnityEngine;

public class AudioController : MonoBehaviour
{
    
       public static AudioController instance;

    public AudioSource pause;
    public AudioSource unpause;
    public AudioSource enemyDie;
    public AudioSource selectUpgrade;
    public AudioSource areaWeaponSpawn;
    public AudioSource areaWeaponDespawn;
    public AudioSource gameOver;

    private void Awake()
    {
        if (instance != null && instance != this)
        {

            Destroy(this);
        }
        else
        {
            instance = this;
        }

    }
    
    public void PlaySound(AudioSource sound)
    {
        sound.Stop();
        sound.Play();
    }

    public void ModifiedPlaySound(AudioSource sound)
    {
        sound.pitch = Random.Range(0.7f, 1.3f);
        sound.Stop();
        sound.Play();
    }


}
