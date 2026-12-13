using UnityEngine;
using UnityEngine.Audio;

namespace KadenZombie8.BIMOS.ImpactProperties
{
    [CreateAssetMenu(fileName = "Material", menuName = "BIMOS/Material")]
    public class CollisionMaterial : ScriptableObject
    {
        public AudioResource CollisionSound;
    }
}
