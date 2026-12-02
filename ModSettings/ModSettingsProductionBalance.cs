using Game.Input;
using Game.Settings;
using Game.UI;

namespace ChangeCompany
{
    /// <summary>
    /// The production balance settings for this mod.
    /// </summary>
    public partial class ModSettings
    {
        // Production balance activation key action name.
        public const string ProductionBalanceActivationKeyActionName = "ProductionBalanceActivationKey";

        /// <summary>
        /// Set default values for production balance settings.
        /// </summary>
        private void SetDefaultsProductionBalance()
        {
            ProductionBalanceEnabledIndustrial                  = false;
            ProductionBalanceEnabledOffice                      = false;
            
            ProductionBalanceCheckIntervalIndustrial            = 10;
            ProductionBalanceCheckIntervalOffice                = 10;
            
            ProductionBalanceMinimumCompaniesIndustrial         = 50;
            ProductionBalanceMinimumCompaniesOffice             = 15;
            
            ProductionBalanceMinimumStandardDeviationIndustrial = 80;
            ProductionBalanceMinimumStandardDeviationOffice     = 80;
            
            ProductionBalanceMaximumCompanyProductionIndustrial = 50;
            ProductionBalanceMaximumCompanyProductionOffice     = 50;

            ProductionBalanceHideActivationButton               = false;
            ResetKeyBindings();
            
            ProductionBalancePanelVisible                       = false;
            ProductionBalancePanelPositionX                     = 175;
            ProductionBalancePanelPositionY                     = 55;
        }

        // General description for production balance.
        [SettingsUISection(TabProductionBalance, "")]
        [SettingsUIMultilineText]
        public string ProductionBalanceGeneralDescription => Translation.Get(UITranslationKey.SettingProductionBalanceGeneralDescription);

        // Whether or not production balance is enabled, for industrial.
        private bool _productionBalanceEnabledIndustrial;
        [SettingsUISection(TabProductionBalance, "")]
        public bool ProductionBalanceEnabledIndustrial
        {
            get => _productionBalanceEnabledIndustrial;
            set { _productionBalanceEnabledIndustrial = value; SetProductionBalanceNextCheckIndustrial(); Save(); }
        }

        // Whether or not production balance is enabled, for office.
        private bool _productionBalanceEnabledOffice;
        [SettingsUISection(TabProductionBalance, "")]
        public bool ProductionBalanceEnabledOffice
        {
            get => _productionBalanceEnabledOffice;
            set { _productionBalanceEnabledOffice = value; SetProductionBalanceNextCheckOffice(); Save(); }
        }

        // Interval in minutes between production balance checks, for industrial.
        private const float MinInterval = 1f;
        private const float MaxInterval = 60f;
        private int _productionBalanceCheckIntervalIndustrial;
        [SettingsUISection(TabProductionBalance, "")]
        [SettingsUISlider(min = MinInterval, max = MaxInterval, step = 1f, scalarMultiplier = 1f, unit = Unit.kInteger)]
        public int ProductionBalanceCheckIntervalIndustrial
        {
            get => _productionBalanceCheckIntervalIndustrial;
            set { _productionBalanceCheckIntervalIndustrial = value; SetProductionBalanceNextCheckIndustrial(); Save(); }
        }

        // Interval in minutes between production balance checks, for office.
        private int _productionBalanceCheckIntervalOffice;
        [SettingsUISection(TabProductionBalance, "")]
        [SettingsUISlider(min = MinInterval, max = MaxInterval, step = 1f, scalarMultiplier = 1f, unit = Unit.kInteger)]
        public int ProductionBalanceCheckIntervalOffice
        {
            get => _productionBalanceCheckIntervalOffice;
            set { _productionBalanceCheckIntervalOffice = value; SetProductionBalanceNextCheckOffice(); Save(); }
        }

        // Minimum number of companies to allow production balance, for industrial.
        private int _productionBalanceMinimumCompaniesIndustrial;
        [SettingsUISection(TabProductionBalance, "")]
        [SettingsUISlider(min = 20f, max = 100f, step = 1f, scalarMultiplier = 1f, unit = Unit.kInteger)]
        public int ProductionBalanceMinimumCompaniesIndustrial
        {
            get => _productionBalanceMinimumCompaniesIndustrial;
            set { _productionBalanceMinimumCompaniesIndustrial = value; Save(); }
        }

        // Minimum number of companies to allow production balance, for office.
        private int _productionBalanceMinimumCompaniesOffice;
        [SettingsUISection(TabProductionBalance, "")]
        [SettingsUISlider(min = 5f, max = 50f, step = 1f, scalarMultiplier = 1f, unit = Unit.kInteger)]
        public int ProductionBalanceMinimumCompaniesOffice
        {
            get => _productionBalanceMinimumCompaniesOffice;
            set { _productionBalanceMinimumCompaniesOffice = value; Save(); }
        }

        // Minimum standard deviation percent of surpluses to allow production balance, for industrial.
        private const float MinStdDev = 10f;
        private const float MaxStdDev = 150f;
        private int _productionBalanceMinimumStandardDeviationIndustrial;
        [SettingsUISection(TabProductionBalance, "")]
        [SettingsUISlider(min = MinStdDev, max = MaxStdDev, step = 1f, scalarMultiplier = 1f, unit = Unit.kPercentage)]
        public int ProductionBalanceMinimumStandardDeviationIndustrial
        {
            get => _productionBalanceMinimumStandardDeviationIndustrial;
            set {_productionBalanceMinimumStandardDeviationIndustrial = value; Save(); }
        }

