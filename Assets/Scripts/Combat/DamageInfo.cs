using UnityEngine;

namespace InTheCage.ActionPrototype.Combat
{
    public struct DamageInfo
    {
        public GameObject Instigator;
        public float Damage;
        public Vector3 HitPoint;
        public Vector3 HitNormal;
        public float HitStopDuration;
        public float StaggerDuration;
        public Vector3 Knockback;
    }
}

