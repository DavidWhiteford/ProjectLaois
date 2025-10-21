using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
[Serializable]
public class WeaponSprites
{
    [field: SerializeField] public Sprite[] Sprites { get; private set; }
}
public class Assets : MonoBehaviour
{
    public static Assets Instance { get; private set; }

    public Transform itemPrefab;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public GameObject itemWorldPrefab;

    [Header("Player Weapon Data Objects")]
    public ScriptableObject Basic_Sword;


    [Header("Standard Materials")]
    public Material SpriteLitDefault2;

    [Header("Enemy Prefabs")]
    public GameObject slim;
    public GameObject fireSlim;
    public GameObject zombie;
    public GameObject skeleton;
    public GameObject spiker;
    public GameObject eagle;
    public GameObject flyingeye;
    public GameObject fireSpiker;
    public GameObject beetle;

    [Header("Player Materials")]
    public Material fireSwordMat;
    public Material airSwordMat;
    public Material waterSwordMat;
    public Material stoneSwordMat;

    [Header("Current Game Status")]
    public GlobalHelpers.GAMESTATUS _GAMESTATUS = GlobalHelpers.GAMESTATUS.DEBUG;

    [Header("Shooter Sprites")]
    public Sprite arrowShooter;
    public Sprite fireballShooter;

    [Header("Item Sprites")]
    public Sprite heartSprite;
    public Sprite errorSprite;
    public Sprite swordSprite;
    public Sprite legArmour;
    public Sprite chestArmour;
    public Sprite bowItem;
    public Sprite helmetItem;
    public Sprite fireArrowItem;
    public Sprite stoneArrowItem;
    public Sprite airArrowItem;
    public Sprite waterArrowItem;
    public Sprite poisonArrowItem;
    public Sprite standardArrowItem;
    public Sprite pistolItem;
    public Sprite heavyPistolItem;
    public Sprite machineGunItem;
    public Sprite shotgunItem;
    public Sprite revolverItem;
    public Sprite sniperItem;
    public Sprite trackerRocketLauncherItem;
    public Sprite rocketLauncherItem;
    public Sprite NoItem;

    //Images for each of the Elemental Resistances
    [Header("Images for each Elemental Resistances")]
    public Sprite AirResistanceImage;
    public Sprite WaterResistanceImage;
    public Sprite StoneResistanceImage;
    public Sprite FireResistanceImage;
    public Sprite NoResistaceImage;


    //Arrow Sprites
    [Header("Arrow Sprites")]
    public Sprite arrowFireArrowSprite;
    public Sprite arrowWaterArrowSprite;
    public Sprite arrowStoneArrowSprite;
    public Sprite arrowAirArrowSprite;
    public Sprite arrowPoisonSprite;
    public Sprite basicArrowSprite;

    [Header("Plasma Machine Gun Sprites")]
    public Sprite plasmaMachineGunRight;
    public Sprite plasmaMachineGunUp;

    [Header("Plasma Shot Gun Sprites")]
    public Sprite plasmaShotGunRight;
    public Sprite plasmaShotGunUp;

    [Header("Light Pistol Sprites")]
    public Sprite lightPistolGunRight;
    public Sprite lightPistolGunUp;

    [Header("Heavy Pistol Sprites")]
    public Sprite heavyPistolGunRight;
    public Sprite heavyPistolGunUp;

    [Header("Heavy Revolver Sprites")]
    public Sprite heavyRevolverGunRight;
    public Sprite heavyRevolverGunUp;

    [Header("Guns")]
    public GameObject heavyPistol;
    public GameObject lightPistol;
    public GameObject shotGun;
    public GameObject plasmaMachineGun;
    public GameObject rocketLauncherPlasmaGun;
    public GameObject sniperRifle;

    [Header("Swords")]
    public GameObject ironSword;

    [Header("Arrow Particles")]
    public GameObject arrowFireParticles;
    public GameObject arrowWaterParticles;
    public GameObject arrowStoneParticles;
    public GameObject arrowAirParticles;
    public GameObject arrowPoisonParticles;

    [Header("Laser Line Types")]
    public LineRenderer laserBasic;
    public LineRenderer laserFire;

    [Header("Laser Projectiles Types")]
    public GameObject laserProjectileBasic;
    public GameObject laserProjectileFire;
    public GameObject laserProjectileSmall;
    public GameObject rocketProjectile;
    public GameObject sniperProjectile;

    [Header("Arrow Types")]
    public GameObject arrowFire;
    public GameObject arrowWater;
    public GameObject arrowStone;
    public GameObject arrowAir;
    public GameObject arrowPoison;
    public GameObject arrowBasic;

    [Header("Firing Objects Types")]
    public GameObject fireBall;

    [Header("Elemental Particle Effects")]
    public GameObject fireElementalEffectPrefab;
    public GameObject waterElementalEffectPrefab;
    public GameObject stoneElementalEffectPrefab;
    public GameObject airElementalEffectPrefab;
    public GameObject poisonElementalEffectPrefab;

    [Header("Random Particle Effects")]
    public GameObject pickUpParticles;
    public GameObject explosiveParticles;
    public GameObject bloodEffect;
    public GameObject harvestEffect;
    public GameObject deathEffect;
    public GameObject laserDeSpawnEffect;
    public GameObject healEffect;

    [Header("Empty String")]
    public string EmptyString = "";

    /// <summary>
    /// Armour States Strings
    /// </summary>
    [Header("Armour States Strings")]
    public string Defence = "Damage Reduction";
    public string SpeedDecrease = "Speed Decrease";
    public string SpeedIncrease = "Speed Increase";
    public string PierceDefence = "Pierce Damage Reduction";
    public string ElementalResistance = "Elemental Resistance";

    /// <summary>
    /// Weapon States Strings
    /// </summary>
    [Header("Weapon States Strings")]
    public string Damage = "Damage";
    public string PierceDamage = "Pierce Damage";
    public string ElementalDamage = "Elemental Damage";
}