using BetterCards.Core;
using Godot;

namespace BetterCards.Modular;

internal sealed partial class ModularEditorOverlay
{
    private enum EditorSection { Basic, Cost, Keywords, Effects }

    private sealed record SectionDesign(EditorSection Key, string Title, string Shortcut, Color Accent, string IconPath);
    private sealed record SectionView(Button Header, PanelContainer Body, Label Summary);

    private static readonly SectionDesign[] SectionDesigns =
    [
        new(EditorSection.Basic, "基础信息与奖励", "基础", new("#D4AE79"), "M12 3 21 8 12 13 3 8Z M3 12l9 5 9-5 M3 16l9 5 9-5"),
        new(EditorSection.Cost, "费用与升级", "费用", new("#89B9D8"), "M14 2 4 14h7l-1 8 10-13h-7Z"),
        new(EditorSection.Keywords, "关键词与标签", "关键词", new("#99BC9D"), "M3 4h8l10 10-8 8L3 12Z M7 8h1"),
        new(EditorSection.Effects, "动作与被动效果", "动作", new("#BBA1CF"), "M6 6v12 M6 15c0-6 12-2 12-9 M6 3a2 2 0 1 0 .01 0Z M6 18a2 2 0 1 0 .01 0Z M18 3a2 2 0 1 0 .01 0Z")
    ];

    private readonly Dictionary<EditorSection, SectionView> _sections = new();
    private readonly Dictionary<EditorSection, Button> _sectionShortcuts = new();
    private readonly Dictionary<EditorSection, ImageTexture> _sectionIcons = new();
    private readonly HashSet<EditorSection> _expandedSections = [EditorSection.Effects];
    private EditorSection? _activeSection = EditorSection.Effects;
    private VBoxContainer? _section;

    private void BuildSectionNavigation(Container parent)
    {
        foreach (var design in SectionDesigns)
        {
            var shortcut = Button(parent, design.Shortcut, () => NavigateToSection(design.Key));
            shortcut.ToggleMode = true;
            shortcut.TooltipText = "展开并定位到" + design.Title;
            foreach (var state in new[] { "normal", "pressed", "hover", "hover_pressed" })
            {
                var style = new StyleBoxFlat
                {
                    BgColor = state.Contains("hover") ? new("#39332E") : new("#282521"),
                    BorderWidthBottom = state.Contains("pressed") ? 2 : 0,
                    BorderColor = design.Accent,
                    ContentMarginLeft = 14, ContentMarginRight = 14,
                    ContentMarginTop = 6, ContentMarginBottom = 6
                };
                shortcut.AddThemeStyleboxOverride(state, style);
            }
            _sectionShortcuts.Add(design.Key, shortcut);
            using var image = new Image();
            image.LoadSvgFromString($"<svg xmlns='http://www.w3.org/2000/svg' width='24' height='24'><path d='{design.IconPath}' fill='none' stroke='#{design.Accent.ToHtml(false)}' stroke-width='1.8' stroke-linejoin='round' stroke-linecap='round'/></svg>");
            _sectionIcons.Add(design.Key, ImageTexture.CreateFromImage(image));
        }
    }

