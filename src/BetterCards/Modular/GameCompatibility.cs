using MegaCrit.Sts2.Core.Debug;
using MegaCrit.Sts2.Core.TestSupport;
namespace BetterCards.Modular;
internal static class GameCompatibility
{
    internal static string? BlockReason {
        get {
            if(TestMode.IsOn)return null;
            var v=ReleaseInfoManager.Instance.SemVer;
            return v is {Major:0,Minor:115,Patch:0}?null:"BetterCards 仅支持游戏 0.115.0；当前版本为 "+(v?.ToString()??"未知")+"。请安装匹配版本后启用。";
        }
    }
    internal static void Require(){if(BlockReason is {} reason)throw new InvalidOperationException(reason);}
}
