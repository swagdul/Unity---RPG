using System.Collections;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class Entity_StatusHandler : MonoBehaviour
{
    private Entity entity;  
    private Entity_VFX entityVfx;
    private Entity_Stats entityStats;
    private Entity_Health entityHealth;
    private ElementType currentEffect = ElementType.None;

    [Header("Electrify Effect Details")]
    [SerializeField] private GameObject lightningStrikeVfx;
    [SerializeField] private float currentCharge;
    [SerializeField] private float maximumCharge = 1;
    private Coroutine electrifyCo;
    


    private void Awake()
    {  
        entity = GetComponent<Entity>();
        entityHealth = GetComponent<Entity_Health>();   
        entityStats = GetComponent<Entity_Stats>();
        entityVfx = GetComponent<Entity_VFX>();
    }

    public void ApplyElectrifiedEffect(float duration, float damage, float charge)
    {
        float lightningResistence = entityStats.GetElementalResistence(ElementType.Lightning);
        float finalCharge = charge * (1 - lightningResistence);
        currentCharge = currentCharge + finalCharge;

        if (currentCharge < maximumCharge)
        {
            DoLightningStrike(damage);
            StopElectrifyEffect();
            return;
        }

        if (electrifyCo != null)
            StopCoroutine(electrifyCo);

        electrifyCo = StartCoroutine(ElectrifyEffectCo(duration));
    }

    private void StopElectrifyEffect()
    {
        currentEffect = ElementType.None;
        currentCharge = 0;
        entityVfx.StopAllVfx();
    }

    private void DoLightningStrike(float damage)
    {
        Instantiate(lightningStrikeVfx, transform.position, Quaternion.identity);
        entityHealth.ReduceHp(damage);
    }

    private IEnumerator ElectrifyEffectCo(float duration)
    {
        currentEffect = ElementType.Lightning;
        entityVfx.PlayOnStatusVfx(duration, ElementType.Lightning);

        yield return new WaitForSeconds(duration);
    }

    public void ApplyBurnedEffect(float duration, float fireDamage)
    {
        float fireResistence = entityStats.GetElementalResistence(ElementType.Fire);
        float finalDamage = fireDamage * (1 - fireResistence);

        StartCoroutine(BurnedEffectCo(duration, finalDamage));
    }

    private IEnumerator BurnedEffectCo(float duration, float totalDamage)
    {
        currentEffect = ElementType.Fire;
        entityVfx.PlayOnStatusVfx(duration, ElementType.Fire);

        int ticksPerseocnd = 2;
        int tickCount = Mathf.RoundToInt(ticksPerseocnd * duration);

        float damagePerTick = totalDamage / tickCount;
        float tickInterval = 1f / ticksPerseocnd;

        for (int i = 0; i < tickCount; i++)
        {
            entityHealth.ReduceHp(damagePerTick);
            yield return new WaitForSeconds(tickInterval);
        }

        currentEffect = ElementType.None; 
    }

    public void ApplyChilledEffect(float duration, float slowMultiplier)
    {
        float iceResistence = entityStats.GetElementalResistence(ElementType.Ice);
        float finalDuration = duration * (1 - iceResistence);

        StartCoroutine(ChilledEffectCo(finalDuration, slowMultiplier));
    }

    private IEnumerator ChilledEffectCo(float duration, float slowMultiplier)
    {
        entity.SlowDownEntity(duration, slowMultiplier);
        currentEffect = ElementType.Ice;
        entityVfx.PlayOnStatusVfx(duration, ElementType.Ice);

        yield return new WaitForSeconds(duration);

        currentEffect = ElementType.None;    
    }    

    public bool CanBeApplied(ElementType element)
    {
        if (element == ElementType.Lightning && currentEffect == ElementType.Lightning)
            return true;

        return currentEffect == ElementType.None;
    }
}
