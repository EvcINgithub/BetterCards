using BetterCards.Core;
using Godot;
namespace BetterCards.Modular;

internal sealed partial class ModularProfilesOverlay
{
    internal string ExportProfileCode()=>ProfileShareCode.Encode(ExportSelectedProfile());
    internal void ImportProfileCode(string code)=>ShowImportedProfile(ModularRuntime.ImportProfile(DeltaProfileCode.Decode(code),"导入方案"));
    private void CopyDeltaCode()
    {
        try{if(!DisplayServer.HasFeature(DisplayServer.Feature.Clipboard))throw new InvalidOperationException("当前环境无法访问剪贴板，请改用「导出 JSON」保存为 JSON 文件。");
            var json=ExportSelectedProfile();var delta=DeltaProfileCode.Encode(ConfigurationJson.Read<ConfigurationProfileDocument>(json));var full=ProfileShareCode.Encode(json);
            var code=delta.Length<full.Length?delta:full;DisplayServer.ClipboardSet(code);
            _status.Text=$"已复制 {code.Length:N0} 字符的"+(code.StartsWith("BC2.")?"精简方案码（仅含与内置底版的差异）。接收方需拥有一致的内置底版；自定义卡图请另行导出卡图包。":"完整方案码（精简码反而更长，已自动改用更短的完整码）。");
        }catch(Exception ex){_status.Text="复制失败："+ex.Message;}
    }

    private void CopyProfileCode()
    {
        try{
            if(!DisplayServer.HasFeature(DisplayServer.Feature.Clipboard))throw new InvalidOperationException("当前环境不支持剪贴板，请改用 JSON 文件导出。");
            var code=ExportProfileCode();DisplayServer.ClipboardSet(code);
            _status.Text=$"已复制完整方案码（{code.Length:N0} 字符，含名称、描述、规则与卡图引用）。请完整发送；若字符过长可改用 JSON 文件分享。";
        }catch(Exception ex){_status.Text="复制失败："+ex.Message;}
    }

    private void ShowCodeImport()
    {
        var dialog=new ConfirmationDialog{Name="ProfileCodeImport",Title="粘贴方案码导入",OkButtonText="导入为新方案",CancelButtonText="取消",DialogHideOnOk=false};
        var body=new VBoxContainer();dialog.AddChild(body);
        body.AddChild(new Label{Text="请粘贴 BC1.（完整方案码）或 BC2.（精简方案码）。导入后会创建新方案，需手动加载。",AutowrapMode=TextServer.AutowrapMode.WordSmart});
        var input=new TextEdit{Name="Code",PlaceholderText="在此粘贴 BC1. 或 BC2. 方案码……",CustomMinimumSize=new Vector2(0,180),SizeFlagsVertical=SizeFlags.ExpandFill,WrapMode=TextEdit.LineWrappingMode.Boundary};
        input.AutowrapMode=TextServer.AutowrapMode.Arbitrary;
        WorkshopUi.StyleScrollBar(input.GetVScrollBar());
        var clipboard=DisplayServer.HasFeature(DisplayServer.Feature.Clipboard)?DisplayServer.ClipboardGet():"";
        if(clipboard.Length<=ProfileShareCode.MaximumTextLength&&(clipboard.TrimStart().StartsWith("BC1.",StringComparison.Ordinal)||clipboard.TrimStart().StartsWith("BC2.",StringComparison.Ordinal)))input.Text=clipboard;
        body.AddChild(input);
        var error=new Label{Name="Error",AutowrapMode=TextServer.AutowrapMode.WordSmart};body.AddChild(error);
        dialog.Canceled+=()=>dialog.QueueFree();
        dialog.Confirmed+=()=>{
            try{ImportProfileCode(input.Text);dialog.QueueFree();}
            catch(Exception ex){error.Text="导入失败："+ex.Message;}
        };
        AddChild(dialog);dialog.PopupCenteredClamped(new Vector2I(900,400),.9f);input.GrabFocus();
    }
}
