using UnityEngine;
using System;
using Unity.VisualScripting;

[Serializable]
public class Stat_OffenseGroup
{
    //Physical
    public Stat damage;
    public Stat critPower;
    public Stat critChance;
    public Stat armourReduction;

    //Elemental
    public Stat fireDamage;
    public Stat iceDamage;
    public Stat lightningDamage;
}
