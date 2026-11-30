using Godot;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace BetterCards;

internal sealed partial class CardEditorOverlay : Control
{
    private sealed class EffectEditorRow
    {
        public required OptionButton EffectPicker { get; init; }
        public required SpinBox Amount { get; init; }
    }

    private static readonly (string Id, string Label)[] EffectChoices =
    [
        (CardEffectModule.CopySelfToDiscardEffect, "复制自身到弃牌堆"),
        (CardEffectModule.DrawCardsEffect, "抽牌"),
        (CardEffectModule.GainBlockEffect, "获得格挡"),
        (CardEffectModule.GainEnergyEffect, "获得能量"),
        (CardEffectModule.DealDamageEffect, "对目标造成伤害"),
        (CardEffectModule.ApplyWeakEffect, "对目标施加虚弱"),
        (CardEffectModule.ApplyVulnerableEffect, "对目标施加易伤"),
        (CardEffectModule.ApplyPoisonEffect, "对目标施加中毒"),
        (CardEffectModule.ApplyFrailEffect, "对目标施加脆弱"),
        (CardEffectModule.GainStrengthEffect, "获得力量"),
        (CardEffectModule.GainDexterityEffect, "获得敏捷"),
        (CardEffectModule.GainFocusEffect, "获得集中"),
        (CardEffectModule.GainMaxHpEffect, "增加最大生命"),
        (CardEffectModule.HealSelfEffect, "恢复生命"),
        (CardEffectModule.LoseHpSelfEffect, "失去生命（无视格挡）")
    ];
    private static readonly Color DeepTeal = new("#181C24");
    private static readonly Color Charcoal = new("#1E1B18");
    private static readonly Color Copper = new("#C59B5F");
    private static readonly Color Crimson = new("#D9383A");
    private static readonly Color ArcaneBlue = new("#3CA4E8");
    private static readonly Color Verdant = new("#52C44B");
    private static readonly Color RareGold = new("#F2C94C");
    private static readonly Color Parchment = new("#E8D8B6");
    private static readonly Color MutedInk = new("#AAA18F");

    private readonly List<CardModel> _cards;
    private readonly ItemList _cardList = new();
    private readonly SpinBox _costInput = new();
    private readonly LineEdit _nameInput = new();
    private readonly OptionButton _rarityPicker = new();
    private readonly OptionButton _colorPicker = new();
    private readonly VBoxContainer _variablesEditor = new();
    private readonly Dictionary<string, SpinBox> _variableInputs = new(StringComparer.Ordinal);
    private readonly VBoxContainer _keywordsEditor = new();
    private readonly Dictionary<CardKeyword, CheckBox> _keywordInputs = new();
    private readonly VBoxContainer _effectsEditor = new();
    private readonly List<EffectEditorRow> _effectRows = [];
    private readonly LineEdit _search = new();
    private CardModel? _selected;

    private CardEditorOverlay()
    {
        _cards = ModelDb.AllCards.OfType<CardModel>()
            .OrderBy(card => card.Title, StringComparer.CurrentCulture)
            .ToList();
        BuildUi();
        RefreshCards();
    }

    internal static void Open(Control parent)
    {
        var existing = parent.GetNodeOrNull<CardEditorOverlay>("BetterCardsEditor");
        if (existing is not null)
        {
            existing.QueueFree();
            return;
        }

        var editor = new CardEditorOverlay { Name = "BetterCardsEditor" };
        parent.AddChild(editor);
    }

    private void BuildUi()
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        ZIndex = 200;
        Theme = CreateTheme();

        var shade = new ColorRect
        {
            Color = new Color(0.025f, 0.035f, 0.05f, 0.91f),
            AnchorsPreset = (int)LayoutPreset.FullRect,
            MouseFilter = MouseFilterEnum.Stop
        };
        AddChild(shade);

        var panel = new PanelContainer
        {
            AnchorLeft = 0.09f,
            AnchorTop = 0.075f,
            AnchorRight = 0.91f,
            AnchorBottom = 0.925f
        };
        panel.AddThemeStyleboxOverride("panel", FrameStyle(Charcoal, Copper, 2, 12, 14));
        AddChild(panel);

        var layout = new VBoxContainer();
        layout.AddThemeConstantOverride("separation", 12);
        panel.AddChild(layout);

