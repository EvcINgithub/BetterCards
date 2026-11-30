using BetterCards.Core;
using Godot;
using MegaCrit.Sts2.Core.Models;
namespace BetterCards.Modular;

internal sealed partial class CardArtWindow:Window
{
    private ModularCardDefinition _card=null!;
    private Action<CardArtwork?> _apply=null!;
    private readonly TextureRect _preview=new(){ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered,SizeFlagsVertical=Control.SizeFlags.ExpandFill,CustomMinimumSize=new(0,200)};
    private readonly WorkshopCardPreview _fullPreview=new(){Visible=false};
    private readonly CheckButton _showFrame=new(){Text="显示原版卡框"};
    private readonly Label _status=new(){AutowrapMode=TextServer.AutowrapMode.WordSmart};
    internal void Open(Control owner,ModularCardDefinition card,Action<CardArtwork?> apply)
    {
        _card=card;_apply=apply;Name="CardArtManager";Title="卡图管理 · "+card.Name;Theme=owner.Theme;Transient=true;Exclusive=true;
        owner.AddChild(this);
        var panel=new PanelContainer();AddChild(panel);panel.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        panel.AddThemeStyleboxOverride("panel",new StyleBoxFlat{BgColor=new("#181C24"),BorderColor=new("#C59B5F"),BorderWidthLeft=1,BorderWidthRight=1,BorderWidthTop=1,BorderWidthBottom=1,ContentMarginLeft=12,ContentMarginRight=12,ContentMarginTop=10,ContentMarginBottom=10});
        var body=new VBoxContainer();panel.AddChild(body);body.AddThemeConstantOverride("separation",8);
        var columns=new HBoxContainer{SizeFlagsVertical=Control.SizeFlags.ExpandFill};body.AddChild(columns);
        var art=new VBoxContainer{SizeFlagsHorizontal=Control.SizeFlags.ExpandFill};columns.AddChild(art);art.AddChild(_preview);art.AddChild(_fullPreview);art.AddChild(_showFrame);
        _showFrame.Toggled+=v=>{_preview.Visible=!v;_fullPreview.Visible=v;if(v)try{_fullPreview.ShowCard(_card);}catch(Exception ex){_status.Text="无法生成整卡预览："+ex.Message;}};
        var operations=new VBoxContainer{CustomMinimumSize=new(340,0)};columns.AddChild(operations);
        AddButton(operations,"自己绘制卡图",Paint);AddButton(operations,"导入本地图片",Import);AddButton(operations,"复用已有卡图",Reuse);AddButton(operations,"恢复默认卡图",()=>Apply(null));
        operations.AddChild(new Label{Text="卡图仅改变外观。应用后写入草稿，返回工坊保存方案后用于新局。分享时请分别导出方案和卡图包。",AutowrapMode=TextServer.AutowrapMode.WordSmart});
        var path=new Label{Text=CardArtStore.DirectoryPath,AutowrapMode=TextServer.AutowrapMode.WordSmart,Visible=false};
        var pathToggle=new CheckButton{Text="本地卡图目录"};operations.AddChild(pathToggle);operations.AddChild(path);pathToggle.Toggled+=v=>path.Visible=v;
        AddButton(operations,"打开卡图文件夹",()=>WorkshopStorage.OpenFolder(CardArtStore.DirectoryPath,message=>_status.Text=message));AddButton(operations,"返回工坊",QueueFree);
        body.AddChild(_status);CloseRequested+=QueueFree;Refresh();PopupCenteredClamped(new Vector2I(900,640),.9f);
    }
    private static void AddButton(Container parent,string title,Action action){var b=new Button{Text=title};parent.AddChild(b);b.Pressed+=action;}
    internal void Apply(CardArtwork? artwork)
    {
        if(artwork is {} art&&!art.IsValid)throw new InvalidDataException("卡图引用无效。");
        _apply(artwork);_card=_card with{Artwork=artwork};Refresh();
    }
    private void Refresh()
    {
        _preview.Texture=CardArtPresentation.Preview(_card);
        if(_showFrame.ButtonPressed)try{_fullPreview.ShowCard(_card);}catch(Exception ex){_status.Text="无法生成整卡预览："+ex.Message;return;}
        _status.Text=_card.Artwork?.Asset is {} asset?CardArtStore.Texture(asset)==null?"缺少本地卡图文件，当前暂用默认图（请导入配套卡图包）。":"当前使用自定义卡图（返回工坊保存方案后用于新局）。":_card.Artwork?.NativeCard!=null?"当前使用复用卡图（仅更换插画，不改变卡牌效果与身份）。":"使用默认卡图。";
    }
    private void Import()
    {
        var file=new FileDialog{Title="选择卡图文件（支持 PNG / JPG / WebP，最大 4096×4096、16 MB）",Access=FileDialog.AccessEnum.Filesystem,FileMode=FileDialog.FileModeEnum.OpenFile,Filters=["*.png,*.jpg,*.jpeg,*.webp ; 卡图图片"],UseNativeDialog=true};
        AddChild(file);file.Canceled+=file.QueueFree;file.FileSelected+=path=>{try{Apply(new(Asset:CardArtStore.ImportImage(path)));}catch(Exception ex){_status.Text="导入失败："+ex.Message;}finally{file.QueueFree();}};file.PopupCenteredRatio(.8f);
    }
    private void Paint()
    {
        Image? initial;
        try{initial=CardPaintingGeometry.ReadTexture(_preview.Texture);}catch(Exception ex){_status.Text="无法读取卡图："+ex.Message;return;}
        using var initialImage=initial;
        var images=new Dictionary<string,Image>();var painter=new CardPainter();
        // Keep the painter under this modal window, so its controls remain interactive.
        var host=new Control();AddChild(host);host.Theme=Theme;
        painter.TreeExiting+=()=>{foreach(var image in images.Values)image.Dispose();host.QueueFree();};
        try{painter.Open(host,_card,_card.Name,images,initial,image=>Apply(new(Asset:CardArtStore.Save(image))));}
        catch(Exception ex){_status.Text="无法生成整卡预览，请先修正卡牌参数："+ex.Message;painter.QueueFree();}
    }
    private void Reuse()
    {
        var entries=new List<(string Label,CardArtwork Art)>();var seen=new HashSet<string>();
        void Add(string title,CardArtwork? art){if(art==null||!art.IsValid)return;var key=art.Asset??art.NativeCard!;if(seen.Add(key))entries.Add((title,art));}
        foreach(var native in ModelDb.All.OfType<CardModel>().Where(c=>c.GetType().Assembly==typeof(CardModel).Assembly&&CardArtPresentation.NativePath(c.Id.ToString())!=null))Add("原卡 · "+native.Title,new(NativeCard:native.Id.ToString()));
        foreach(var profile in ModularRuntime.Profiles.Profiles)foreach(var c in profile.Configuration.Cards)Add(profile.Name+" · "+c.Name,c.Artwork??((c.SourceCard??c.Replaces) is {} id?new(NativeCard:id):null));
        // Include artwork applied to the current unsaved card and previously imported library files.
        Add("当前卡牌 · "+_card.Name,_card.Artwork);
        if(Directory.Exists(CardArtStore.DirectoryPath))foreach(var path in Directory.EnumerateFiles(CardArtStore.DirectoryPath,"*.png")){var asset=Path.GetFileName(path);if(CardArtwork.ValidAsset(asset))Add("本地卡图库 · "+asset[..12],new(Asset:asset));}
        var dialog=new ConfirmationDialog{Name="ReuseCardArt",Title="复用已有卡图（原卡 / 方案 / 本地库）",OkButtonText="使用所选卡图",CancelButtonText="取消"};AddChild(dialog);
        var body=new VBoxContainer();dialog.AddChild(body);
        var search=new LineEdit{PlaceholderText="搜索牌名、方案、拼音或首字母",ClearButtonEnabled=true};body.AddChild(search);
        var split=new HSplitContainer{SplitOffset=360,SizeFlagsVertical=Control.SizeFlags.ExpandFill};body.AddChild(split);var list=new ItemList{CustomMinimumSize=new(300,380)};split.AddChild(list);
        var picture=new TextureRect{CustomMinimumSize=new(0,190),ExpandMode=TextureRect.ExpandModeEnum.IgnoreSize,StretchMode=TextureRect.StretchModeEnum.KeepAspectCentered};split.AddChild(picture);picture.CustomMinimumSize=new(320,380);
        var visible=new List<(string Label,CardArtwork Art)>();CardArtwork? selected=null;
        var indexes=entries.ToDictionary(e=>e.Art,e=>WorkshopSearch.Index(e.Label));
        void Filter(){selected=null;picture.Texture=null;list.Clear();visible.Clear();var terms=ModularEditorOverlay.SearchTerms(search.Text);foreach(var entry in entries.Where(e=>ModularEditorOverlay.Matches(indexes[e.Art],terms))){visible.Add(entry);list.AddItem(entry.Label);}dialog.GetOkButton().Disabled=true;}
        search.TextChanged+=_=>Filter();list.ItemSelected+=i=>{selected=visible[(int)i].Art;picture.Texture=CardArtPresentation.Preview(_card with{Artwork=selected});dialog.GetOkButton().Disabled=selected.Asset is {} asset?CardArtStore.Texture(asset)==null:CardArtPresentation.NativePath(selected.NativeCard)==null;};
        dialog.Confirmed+=()=>{if(selected!=null)Apply(selected);dialog.QueueFree();};dialog.Canceled+=dialog.QueueFree;Filter();dialog.PopupCenteredClamped(new Vector2I(860,620),.9f);
    }
}