        // Minimum standard deviation percent of surpluses to allow production balance, for office.
        private int _productionBalanceMinimumStandardDeviationOffice;
        [SettingsUISection(TabProductionBalance, "")]
        [SettingsUISlider(min = MinStdDev, max = MaxStdDev, step = 1f, scalarMultiplier = 1f, unit = Unit.kPercentage)]
        public int ProductionBalanceMinimumStandardDeviationOffice
        {
            get => _productionBalanceMinimumStandardDeviationOffice;
            set { _productionBalanceMinimumStandardDeviationOffice = value; Save(); }
        }

        // Maximum production of the company as a percent of the city's production to allow production balance, for industrial.
        private const float MinMaxProd = 20f;
        private const float MaxMaxProd = 100f;
        private int _productionBalanceMaximumCompanyProductionIndustrial;
        [SettingsUISection(TabProductionBalance, "")]
        [SettingsUISlider(min = MinMaxProd, max = MaxMaxProd, step = 1f, scalarMultiplier = 1f, unit = Unit.kPercentage)]
        public int ProductionBalanceMaximumCompanyProductionIndustrial
        {
            get => _productionBalanceMaximumCompanyProductionIndustrial;
            set { _productionBalanceMaximumCompanyProductionIndustrial = value; Save(); }
        }

        // Maximum production of the company as a percent of the city's production to allow production balance, for office.
        private int _productionBalanceMaximumCompanyProductionOffice;
        [SettingsUISection(TabProductionBalance, "")]
        [SettingsUISlider(min = MinMaxProd, max = MaxMaxProd, step = 1f, scalarMultiplier = 1f, unit = Unit.kPercentage)]
        public int ProductionBalanceMaximumCompanyProductionOffice
        {
            get => _productionBalanceMaximumCompanyProductionOffice;
            set { _productionBalanceMaximumCompanyProductionOffice = value; Save(); }
        }

        // Whether or not to hide the activation button.
        private bool _productionBalanceHideActivationButton;
        [SettingsUISection(TabProductionBalance, "")]
        public bool ProductionBalanceHideActivationButton
        {
            get => _productionBalanceHideActivationButton;
            set { _productionBalanceHideActivationButton = value; UpdateProductionBalanceUISettingsIfLoaded(); Save(); }
        }

        // Activation key binding.
        // Default is Ctrl+Shift+B.
        private ProxyBinding _productionBalanceActivationKey;
        [SettingsUIKeyboardBinding(BindingKeyboard.B, ProductionBalanceActivationKeyActionName, ctrl: true, shift: true)]
        [SettingsUISection(TabProductionBalance, "")]
        public ProxyBinding ProductionBalanceActivationKey
        {
            get => _productionBalanceActivationKey;
            set { _productionBalanceActivationKey = value; UpdateProductionBalanceUISettingsIfLoaded(); Save(); }
        }

        // Production balance panel visibility.
        private bool _productionBalancePanelVisible;
        [SettingsUIHidden]
        public bool ProductionBalancePanelVisible
        {
            get => _productionBalancePanelVisible;
            set { _productionBalancePanelVisible = value; Save(); }
        }

        // Production balance panel position (in pixels).
        private int _productionBalancePanelPositionX;
        private int _productionBalancePanelPositionY;
        [SettingsUIHidden]
        public int ProductionBalancePanelPositionX
        {
            get => _productionBalancePanelPositionX;
            set { _productionBalancePanelPositionX = value; Save(); }
        }
        [SettingsUIHidden]
        public int ProductionBalancePanelPositionY
        {
            get => _productionBalancePanelPositionY;
            set { _productionBalancePanelPositionY = value; Save(); }
        }

        // Button to reset production balance settings.
        [SettingsUIButton()]
        [SettingsUISection(TabProductionBalance, "")]
        public bool ProductionBalanceReset
        {
            set { SetDefaultsProductionBalance(); UpdateProductionBalanceUISettingsIfLoaded(); }
        }

        /// <summary>
        /// Set production balance next check date/time for industrial.
        /// </summary>
        private void SetProductionBalanceNextCheckIndustrial()
        {
            // Settings must be loaded.
            // This prevents setting production balance next check date/time while initial defaults are being set and while settings are loading.
            if (_loaded)
            {
                _productionBalanceSystem.SetProductionBalanceNextCheckIndustrial();
            }
        }

        /// <summary>
        /// Set production balance next check date/time for office.
        /// </summary>
        private void SetProductionBalanceNextCheckOffice()
        {
            // Settings must be loaded.
            // This prevents setting production balance next check date/time while initial defaults are being set and while settings are loading.
            if (_loaded)
            {
                _productionBalanceSystem.SetProductionBalanceNextCheckOffice();
            }
        }

        /// <summary>
        /// Update production balance settings in UI if settings are loaded.
        /// </summary>
        private void UpdateProductionBalanceUISettingsIfLoaded()
        {
            // Settings must be loaded.
            // This prevents updating UI while initial defaults are being set and while settings are loading.
            if (_loaded)
            {
                _productionBalanceUISystem.UpdateProductionBalanceUISettings();
            }
        }
    }
}
