using System;
using System.Collections.Generic;
using UnityEngine;

public class ParticleInstancer : MonoBehaviour
{
    [Serializable]
    private class ParticleRef
    {
        [SerializeField, Tooltip("The name of this particle effect (for referencing)")]
        private string m_name;
        [SerializeField, HideInInspector] private int m_nameHash;
        [SerializeField, Tooltip("The particle effect you want to play.")]
        private ParticleSystem m_particleEffect;
        [SerializeField, Tooltip("Where the above particle should normal be spawned in.")]
        private Transform m_defaultLocation;

        public string Name => m_name;
        public int NameHash => m_nameHash;
        public bool IsNull => m_particleEffect == null;

        public void PlayParticle(Transform location = null)
        {
            ParticleSystem newInst = Instantiate(m_particleEffect);
            newInst.transform.SetParent(location != null ? location : m_defaultLocation, false);
            newInst.Play();
        }

        public void CalculateNameHash()
        {
            m_nameHash = m_name.GetHashCode();
        }
    }

    [SerializeField]
    private ParticleRef[] m_particles;

    private void Start()
    {
        foreach (ParticleRef particle in m_particles)
        {
            particle.CalculateNameHash();
        }
    }

    public void PlayParticle(string effectName, Transform location = null)
    {
        if (m_particles.Length == 0)
            return;

        ParticleRef[] foundParticles;
        if (int.TryParse(effectName, out int index))
        {
            if (index >= m_particles.Length)
            {
                Debug.LogError($"Index Out Of Range Exception: The given index '{index}' is outside the bounds of the particle instancer array!", this);
                return;
            }

            foundParticles = new ParticleRef[1] { m_particles[index] };
        }
        else
        {
            int nameHash = effectName.GetHashCode();
            int count = m_particles.Length;
            List<ParticleRef> matching = new(count);
            for (int i = 0; i < count; i++)
            {
                if (m_particles[i].NameHash == nameHash)
                {
                    matching.Add(m_particles[i]);
                    break;
                }
            }
            foundParticles = matching.ToArray();
        }

        if (foundParticles.Length == 0)
        {
            Debug.LogError($"No particles found with name or index '{effectName}', hash '{effectName.GetHashCode()}'. Please make sure you're referencing the correct particle instancer and that your name or index is valid.", this);
            return;
        }

        foreach (ParticleRef particle in foundParticles)
            particle.PlayParticle(location);
    }

    //this function is here to faciliate unityevents being very very limited in the parameters they pass which is stupid and dumb, let me pass 30000 params if that is what i please.
    public void PlayParticleWraper(string effectName)
    {
        PlayParticle(effectName, null);
    }
}
