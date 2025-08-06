using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackData : MonoBehaviour
{
    public static AttackData Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    [Header("Player Attacks data")]
    public BaseAttackData BasicSwordAttactData;
    public BaseAttackData BasicBowAttactData;

    [Header("Shooter Traps Attacks data")]
    public BaseAttackData ArrowTrapBowAttactData;
    public BaseAttackData FireBallTrapBowAttactData;

    [Header("Basic Enemies Attacks data")]
    public BaseAttackData EnemySwordAttactData;
    public BaseAttackData EnemyBowAttactData;
    public BaseAttackData EnemyRoarAttactData;
    public BaseAttackData EnemySpawnMinionsAttactData;
}
