using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemy", menuName = "Gacha/Enemy")]
public class Enemy : ScriptableObject
{
    public string enemyName;
    public Sprite icon;

    [Header("Enemy Stats")]
    public float health;         // Hit points
    public float speed;          // Movement speed
    
    [Header("Rewards")]
    public int goldReward;       // Gold dropped on defeat
    public int experienceReward; // Experience points on defeat
}
