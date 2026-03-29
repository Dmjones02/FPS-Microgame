using Unity.FPS.Game;
using Unity.FPS.Gameplay;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Unity.FPS.UI
{
    public class PlayerHealthBar : MonoBehaviour
    {
        [Tooltip("Image component dispplaying current health")]
        public Image HealthFillImage;

        [Tooltip("Text displaying current health value")]
        public TMP_Text HealthNumberText;

        Health m_PlayerHealth;

        void Start()
        {
            PlayerCharacterController playerCharacterController =
                GameObject.FindFirstObjectByType<PlayerCharacterController>();
            DebugUtility.HandleErrorIfNullFindObject<PlayerCharacterController, PlayerHealthBar>(
                playerCharacterController, this);

            m_PlayerHealth = playerCharacterController.GetComponent<Health>();
            DebugUtility.HandleErrorIfNullGetComponent<Health, PlayerHealthBar>(m_PlayerHealth, this,
                playerCharacterController.gameObject);
        }

        void Update()
        {
            float currentHealth = m_PlayerHealth.CurrentHealth;
            float maxHealth = m_PlayerHealth.MaxHealth;

            HealthFillImage.fillAmount = currentHealth / maxHealth;

            if (HealthNumberText != null)
            {
                HealthNumberText.text = currentHealth.ToString("0"); //to add denominator ->    + " / " + maxHealth.ToString("0");
            }
        }
    }
}