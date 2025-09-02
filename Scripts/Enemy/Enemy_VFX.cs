using UnityEngine;

public class Enemy_VFX : Entity_VFX
{
    [Header("Counter Attack Window")]
    [SerializeField] private GameObject attackalert;

    public void EnableAttackAlert(bool enable)
    {
        if (attackalert == null) return;

        attackalert.SetActive(enable);
    }
    
}
