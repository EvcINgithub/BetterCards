using BetterCards.Core;
using Godot;
namespace BetterCards.Modular;
internal sealed partial class ModularEditorOverlay
{
    private static Color SemanticColor(string type)=>new(type switch{"Attack"=>"#D9383A","Skill"=>"#3CA4E8","Power"=>"#52C44B",_=>"#F2C94C"});
    private void ChooseConfigurationFile(bool importing)
    {
        if(!importing&&!Capture())return;
        var dialog=new FileDialog{Title=importing?"导入为新方案":"导出当前方案",Access=FileDialog.AccessEnum.Filesystem,
            FileMode=importing?FileDialog.FileModeEnum.OpenFile:FileDialog.FileModeEnum.SaveFile,
            Filters=["*.json ; BetterCards 配置方案"],UseNativeDialog=true,CurrentFile=importing?"":"BetterCards方案.json"};
        AddChild(dialog);
        dialog.Canceled+=()=>dialog.QueueFree();
        dialog.FileSelected+=path=>{
            try{
                if(importing)ImportProfileFile(path);else ExportProfileFile(path);
            }catch(Exception ex){_status.Text="文件操作失败："+ex.Message;}
            finally{dialog.QueueFree();}
        };
        dialog.PopupCenteredRatio(.7f);
    }
    internal void ImportProfileFile(string path)
    {
        var profile=ModularRuntime.ImportProfile(System.IO.File.ReadAllText(path),System.IO.Path.GetFileNameWithoutExtension(path));
        _status.Text="已导入为新方案「"+profile.Name+"」。当前已加载方案与工坊草稿均不变；如需切换，请前往「配置方案」手动加载。";
        var missing=CardArtStore.Missing(profile.Configuration);if(missing>0)_status.Text+=$"缺少 {missing} 张自定义卡图，请另行导入配套卡图包（缺图暂用默认图）。";
    }
    internal void ExportProfileFile(string path)
    {
        var json=ModularRuntime.ExportProfile(ModularRuntime.Profiles.SelectedId,CaptureProfileDraft());
        System.IO.File.WriteAllText(path,json);_status.Text="已导出方案规则与卡图引用（不含图片文件）。如需分享自定义卡图，请到「配置方案 → 备份与卡图」导出卡图包。";
    }
    internal static ShaderMaterial StoneMaterial()=>new(){Shader=new Shader{Code="""
        shader_type canvas_item;
        float grain(vec2 p){return fract(sin(dot(p,vec2(127.1,311.7)))*43758.5453);}
        void fragment(){
            vec2 p=FRAGCOORD.xy;
            float fine=grain(p)*0.018;
            float worn=grain(floor(p/7.0))*0.009;
            float vignette=clamp(length(UV-vec2(0.5))*0.045,0.0,0.04);
            COLOR=vec4(vec3(0.094,0.110,0.141)+fine+worn-vignette,1.0);
        }
        """}};
}
