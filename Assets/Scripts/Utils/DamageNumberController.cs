using UnityEngine;

public class DamageNumberController : MonoBehaviour
{


    public static DamageNumberController instance;
    public DamageNumber prefab;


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
    public void CreateNumber(float value, Vector3 location)
    {
        DamageNumber damageNumber = Instantiate(prefab, location, transform.rotation, transform);
        damageNumber.SetValue(Mathf.RoundToInt(value));
    }

    
}   
