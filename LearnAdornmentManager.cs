using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Editor;
using Microsoft.VisualStudio.Utilities;
using vs_md_extension_buddy.Core;

namespace vs_md_extension_buddy
{
    #region Adornment layer definition

    internal static class LearnAdornmentLayerDefinition
    {
        [Export(typeof(AdornmentLayerDefinition))]
        [Name(LearnAdornmentManager.LayerName)]
        [Order(Before = PredefinedAdornmentLayers.Selection)]
        internal static AdornmentLayerDefinition LayerDefinition = null;
    }

    #endregion

    #region Provider

    [Export(typeof(IWpfTextViewCreationListener))]
    [ContentType("vs-markdown")]
    [TextViewRole(PredefinedTextViewRoles.Document)]
    internal sealed class LearnAdornmentManagerProvider : IWpfTextViewCreationListener
    {
        public void TextViewCreated(IWpfTextView textView)
        {
            textView.Properties.GetOrCreateSingletonProperty(
                typeof(LearnAdornmentManager),
                () => new LearnAdornmentManager(textView));
        }
    }

    #endregion

    /// <summary>
    /// Draws translucent background rectangles behind Learn sections
    /// (moniker=blue, zone=green, tab=pink) on an adornment layer.
    /// </summary>
    internal sealed class LearnAdornmentManager : IDisposable
    {
        internal const string LayerName = "LearnSectionHighlight";

        private static readonly Dictionary<SectionType, Color> SectionColors = new Dictionary<SectionType, Color>
        {
            { SectionType.Moniker, Color.FromRgb(100, 149, 237) }, // Cornflower blue
            { SectionType.Zone,    Color.FromRgb(60, 179, 113) },  // Medium sea green
            { SectionType.Tab,     Color.FromRgb(205, 92, 92) },   // Indian red
        };

        private readonly IWpfTextView _view;
        private readonly IAdornmentLayer _layer;
        private bool _disposed;

        public LearnAdornmentManager(IWpfTextView view)
        {
            _view = view;
            _layer = view.GetAdornmentLayer(LayerName);

            _view.LayoutChanged += OnLayoutChanged;
            _view.Closed += OnViewClosed;
            LearnOptionPage.SettingsChanged += OnSettingsChanged;

            UpdateAdornments();
        }

        private void OnLayoutChanged(object sender, TextViewLayoutChangedEventArgs e)
        {
            UpdateAdornments();
        }

        private void OnSettingsChanged(object sender, EventArgs e)
        {
            UpdateAdornments();
        }

        private void OnViewClosed(object sender, EventArgs e)
        {
            Dispose();
        }

        private void UpdateAdornments()
        {
            if (_disposed || _view.IsClosed) return;
            var viewLines = _view.TextViewLines;
            if (viewLines == null || !viewLines.IsValid) return;

            _layer.RemoveAllAdornments();

            var page = vs_md_extension_buddyPackage.Instance?.GetDialogPage(typeof(LearnOptionPage)) as LearnOptionPage;
            if (page == null || !page.EnableDecorations || viewLines.Count == 0)
                return;

            var snapshot = _view.TextSnapshot;
            var sections = LearnSnapshot.For(snapshot).Sections;
            int first = viewLines.FirstVisibleLine.Start.GetContainingLine().LineNumber;
            int last = viewLines.LastVisibleLine.Start.GetContainingLine().LineNumber;
            foreach (var section in sections)
            {
                if (section.StartLine > last) break;
                if (section.EndLine < first) continue;
                if (!SectionColors.TryGetValue(section.Type, out var color))
                    continue;

                DrawSectionBackground(section, color, page.DecorationOpacity);
            }
        }

        private void DrawSectionBackground(LearnSection section, Color color, double opacity)
        {
            var brush = new SolidColorBrush(color);
            brush.Freeze();
            foreach (var line in _view.TextViewLines)
            {
                if (line.Bottom <= _view.ViewportTop || line.Top >= _view.ViewportBottom) continue;
                int number = line.Start.GetContainingLine().LineNumber;
                if (number > section.EndLine) break;
                if (number < section.StartLine)
                    continue;

                var rect = new Rectangle
                {
                    Width = Math.Max(_view.ViewportWidth, line.Width),
                    Height = line.Height,
                    Fill = brush,
                    Opacity = opacity,
                    IsHitTestVisible = false,
                };

                Canvas.SetLeft(rect, _view.ViewportLeft);
                Canvas.SetTop(rect, line.Top);

                _layer.AddAdornment(
                    AdornmentPositioningBehavior.TextRelative,
                    line.Extent,
                    null,
                    rect,
                    null);
            }
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _disposed = true;
                _view.LayoutChanged -= OnLayoutChanged;
                _view.Closed -= OnViewClosed;
                LearnOptionPage.SettingsChanged -= OnSettingsChanged;
                _layer.RemoveAllAdornments();
            }
        }
    }
}
