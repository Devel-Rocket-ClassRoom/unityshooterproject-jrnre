using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private int Health = 100;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //리턴이 true 면 데미지를 입었다. false면 죽었다.
    public bool Damage(int dam)
    {
        Health -= dam;
        if(Health <= 0)
        {
            return false;
        }
        return true;
    }
    public void Move()
    {

    }
}