        var header = new HBoxContainer();
        header.AddThemeConstantOverride("separation", 16);
        layout.AddChild(header);
        var sigil = new Label { Text = "✦", Modulate = RareGold };
        sigil.AddThemeFontSizeOverride("font_size", 30);
        header.AddChild(sigil);
        var titleStack = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        header.AddChild(titleStack);
        var heading = new Label { Text = "卡牌工坊" };
        heading.AddThemeFontSizeOverride("font_size", 28);
        heading.AddThemeColorOverride("font_color", Parchment);
        heading.LabelSettings = new LabelSettings
        {
            FontSize = 28,
            FontColor = Parchment,
            OutlineSize = 3,
            OutlineColor = new Color("#08090C"),
            ShadowColor = new Color(0, 0, 0, 0.8f),
            ShadowSize = 5,
            ShadowOffset = new Vector2(2, 3)
        };
        titleStack.AddChild(heading);
        var subtitle = new Label { Text = "原版卡牌 · 费用与既有机制数值", Modulate = MutedInk };
        subtitle.AddThemeFontSizeOverride("font_size", 15);
        titleStack.AddChild(subtitle);
        var closeTop = MakeButton("✕", Copper, compact: true);
        closeTop.Pressed += QueueFree;
        header.AddChild(closeTop);
        AddSeparator(layout);

        _search.PlaceholderText = "⌕  搜索卡牌名称或 ID";
        _search.AddThemeStyleboxOverride("normal", FrameStyle(DeepTeal, Copper.Darkened(0.45f), 1, 5, 8));
        _search.AddThemeColorOverride("font_color", Parchment);
        _search.AddThemeColorOverride("font_placeholder_color", MutedInk);
        _search.AddThemeColorOverride("caret_color", RareGold);
        _search.TextChanged += _ => RefreshCards();
        layout.AddChild(_search);

        var body = new HBoxContainer { SizeFlagsVertical = SizeFlags.ExpandFill };
        body.AddThemeConstantOverride("separation", 16);
        layout.AddChild(body);

