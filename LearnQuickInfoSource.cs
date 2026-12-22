using System;
using System.ComponentModel.Composition;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.VisualStudio.Language.Intellisense;
using Microsoft.VisualStudio.Language.StandardClassification;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Text;
using Microsoft.VisualStudio.Text.Adornments;
using Microsoft.VisualStudio.Text.Outlining;
using Microsoft.VisualStudio.Utilities;
using vs_md_extension_buddy.Core;

namespace vs_md_extension_buddy
{
    [Export(typeof(IAsyncQuickInfoSourceProvider))]
    [Name("Learn QuickInfo Source")]
    [ContentType("vs-markdown")]
    [Order]
    internal sealed class LearnQuickInfoSourceProvider : IAsyncQuickInfoSourceProvider
    {
        [Import]
        internal IOutliningManagerService OutliningManagerService { get; set; }

        public IAsyncQuickInfoSource TryCreateQuickInfoSource(ITextBuffer buffer)
        {
            return buffer.Properties.GetOrCreateSingletonProperty(
                typeof(LearnQuickInfoSource),
                () => new LearnQuickInfoSource(buffer, OutliningManagerService));
        }
    }

    /// <summary>
    /// Shows a preview of collapsed Learn sections (up to 20 lines) when
    /// the user hovers over the start line of a collapsed region.
    /// </summary>
    internal sealed class LearnQuickInfoSource : IAsyncQuickInfoSource
    {
        private readonly ITextBuffer _buffer;
        private readonly IOutliningManagerService _outliningManagerService;
        private const int MaxPreviewLines = 20;

        public LearnQuickInfoSource(ITextBuffer buffer, IOutliningManagerService outliningManagerService)
        {
            _buffer = buffer;
            _outliningManagerService = outliningManagerService;
        }

        public async Task<QuickInfoItem> GetQuickInfoItemAsync(
            IAsyncQuickInfoSession session,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var snapshot = _buffer.CurrentSnapshot;
            var triggerPoint = session.GetTriggerPoint(snapshot);
            if (!triggerPoint.HasValue)
                return null;

            var line = triggerPoint.Value.GetContainingLine();
            var parsed = LearnSnapshot.For(snapshot);
            cancellationToken.ThrowIfCancellationRequested();
            var section = parsed.Sections.FirstOrDefault(s => s.StartLine == line.LineNumber);
            if (section == null || section.FoldEndLine <= section.StartLine)
                return null;

            await ThreadHelper.JoinableTaskFactory.SwitchToMainThreadAsync(cancellationToken);
            if (_buffer.CurrentSnapshot != snapshot || session.TextView.IsClosed)
                return null;
            var manager = _outliningManagerService.GetOutliningManager(session.TextView);
            if (manager == null || !manager.GetCollapsedRegions(line.ExtentIncludingLineBreak)
                .Any(r => r.Extent.GetSpan(snapshot).Start == line.End))
                return null;

            // Build preview content
            cancellationToken.ThrowIfCancellationRequested();
            string typeLabel = GetTypeLabel(section.Type);
            string previewText = BuildPreview(parsed.Lines, section);

            var content = new ContainerElement(
                ContainerElementStyle.Stacked,
                new ClassifiedTextElement(
                    new ClassifiedTextRun(
                        PredefinedClassificationTypeNames.Keyword,
                        $"{typeLabel}: {section.Name}",
                        ClassifiedTextRunStyle.Bold)),
                new ClassifiedTextElement(
                    new ClassifiedTextRun(
                        PredefinedClassificationTypeNames.String,
                        previewText)));

            var applicableSpan = snapshot.CreateTrackingSpan(
                line.Extent, SpanTrackingMode.EdgeInclusive);

            return new QuickInfoItem(applicableSpan, content);
        }

        private static string GetTypeLabel(SectionType type)
        {
            switch (type)
            {
                case SectionType.Moniker: return "Moniker Range";
                case SectionType.Zone: return "Zone Pivot";
                case SectionType.Tab: return "Tab";
                default: return type.ToString();
            }
        }

        private static string BuildPreview(System.Collections.Generic.IReadOnlyList<string> lines, LearnSection section)
        {
            int totalLines = section.EndLine - section.StartLine + 1;
            int linesToShow = Math.Min(totalLines, MaxPreviewLines);
            var previewLines = new System.Collections.Generic.List<string>(linesToShow + 1);

            for (int i = section.StartLine; i < section.StartLine + linesToShow && i <= section.EndLine && i < lines.Count; i++)
            {
                previewLines.Add(lines[i]);
            }

            if (totalLines > MaxPreviewLines)
                previewLines.Add($"... ({totalLines - MaxPreviewLines} more lines)");

            return string.Join(Environment.NewLine, previewLines);
        }

        public void Dispose() { }
    }
}
