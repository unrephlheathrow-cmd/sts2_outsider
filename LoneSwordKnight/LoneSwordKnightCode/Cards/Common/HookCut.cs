using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace LoneSwordKnight.Code.Cards.Common;

/// <summary>
/// 勾手：1C，打6，触发标记，敲后0费。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class HookCut : LoneSwordCardModel
{
    public HookCut() : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
        WithDamage(6);
        WithCostUpgradeBy(-1);
        WithTips(_ => [HoverTipFactory.FromPower<MarkPower>()]);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CommonActions.CardAttack(this, cardPlay)
            .WithHitFx("vfx/vfx_attack_slash")
            .Execute(choiceContext);

        await LoneSwordCmd.TriggerMark(choiceContext, Owner, cardPlay.Target, 1, this);
    }
}
