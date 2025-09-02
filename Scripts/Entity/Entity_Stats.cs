using System.Data;
using UnityEditor.Timeline;
using UnityEngine;
using UnityEngine.Rendering;

public class Entity_Stats : MonoBehaviour
{
    public Stat maxHealth;
    public Stat_MajorGroup major;
    public Stat_OffenseGroup offense;
    public Stat_DefenceGroup defence;

    public float GetElementalDamage(out ElementType element, float scaleFactor = 1)
    {
        float fireDamage = offense.fireDamage.GetValue();
        float iceDamage = offense.iceDamage.GetValue();
        float lightningDamage = offense.lightningDamage.GetValue();
        float bonusElementalDamage = major.intelligence.GetValue(); //Bonus elemental damage from intelligence +1 per INT

        float highestDamage = fireDamage;
        element = ElementType.Fire;

        if (iceDamage > highestDamage)
        {
            highestDamage = iceDamage;
            element = ElementType.Ice;
        }

        if (lightningDamage > highestDamage)
        {
            highestDamage = lightningDamage;
            element = ElementType.Lightning;
        }

        if (highestDamage <= 0)
        {
            element = ElementType.None;
            return 0;
        }

        float bonusFire = (fireDamage == highestDamage) ? 0 : fireDamage * 0.5f;
        float bonusIce = (iceDamage == highestDamage) ? 0 : iceDamage * 0.5f;
        float bonuslightning = (lightningDamage == highestDamage) ? 0 : lightningDamage * 0.5f;

        float weakerElementsDamage = bonusFire + bonusIce + bonuslightning;
        float finalDamage = highestDamage + weakerElementsDamage + bonusElementalDamage;

        return finalDamage * scaleFactor;
    }

    public float GetElementalResistence(ElementType element)
    {
        float baseResistence = 0;
        float bonusResistence = major.intelligence.GetValue() * 0.5f; //Bonus resistence  from Intelligence: +0.5% per INT

        switch (element)
        {
            case ElementType.Fire:
                baseResistence = defence.fireRes.GetValue();
                break;

            case ElementType.Ice:
                baseResistence = defence.iceRes.GetValue();
                break;

            case ElementType.Lightning:
                baseResistence = defence.lightningRes.GetValue();
                break;
        }

        float resistence = baseResistence + bonusResistence;
        float resistenceCap = 75f; //Resistence will be capped at 75%
        float finalResistence = Mathf.Clamp(resistence, 0, resistenceCap) / 100;

        return finalResistence;
    }

    public float GetPhysicalDamage(out bool isCrit, float scaleFactor = 1)
    {
        float baseDamage = offense.damage.GetValue();
        float bonusDamage = major.strength.GetValue();
        float totalBaseDamage = baseDamage + bonusDamage;  
        
        float baseCritChance = offense.critChance.GetValue();
        float bonusCritChance = major.agility.GetValue() * .3f; //Bonus crit chance from Agility: +0.3% per AGI
        float critChance = baseCritChance + bonusCritChance;

        float baseCritPower = offense.critPower.GetValue();
        float bonusCritPower = major.strength.GetValue() * 5f; //Bonus crit chance from Strength: +0.5% per STR
        float critPower = (baseCritPower + bonusCritPower) / 100; //Total crit power as multiplier (e.g. 150/100 = 1.5f multiplier

        isCrit = Random.Range(0, 100) < critChance;
        float finalDamage = isCrit ? totalBaseDamage * critPower : totalBaseDamage;

        return finalDamage * scaleFactor;
    }

    public float GetArmourMitigation(float armourReduction)
    {
        float baseArmour = defence.armour.GetValue();
        float bonusArmour = major.vitality.GetValue(); // Bonus armour from Strength: +1 per VIT
        float totalArmour = baseArmour + bonusArmour;

        float reductionMultiplier = Mathf.Clamp(1 - armourReduction, 0, 1);
        float effectiveArmour = totalArmour * reductionMultiplier;

        float mitigation = effectiveArmour / (effectiveArmour + 100);
        float mitigationCap = 0.85f; //Max mitigation will be capped at 85%

        float finalMitigation = Mathf.Clamp(mitigation, 0, mitigationCap);

        return finalMitigation;
    }

    public float GetArmourReduction()
    {
        //Total armour reduction  as multiplier (e.g. 30/100 = 0.3f multiplier
        float finalReduction = offense.armourReduction.GetValue();

        return finalReduction;
    }

    public float GetEvasion()
    {
        float baseEvasion = defence.evasion.GetValue();
        float bonusEvasion = major.agility.GetValue() * 0.5f;

        float totalEvasion = baseEvasion + bonusEvasion;
        float evasionCap = 85f; //Evasion will be capped at 85%

        float finalEvasion = Mathf.Clamp(totalEvasion, 0, evasionCap);

        return finalEvasion;
    }

    public float GetMaxHealth()
    {
        float baseMaxHealth = maxHealth.GetValue();
        float bonusHaxHealth = major.vitality.GetValue() * 5;

        float finalMaxHealth = baseMaxHealth + bonusHaxHealth;

        return finalMaxHealth;
    }    
}
