using UnityEngine;

public class Enemy_Acher : Enemy
{
    protected override void Attack()
    {
        Debug.Log(enemyName + " shoots an arrow!!!");
    }
}
