using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace TicTacToe.UI
{
    /// <summary>
    /// Controls the Main Menu UI
    /// Handles navigation between menu and settings
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [Header("UI Panels")]
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject settingsPanel;

        [Header("Main Menu Buttons")]
        [SerializeField] private Button playButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button quitButton;

        [Header("Settings Panel Buttons")]
        [SerializeField] private Button backButton;

        void Start()
        {
            SetupButtons();
            ShowMainMenu();
            ConfigurePlatformSpecificUI();
        }

        /// <summary>
        /// Sets up button listeners
        /// </summary>
        private void SetupButtons()
        {
            if (playButton != null)
                playButton.onClick.AddListener(OnPlayClicked);

            if (settingsButton != null)
                settingsButton.onClick.AddListener(OnSettingsClicked);

            if (quitButton != null)
                quitButton.onClick.AddListener(OnQuitClicked);

            if (backButton != null)
                backButton.onClick.AddListener(OnBackClicked);
        }

        /// <summary>
        /// Configures UI based on platform using conditional compilation
        /// </summary>
        private void ConfigurePlatformSpecificUI()
        {
            #if UNITY_WEBGL
            // Hide Quit button on WebGL as it doesn't make sense in a browser
            if (quitButton != null)
            {
                quitButton.gameObject.SetActive(false);
            }
            #endif

            #if UNITY_ANDROID || UNITY_IOS
            // Mobile-specific adjustments can go here
            // For example: larger button sizes, touch-friendly spacing
            Debug.Log("Running on Mobile platform");
            #endif

            #if UNITY_STANDALONE
            // Desktop-specific features
            Debug.Log("Running on Standalone platform");
            #endif
        }

        /// <summary>
        /// Shows the main menu panel
        /// </summary>
        private void ShowMainMenu()
        {
            if (mainMenuPanel != null)
                mainMenuPanel.SetActive(true);

            if (settingsPanel != null)
                settingsPanel.SetActive(false);
        }

        /// <summary>
        /// Shows the settings panel
        /// </summary>
        private void ShowSettings()
        {
            if (mainMenuPanel != null)
                mainMenuPanel.SetActive(false);

            if (settingsPanel != null)
                settingsPanel.SetActive(true);
        }

        /// <summary>
        /// Handle Play button click
        /// </summary>
        private void OnPlayClicked()
        {
            // Load the game scene
            SceneManager.LoadScene("GameScene");
        }

        /// <summary>
        /// Handle Settings button click
        /// </summary>
        private void OnSettingsClicked()
        {
            ShowSettings();
        }

        /// <summary>
        /// Handle Back button click
        /// </summary>
        private void OnBackClicked()
        {
            ShowMainMenu();
        }

        /// <summary>
        /// Handle Quit button click
        /// </summary>
        private void OnQuitClicked()
        {
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }
    }
}