    private void StartSection(EditorSection key)
    {
        var design = SectionDesigns.First(section => section.Key == key);
        var group = new VBoxContainer();
        group.AddThemeConstantOverride("separation", 0);
        _details.AddChild(group);

        var open = _expandedSections.Contains(key);
        var header = new Button
        {
            Name = key + "Section", AccessibilityName = design.Title,
            ToggleMode = true, ButtonPressed = open, CustomMinimumSize = new(0, 48)
        };
        group.AddChild(header);
        foreach (var state in new[] { "normal", "pressed", "hover", "hover_pressed" })
        {
            var style = new StyleBoxFlat
            {
                BgColor = new Color("#24211E").Lerp(design.Accent, state.Contains("hover") ? .22f : .12f),
                BorderColor = design.Accent, BorderWidthLeft = 4
            };
            style.SetCornerRadiusAll(3);
            header.AddThemeStyleboxOverride(state, style);
        }
        var line = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        header.AddChild(line);
        line.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        line.OffsetLeft = 16;
        line.OffsetRight = -14;
        line.AddThemeConstantOverride("separation", 12);
        line.AddChild(new TextureRect
        {
            Texture = _sectionIcons[key], StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            CustomMinimumSize = new(24, 24), MouseFilter = MouseFilterEnum.Ignore
        });
        var title = new Label { Text = design.Title, MouseFilter = MouseFilterEnum.Ignore };
        title.AddThemeFontOverride("font", _sectionHeadingFont);
        title.AddThemeFontSizeOverride("font_size", 20);
        line.AddChild(title);
        var summary = new Label
        {
            Name = "Summary", HorizontalAlignment = HorizontalAlignment.Right, MouseFilter = MouseFilterEnum.Ignore,
            SizeFlagsHorizontal = SizeFlags.ExpandFill, TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis
        };
        summary.AddThemeFontSizeOverride("font_size", 15);
        summary.AddThemeColorOverride("font_color", new("#D1C9BB"));
        line.AddChild(summary);
        var arrow = new Label { Text = open ? "▾" : "▸", MouseFilter = MouseFilterEnum.Ignore };
        line.AddChild(arrow);

        var body = new PanelContainer { Visible = open };
        body.AddThemeStyleboxOverride("panel", new StyleBoxFlat
        {
            BgColor = new("#26231F"), ContentMarginLeft = 16, ContentMarginRight = 16,
            ContentMarginTop = 12, ContentMarginBottom = 14
        });
        group.AddChild(body);
        _section = new VBoxContainer();
        _section.AddThemeConstantOverride("separation", 8);
        body.AddChild(_section);
        _sections.Add(key, new(header, body, summary));

        header.Toggled += expanded =>
        {
            body.Visible = expanded;
            arrow.Text = expanded ? "▾" : "▸";
            if (expanded)
            {
                _expandedSections.Add(key);
                _activeSection = key;
            }
            else
            {
                _expandedSections.Remove(key);
                if (_activeSection == key)
                    _activeSection = SectionDesigns.FirstOrDefault(s => _expandedSections.Contains(s.Key))?.Key;
            }
            UpdateSectionNavigation();
        };
    }

    private readonly Font _sectionHeadingFont = WorkshopUi.Font(true);

    private void UpdateSectionNavigation()
    {
        foreach (var (key, button) in _sectionShortcuts)
        {
            button.Disabled = _selected == null;
            button.SetPressedNoSignal(_selected != null && key == _activeSection);
        }
    }

    private void NavigateToSection(EditorSection key)
    {
        if (!_sections.TryGetValue(key, out var section)) return;
        section.Header.ButtonPressed = true;
        _activeSection = key;
        UpdateSectionNavigation();
        section.Header.GrabFocus();
        RevealAfterLayout(section.Header);
    }

    private async void RevealAfterLayout(Control control)
    {
        if (!IsInsideTree()) return;
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        if (GodotObject.IsInstanceValid(control) && control.IsVisibleInTree() && _editScroll.IsAncestorOf(control))
            _editScroll.EnsureControlVisible(control);
    }

    private void UpdateSectionSummaries(ModularCardDefinition card)
    {
        void SetSummary(EditorSection key, string text)
        {
            var section = _sections[key];
            section.Summary.Text = text;
            section.Header.TooltipText = text;
            section.Header.AccessibilityDescription = text;
        }
        var pool = card.RewardEligible == false ? "不入奖励池" : _reward.Text + "牌池";
        SetSummary(EditorSection.Basic, $"{_type.Text} · {_rarity.Text} · {pool}");

        var costs = new List<string> { (card.XCost ? "X" : card.Cost.Base.ToString()) + " 能量" };
        if (card.StarCost is {} stars) costs.Add((card.StarXCost ? "X" : stars.Base.ToString()) + " 星能");
        costs.Add(card.MaximumUpgradeLevel switch { null => "不限升级次数", 0 => "不可升级", var cap => $"最多升级 {cap} 次" });
        SetSummary(EditorSection.Cost, string.Join(" · ", costs));

        var tags = _keywords.Values.Concat(_tags.Values).Where(box => box.ButtonPressed).Select(box => box.Text).ToList();
        if (card.KeywordChanges.Count > 0) tags.Add($"{card.KeywordChanges.Count} 条升级变化");
        SetSummary(EditorSection.Keywords, tags.Count == 0 ? "无关键词或标签" : string.Join(" · ", tags));

        var actions = card.Effects.Count(effect => effect.Timing == EffectTiming.OnPlay);
        var passive = card.Effects.Count(effect => effect.Timing is EffectTiming.CardRule or EffectTiming.Persistent);
        var triggers = card.Effects.Count - actions - passive;
        var effects = new List<string>();
        if (actions > 0) effects.Add($"{actions} 个打出动作");
        if (triggers > 0) effects.Add($"{triggers} 个触发效果");
        if (passive > 0) effects.Add($"{passive} 个被动效果");
        SetSummary(EditorSection.Effects, effects.Count == 0 ? "尚未添加效果" : string.Join(" · ", effects));
    }
}
