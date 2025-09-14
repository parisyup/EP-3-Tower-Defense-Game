using Unity.VisualScripting;
using UnityEngine;

public class stats : MonoBehaviour
{
    public float health = 100f;
    public float damage = 20f;

    private void Update()
    {
        if(health <= 0) Destroy(gameObject);
    }

    public void takeDamage(float damage)
    {
        health -= damage;
    }
}