        var listFrame = new PanelContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill, SizeFlagsVertical = SizeFlags.ExpandFill };
        listFrame.AddThemeStyleboxOverride("panel", FrameStyle(new Color("#151920"), Copper.Darkened(0.55f), 1, 7, 8));
        body.AddChild(listFrame);
        _cardList.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        _cardList.SizeFlagsVertical = SizeFlags.ExpandFill;
        _cardList.AddThemeStyleboxOverride("panel", FrameStyle(new Color("#151920"), Colors.Transparent, 0, 3, 6));
        _cardList.AddThemeColorOverride("font_color", Parchment);
        _cardList.AddThemeColorOverride("font_selected_color", new Color("#FFF4D5"));
        _cardList.AddThemeColorOverride("font_hovered_color", RareGold);
        _cardList.AddThemeColorOverride("guide_color", Copper.Darkened(0.7f));
        _cardList.ItemSelected += SelectCard;
        listFrame.AddChild(_cardList);

        var editFrame = new PanelContainer { CustomMinimumSize = new Vector2(330, 0) };
        editFrame.AddThemeStyleboxOverride("panel", FrameStyle(new Color("#211F1C"), Copper.Darkened(0.25f), 1, 7, 10));
        body.AddChild(editFrame);
        var editColumn = new VBoxContainer();
        editColumn.AddThemeConstantOverride("separation", 9);
        editFrame.AddChild(editColumn);

        editColumn.AddChild(MakeSectionLabel("稀有度", RareGold));
        foreach (var rarity in Enum.GetValues<CardRarity>().Where(value => value != CardRarity.None))
            AddChoice(_rarityPicker, RarityLabel(rarity), rarity.ToString());
        editColumn.AddChild(_rarityPicker);

        editColumn.AddChild(MakeSectionLabel("卡牌颜色", ArcaneBlue));
        AddChoice(_colorPicker, "沿用原版", string.Empty);
        foreach (var pool in GetEditablePools())
            AddChoice(_colorPicker, PoolLabel(pool), pool.Id.ToString());
        editColumn.AddChild(_colorPicker);
        editColumn.AddChild(MakeSectionLabel("铭文", Copper));
        _nameInput.PlaceholderText = "留空则沿用原名";
        _nameInput.AddThemeStyleboxOverride("normal", FrameStyle(new Color("#171614"), Copper.Darkened(0.5f), 1, 4, 7));
        _nameInput.AddThemeColorOverride("font_color", Parchment);
        _nameInput.AddThemeColorOverride("font_placeholder_color", MutedInk);
        editColumn.AddChild(_nameInput);

        editColumn.AddChild(MakeSectionLabel("特殊机制", Verdant));
        var keywordFrame = new PanelContainer { CustomMinimumSize = new Vector2(0, 150) };
        keywordFrame.AddThemeStyleboxOverride("panel", FrameStyle(new Color("#1D211B"), Verdant.Darkened(0.55f), 1, 4, 6));
        var keywordScroll = new ScrollContainer();
        keywordScroll.AddChild(_keywordsEditor);
        _keywordsEditor.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        _keywordsEditor.AddThemeConstantOverride("separation", 3);
        keywordFrame.AddChild(keywordScroll);
        editColumn.AddChild(keywordFrame);

        editColumn.AddChild(MakeSectionLabel("效果模块", RareGold));
        var effectsFrame = new PanelContainer { CustomMinimumSize = new Vector2(0, 118) };
        effectsFrame.AddThemeStyleboxOverride("panel", FrameStyle(new Color("#211D18"), RareGold.Darkened(0.55f), 1, 4, 5));
        var effectsColumn = new VBoxContainer();
        effectsColumn.AddChild(_effectsEditor);
        var addEffect = MakeButton("＋ 添加打出时效果", RareGold);
        addEffect.Pressed += () => AddEffectRow();
        effectsColumn.AddChild(addEffect);
        effectsFrame.AddChild(effectsColumn);
        editColumn.AddChild(effectsFrame);
        editColumn.AddChild(MakeSectionLabel("能量消耗", Crimson));
        _costInput.MinValue = 0;
        _costInput.MaxValue = 99;
        _costInput.Step = 1;
        _costInput.AddThemeStyleboxOverride("updown", FrameStyle(new Color("#25201D"), Copper.Darkened(0.4f), 1, 3, 2));
        _costInput.AddThemeColorOverride("font_color", Crimson.Lightened(0.35f));
        _costInput.AddThemeColorOverride("caret_color", RareGold);
        editColumn.AddChild(_costInput);

        editColumn.AddChild(MakeSectionLabel("既有机制数值", ArcaneBlue));
        var variableFrame = new PanelContainer { SizeFlagsVertical = SizeFlags.ExpandFill };
        variableFrame.AddThemeStyleboxOverride("panel", FrameStyle(new Color("#171C22"), ArcaneBlue.Darkened(0.55f), 1, 4, 6));
        var variableScroll = new ScrollContainer { SizeFlagsVertical = SizeFlags.ExpandFill };
        variableFrame.AddChild(variableScroll);
        _variablesEditor.AddThemeConstantOverride("separation", 5);
        _variablesEditor.SizeFlagsHorizontal = SizeFlags.ExpandFill;
        variableScroll.AddChild(_variablesEditor);
        editColumn.AddChild(variableFrame);

        var save = MakeButton("保存本地清单", RareGold);
        save.Pressed += SaveSelected;
        editColumn.AddChild(save);
        var fileRow = new HBoxContainer();
        fileRow.AddThemeConstantOverride("separation", 8);
        var export = MakeButton("导出", ArcaneBlue);
        export.Pressed += ExportManifest;
        var import = MakeButton("导入", Verdant);
        import.Pressed += ImportManifest;
        fileRow.AddChild(export);
        fileRow.AddChild(import);
        editColumn.AddChild(fileRow);

        var footnote = new Label { Text = "数值以原版卡牌机制为界", HorizontalAlignment = HorizontalAlignment.Center };
        footnote.AddThemeColorOverride("font_color", MutedInk);
        footnote.AddThemeFontSizeOverride("font_size", 13);
        editColumn.AddChild(footnote);
    }

    internal static Theme CreateTheme()
    {
        var theme = new Theme();
        theme.DefaultFont = BetterCards.Modular.WorkshopUi.Font();
        theme.DefaultFontSize = 16;
        theme.SetConstant("v_separation", "ItemList", 7);
        theme.SetConstant("separation", "VBoxContainer", 7);
        theme.SetFontSize("font_size", "PopupMenu", 16);
        theme.SetStylebox("panel","AcceptDialog",FrameStyle(DeepTeal,Copper.Darkened(.25f),1,4,4));
        var windowBorder=FrameStyle(Charcoal,Copper.Darkened(.25f),1,4,3);windowBorder.ExpandMarginTop=28;
        theme.SetStylebox("embedded_border","Window",windowBorder);theme.SetColor("title_color","Window",Parchment);
        theme.SetStylebox("panel","PanelContainer",FrameStyle(Charcoal,Copper.Darkened(0.25f),2,3,5));
        theme.SetStylebox("normal","LineEdit",FrameStyle(DeepTeal,Copper.Darkened(0.5f),1,2,2));
        theme.SetStylebox("focus","LineEdit",FrameStyle(DeepTeal,ArcaneBlue,2,2,2));
        theme.SetColor("font_color","LineEdit",Parchment);
        theme.SetColor("font_outline_color","Label",new Color("#100E0C"));
        theme.SetConstant("outline_size","Label",1);
        theme.SetStylebox("panel","ItemList",FrameStyle(DeepTeal,Copper.Darkened(0.25f),2,3,4));
        theme.SetColor("font_color","ItemList",Parchment);
        theme.SetColor("font_selected_color","ItemList",RareGold);
        theme.SetColor("font_color", "Label", Parchment);
        theme.SetColor("font_color", "Button", Parchment);
        theme.SetColor("font_hover_color", "Button", RareGold);
        theme.SetColor("font_pressed_color", "Button", Colors.White);
        theme.SetColor("font_disabled_color", "Button", MutedInk.Darkened(0.35f));
        theme.SetStylebox("normal", "Button", FrameStyle(new Color("#28231D"), Copper.Darkened(0.18f), 1, 5, 8));
        theme.SetStylebox("hover", "Button", FrameStyle(new Color("#383023"), RareGold, 2, 5, 8));
        theme.SetStylebox("pressed", "Button", FrameStyle(new Color("#171513"), Copper, 2, 5, 8));
        theme.SetStylebox("focus", "Button", FrameStyle(Colors.Transparent, RareGold, 1, 5, 5));
        theme.SetStylebox("disabled", "Button", FrameStyle(new Color("#252321"), new Color("#504838"), 1, 5, 8));
        theme.SetStylebox("selected", "ItemList", FrameStyle(new Color("#3A3022"), Copper, 1, 3, 0));
        theme.SetStylebox("hovered", "ItemList", FrameStyle(new Color("#2C261F"), Copper.Darkened(.5f), 1, 3, 0));
        theme.SetColor("font_placeholder_color", "LineEdit", new Color("#AAA18F"));
        theme.SetColor("font_color", "TextEdit", Parchment);
        theme.SetStylebox("normal", "TextEdit", FrameStyle(DeepTeal,Copper.Darkened(.5f),1,3,0));
        return theme;
    }

    private static StyleBoxFlat FrameStyle(Color fill, Color border, int borderWidth, int radius, int shadow)
    {
        var style = new StyleBoxFlat
        {
            BgColor = fill,
            ShadowColor = new Color(0, 0, 0, 0.55f),
            ShadowSize = shadow,
            ShadowOffset = new Vector2(0, 3),
            ContentMarginLeft = 10,
            ContentMarginTop = 7,
            ContentMarginRight = 10,
            ContentMarginBottom = 7
        };
        style.SetCornerRadiusAll(radius);
        style.SetBorderWidthAll(borderWidth);
        style.BorderColor = border;
        return style;
    }

    private static Button MakeButton(string text, Color accent, bool compact = false)
    {
        var button = new Button
        {
            Text = text,
            SizeFlagsHorizontal = compact ? SizeFlags.ShrinkEnd : SizeFlags.ExpandFill,
            CustomMinimumSize = compact ? new Vector2(46, 42) : new Vector2(0, 44)
        };
        button.AddThemeColorOverride("font_color", accent);
        button.AddThemeColorOverride("font_hover_color", Colors.White);
        return button;
    }

    private static Label MakeSectionLabel(string text, Color accent)
    {
        var label = new Label { Text = $"◆  {text}" };
        label.AddThemeColorOverride("font_color", accent);
        label.AddThemeFontSizeOverride("font_size", 17);
        return label;
    }

    private static void AddSeparator(VBoxContainer parent)
    {
        var line = new HSeparator();
        line.AddThemeStyleboxOverride("separator", new StyleBoxLine { Color = Copper.Darkened(0.2f), Thickness = 2 });
        parent.AddChild(line);
    }

    private void RefreshCards()
    {
        var query = _search.Text.Trim();
        _cardList.Clear();
        foreach (var card in _cards.Where(card => query.Length == 0
                     || card.Title.Contains(query, StringComparison.CurrentCultureIgnoreCase)
                     || card.Id.ToString().Contains(query, StringComparison.OrdinalIgnoreCase)))
            _cardList.AddItem($"{card.Title}   ·   {card.Id}");
    }

    private void SelectCard(long index)
    {
        var query = _search.Text.Trim();
        var visible = _cards.Where(card => query.Length == 0
                || card.Title.Contains(query, StringComparison.CurrentCultureIgnoreCase)
                || card.Id.ToString().Contains(query, StringComparison.OrdinalIgnoreCase))
            .ToList();
        if (index < 0 || index >= visible.Count)
            return;
        _selected = visible[(int)index];
        var edit = Main.Manifest.Cards.FirstOrDefault(item => item.CardId == _selected.Id.ToString());
        _nameInput.Text = edit?.Name ?? string.Empty;
        SelectByMetadata(_rarityPicker, edit?.Rarity ?? _selected.Rarity.ToString());
        SelectByMetadata(_colorPicker, edit?.ColorPoolId ?? string.Empty);
        _costInput.Value = edit?.Cost ?? _selected.EnergyCost.Canonical;
        RebuildVariableEditors(edit);
        RebuildKeywordEditors(edit);
        RebuildEffectRows(edit);
    }

    private void ExportManifest()
    {
        var dialog = new FileDialog
        {
            FileMode = FileDialog.FileModeEnum.SaveFile,
            Access = FileDialog.AccessEnum.Filesystem,
            CurrentFile = "bettercards.json",
            Filters = ["*.json ; BetterCards manifest"]
        };
        dialog.FileSelected += path =>
        {
            try { CardEditManifestStore.Save(path, Main.Manifest); }
            catch (Exception exception) { GD.PushError($"[BetterCards] Export failed: {exception.Message}"); }
        };
        AddChild(dialog);
        dialog.PopupCentered(new Vector2I(900, 600));
    }

    private void ImportManifest()
    {
        var dialog = new FileDialog
        {
            FileMode = FileDialog.FileModeEnum.OpenFile,
            Access = FileDialog.AccessEnum.Filesystem,
            Filters = ["*.json ; BetterCards manifest"]
        };
        dialog.FileSelected += path =>
        {
            try
            {
                var imported = CardEditManifestStore.Load(path);
                if (imported.CustomCards.Count > 0)
                    throw new InvalidDataException("This build does not yet register custom cards in game.");
                var knownIds = ModelDb.AllCards.OfType<CardModel>().Select(card => card.Id.ToString()).ToHashSet(StringComparer.Ordinal);
                var unknown = imported.Cards.Select(card => card.CardId).Where(id => !knownIds.Contains(id)).ToArray();
                if (unknown.Length > 0)
                    throw new InvalidDataException($"Unknown card id(s): {string.Join(", ", unknown)}");
                Main.Manifest = imported;
                Main.SaveManifest();
                RefreshCards();
                if (_selected is not null)
                    SelectCard(_cardList.GetSelectedItems().FirstOrDefault(-1));
            }
            catch (Exception exception) { GD.PushError($"[BetterCards] Import failed: {exception.Message}"); }
        };
        AddChild(dialog);
        dialog.PopupCentered(new Vector2I(900, 600));
    }




    private static void AddChoice(OptionButton picker, string label, string metadata)
    {
        picker.AddItem(label);
        picker.SetItemMetadata(picker.ItemCount - 1, metadata);
    }

    private static void SelectByMetadata(OptionButton picker, string metadata)
    {
        for (var i = 0; i < picker.ItemCount; i++)
            if (picker.GetItemMetadata(i).AsString() == metadata)
            {
                picker.Select(i);
                return;
            }
        picker.Select(0);
    }

    private static IEnumerable<CardPoolModel> GetEditablePools()
    {
        var allowed = new HashSet<string>(StringComparer.Ordinal)
        {
            "IroncladCardPool", "SilentCardPool", "DefectCardPool", "RegentCardPool",
            "NecrobinderCardPool", "FoolCardPool", "ColorlessCardPool"
        };
        return ModelDb.AllCardPools.OfType<CardPoolModel>()
            .Where(pool => allowed.Contains(pool.GetType().Name))
            .OrderBy(pool => pool.GetType().Name, StringComparer.Ordinal);
    }

    private static string RarityLabel(CardRarity rarity) => rarity switch
    {
        CardRarity.Basic => "基础",
        CardRarity.Common => "普通",
        CardRarity.Uncommon => "罕见",
        CardRarity.Rare => "稀有",
        CardRarity.Ancient => "远古",
        CardRarity.Event => "事件",
        CardRarity.Token => "衍生",
        CardRarity.Status => "状态",
        CardRarity.Curse => "诅咒",
        CardRarity.Quest => "任务",
        _ => rarity.ToString()
    };

    private static string PoolLabel(CardPoolModel pool) => pool.GetType().Name switch
    {
        "IroncladCardPool" => "铁甲战士 · 红",
        "SilentCardPool" => "静默猎手 · 绿",
        "DefectCardPool" => "故障机器人 · 蓝",
        "RegentCardPool" => "储君 · 紫",
        "NecrobinderCardPool" => "亡灵契约师 · 青",
        "FoolCardPool" => "愚者 · 金",
        "ColorlessCardPool" => "无色",
        _ => pool.Title
    };
    private void RebuildEffectRows(CardEdit? edit)
    {
        foreach (var child in _effectsEditor.GetChildren())
            child.QueueFree();
        _effectRows.Clear();
        foreach (var module in edit?.Effects ?? [])
            if (module.Trigger == CardEffectModule.OnPlayTrigger && EffectChoices.Any(choice => choice.Id == module.Effect))
                AddEffectRow(module.Effect, module.Count);
    }

    private void AddEffectRow(string effectId = CardEffectModule.CopySelfToDiscardEffect, int initialCount = 1)
    {
        var row = new HBoxContainer();
        var picker = new OptionButton { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        foreach (var choice in EffectChoices)
            AddChoice(picker, choice.Label, choice.Id);
        SelectByMetadata(picker, effectId);
        row.AddChild(picker);
        var amount = new SpinBox { MinValue = 1, MaxValue = 99, Step = 1, Value = initialCount, CustomMinimumSize = new Vector2(72, 0) };
        amount.AddThemeColorOverride("font_color", RareGold);
        _effectRows.Add(new EffectEditorRow { EffectPicker = picker, Amount = amount });
        row.AddChild(amount);
        var remove = MakeButton("−", Crimson, compact: true);
        remove.Pressed += () =>
        {
            _effectRows.RemoveAll(item => item.Amount == amount);
            row.QueueFree();
        };
        row.AddChild(remove);
        _effectsEditor.AddChild(row);
    }
    private void RebuildKeywordEditors(CardEdit? edit)
    {
        foreach (var child in _keywordsEditor.GetChildren())
            child.QueueFree();
        _keywordInputs.Clear();
        var added = edit?.AddedKeywords.ToHashSet(StringComparer.Ordinal) ?? [];
        var removed = edit?.RemovedKeywords.ToHashSet(StringComparer.Ordinal) ?? [];
        foreach (var keyword in Enum.GetValues<CardKeyword>().Where(value => value != CardKeyword.None))
        {
            var baseline = _selected!.Keywords.Contains(keyword);
            var enabled = added.Contains(keyword.ToString()) || (baseline && !removed.Contains(keyword.ToString()));
            var check = new CheckBox { Text = KeywordLabel(keyword), ButtonPressed = enabled };
            check.AddThemeColorOverride("font_color", KeywordColor(keyword));
            check.AddThemeColorOverride("font_hover_color", Colors.White);
            _keywordInputs[keyword] = check;
            _keywordsEditor.AddChild(check);
        }
    }

    private static string KeywordLabel(CardKeyword keyword) => keyword switch
    {
        CardKeyword.Exhaust => "消耗  ·  Exhaust",
        CardKeyword.Ethereal => "虚无  ·  Ethereal",
        CardKeyword.Innate => "固有  ·  Innate",
        CardKeyword.Unplayable => "不可打出  ·  Unplayable",
        CardKeyword.Retain => "保留  ·  Retain",
        CardKeyword.Sly => "奇巧  ·  Sly",
        CardKeyword.Eternal => "永恒  ·  Eternal",
        _ => keyword.ToString()
    };

    private Color KeywordColor(CardKeyword keyword) => keyword switch
    {
        CardKeyword.Exhaust or CardKeyword.Unplayable => Crimson.Lightened(0.3f),
        CardKeyword.Ethereal or CardKeyword.Sly => ArcaneBlue.Lightened(0.3f),
        CardKeyword.Innate or CardKeyword.Eternal => RareGold,
        CardKeyword.Retain => Verdant.Lightened(0.3f),
        _ => Parchment
    };
    private void RebuildVariableEditors(CardEdit? edit)
    {
        foreach (var child in _variablesEditor.GetChildren())
            child.QueueFree();
        _variableInputs.Clear();
        foreach (var pair in _selected!.DynamicVars.OrderBy(pair => pair.Key, StringComparer.Ordinal))
        {
            var variableName = pair.Key;
            var current = edit?.Mechanics.FirstOrDefault(item => item.MechanicId == variableName);
            var value = current is not null && current.Values.TryGetValue("base", out var saved)
                ? saved
                : pair.Value.BaseValue;
            var row = new HBoxContainer();
            row.AddChild(new Label { Text = $"✦ {variableName}", SizeFlagsHorizontal = SizeFlags.ExpandFill });
            var input = new SpinBox { MinValue = -9999, MaxValue = 9999, Step = 1, Value = (double)value };
            input.AddThemeColorOverride("font_color", ArcaneBlue.Lightened(0.35f));
            input.AddThemeStyleboxOverride("updown", FrameStyle(new Color("#1A2027"), ArcaneBlue.Darkened(0.55f), 1, 3, 2));
            row.AddChild(input);
            _variableInputs[variableName] = input;
            _variablesEditor.AddChild(row);
        }
    }

    private void SaveSelected()
    {
        if (_selected is null)
            return;

        var id = _selected.Id.ToString();
        var replacement = new CardEdit
        {
            CardId = id,
            Cost = (int)_costInput.Value,
            Name = string.IsNullOrWhiteSpace(_nameInput.Text) ? null : _nameInput.Text.Trim(),
            Rarity = _rarityPicker.GetItemMetadata(_rarityPicker.Selected).AsString() == _selected.Rarity.ToString() ? null : _rarityPicker.GetItemMetadata(_rarityPicker.Selected).AsString(),
            ColorPoolId = string.IsNullOrEmpty(_colorPicker.GetItemMetadata(_colorPicker.Selected).AsString()) ? null : _colorPicker.GetItemMetadata(_colorPicker.Selected).AsString(),
            AddedKeywords = _keywordInputs.Where(pair => pair.Value.ButtonPressed && !_selected.Keywords.Contains(pair.Key)).Select(pair => pair.Key.ToString()).ToList(),
            RemovedKeywords = _keywordInputs.Where(pair => !pair.Value.ButtonPressed && _selected.Keywords.Contains(pair.Key)).Select(pair => pair.Key.ToString()).ToList(),
            Effects = _effectRows.Select(row => new CardEffectModule
            {
                Trigger = CardEffectModule.OnPlayTrigger,
                Effect = row.EffectPicker.GetItemMetadata(row.EffectPicker.Selected).AsString(),
                Count = (int)row.Amount.Value
            }).ToList(),
            Mechanics = _variableInputs.Select(pair => new MechanicParameter
            {
                MechanicId = pair.Key,
                Values = new Dictionary<string, decimal> { ["base"] = (decimal)pair.Value.Value }
            }).ToList()
        };
        Main.Manifest = new CardEditManifest
        {
            SchemaVersion = CardEditManifest.CurrentSchemaVersion,
            Cards = Main.Manifest.Cards.Where(item => item.CardId != id).Append(replacement).ToList(),
            CustomCards = Main.Manifest.CustomCards
        };
        Main.SaveManifest();
    }
}

















