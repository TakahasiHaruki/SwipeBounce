using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int hp = 3;

    public int scoreValue = 100;

    public void Damage()
    {
        hp--;

        if (hp <= 0)
        {
            // ƒXƒRƒA‰ÁŽZ
            GameManager.instance.AddScore(scoreValue);

            Destroy(gameObject);
        }
    }
}