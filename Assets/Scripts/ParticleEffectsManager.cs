using UnityEngine;
using UnityEngine.UI;

//THIS CODE WAS FULLY GENERATED USING CHAT GPT 6.2

public class ParticleEffectsManager : MonoBehaviour
{
    [System.Serializable]
    public class ParticleEffect
    {
        public string effectName;
        public GameObject particleObject;
        public Sprite[] activeBackgrounds;
    }

    [Header("Background")]
    [SerializeField] private Image backgroundImage;

    [Header("Particle Effects")]
    [SerializeField] private ParticleEffect[] particleEffects;

    private void LateUpdate()
    {
        UpdateEffects();
    }

    private void UpdateEffects()
    {
        if (backgroundImage == null ||
            particleEffects == null)
            return;

        foreach (ParticleEffect effect in particleEffects)
        {
            if (effect == null ||
                effect.particleObject == null)
                continue;

            bool showEffect = false;

            // Check if the background is visible.
            if (backgroundImage.isActiveAndEnabled &&
                backgroundImage.sprite != null &&
                backgroundImage.color.a > 0f &&
                effect.activeBackgrounds != null)
            {
                // Check if this background requires the effect.
                foreach (Sprite background in effect.activeBackgrounds)
                {
                    if (backgroundImage.sprite == background)
                    {
                        showEffect = true;
                        break;
                    }
                }
            }

            // Only change the state when necessary.
            if (effect.particleObject.activeSelf != showEffect)
            {
                effect.particleObject.SetActive(showEffect);
            }
        }
    }
}