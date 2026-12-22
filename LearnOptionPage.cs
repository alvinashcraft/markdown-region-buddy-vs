using System.ComponentModel;
using Microsoft.VisualStudio.Shell;

namespace vs_md_extension_buddy
{
    /// <summary>
    /// Options page for Markdown Region Buddy, accessible via Tools → Options.
    /// </summary>
    public class LearnOptionPage : DialogPage
    {
        [Category("Markdown Region Buddy")]
        [DisplayName("Enable Decorations")]
        [Description("Enable background colors for different section types")]
        public bool EnableDecorations { get; set; } = false;

        private double _decorationOpacity = 0.05;

        [Category("Markdown Region Buddy")]
        [DisplayName("Decoration Opacity")]
        [Description("Opacity for section background colors (0.01-0.3)")]
        public double DecorationOpacity
        {
            get => _decorationOpacity;
            set => _decorationOpacity = double.IsNaN(value) ? 0.05 : System.Math.Max(0.01, System.Math.Min(0.3, value));
        }

        /// <summary>
        /// Fired when settings are applied from the Options dialog or toggled via command.
        /// </summary>
        public static event System.EventHandler SettingsChanged;

        protected override void OnApply(PageApplyEventArgs e)
        {
            base.OnApply(e);
            SettingsChanged?.Invoke(this, System.EventArgs.Empty);
        }

        /// <summary>
        /// Raise the settings changed event from outside the dialog (e.g., toggle command).
        /// </summary>
        internal static void RaiseSettingsChanged()
        {
            SettingsChanged?.Invoke(null, System.EventArgs.Empty);
        }
    }
}
