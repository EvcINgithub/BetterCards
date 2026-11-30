using BetterCards.Core;
namespace BetterCards.Modular;

internal sealed partial class ModularEditorOverlay
{
    private void ShowCardArt()
    {
        if(_selected==null||!Capture())return;
        var id=_selected;var card=_draft.Cards.Single(c=>c.Id==id);
        new CardArtWindow().Open(this,card,art=>{
            int index=_draft.Cards.FindIndex(c=>c.Id==id);
            if(index<0)throw new InvalidOperationException("该卡牌已从草稿中移除。");
            _draft.Cards[index]=_draft.Cards[index] with{Artwork=art};_cardIndex.Remove(id);QueuePreview();
            _status.Text="卡图已应用到当前草稿，点击「保存方案」后生效。分享时需分别导出方案与卡图包。";
        });
    }
}
