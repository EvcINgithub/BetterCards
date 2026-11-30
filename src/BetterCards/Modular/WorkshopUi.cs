using Godot;
namespace BetterCards.Modular;

internal static class WorkshopUi
{
    internal const string Notice="兼容说明：仅替换方案覆盖的原版牌，不影响其他 Mod 新增卡牌；若与其他 Mod 修改了同一张牌，请自行测试。";
    internal const string MultiplayerWarning="联机提醒：旧版「计划妥当」等历史效果尚未完成双人联机测试，多人模式下可能出现选牌卡顿或同步异常。相关效果默认开启，请按需选用。";
    internal static Font Font(bool heading=false)
    {
        var path=heading?"res://themes/fonts/zhs/source_han_serif_sc_bold_shared.tres":"res://themes/fonts/zhs/noto_sans_mono_cjksc_regular_shared.tres";
        return ResourceLoader.Exists(path)?ResourceLoader.Load<Font>(path):new SystemFont{FontNames=["Noto Sans CJK SC","Source Han Sans SC","Microsoft YaHei","PingFang SC","sans-serif"]};
    }
    private static float _scale=LoadScale();
    private static string SettingsPath=>Path.Combine(WorkshopStorage.DirectoryPath,"ui-scale.txt");
    private static float LoadScale(){try{return Math.Clamp(float.Parse(System.IO.File.ReadAllText(SettingsPath),System.Globalization.CultureInfo.InvariantCulture),.75f,1.5f);}catch{return 1;}}
    internal static void AddScale(Container parent)
    {
        var picker=new OptionButton{TooltipText="所有工坊界面共用缩放比例；小窗口会自动缩小以防控件溢出。"};
        var values=new[]{.75f,1f,1.25f,1.5f};foreach(var v in values)picker.AddItem($"缩放 {v*100:0}%");picker.Select(Array.IndexOf(values,_scale) is var index&&index>=0?index:1);
        picker.ItemSelected+=i=>{_scale=values[i];try{Directory.CreateDirectory(WorkshopStorage.DirectoryPath);System.IO.File.WriteAllText(SettingsPath,_scale.ToString(System.Globalization.CultureInfo.InvariantCulture));}catch(Exception ex){GD.Print("[BetterCards] UI setting not saved: "+ex.Message);}};parent.AddChild(picker);
    }
    internal static void StyleScrollBar(VScrollBar bar)
    {
        StyleBoxFlat Style(string color, int minimumHeight) => new()
        {
            BgColor = new Color(color),
            ContentMarginLeft = 8, ContentMarginRight = 8,
            ContentMarginTop = minimumHeight / 2, ContentMarginBottom = minimumHeight / 2
        };
        bar.AddThemeStyleboxOverride("scroll", Style("#292824", 0));
        bar.AddThemeStyleboxOverride("grabber", Style("#B69564", 24));
        bar.AddThemeStyleboxOverride("grabber_highlight", Style("#E8C383", 24));
        bar.AddThemeStyleboxOverride("grabber_pressed", Style("#D7A862", 24));
    }

    internal static void Fit(Control root)
    {
        if(root.GetParent() is not Control parent)return;
        var size=parent.Size;if(size.X<=0||size.Y<=0)return;
        var scale=Math.Min(_scale,Math.Min(size.X/1280f,size.Y/720f));
        if(root.Scale.X==scale&&root.Size==size/scale)return;
        root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.TopLeft);root.Scale=Vector2.One*scale;root.Size=size/scale;
    }
}

