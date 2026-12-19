using BaseLib.Abstracts;
using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace LoneSwordKnight.Code.Cards.Rare;

/// <summary>
/// 血脉：2C，每有一个敌人，获得2点敏捷和2点力量，敲后保留。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class Bloodline : LoneSwordCardModel
{
    public Bloodline() : base(2, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
        WithKeyword(CardKeyword.Retain, UpgradeType.Add);
        WithPower<StrengthPower>(2, 0, true);
        WithPower<DexterityPower>(2, 0, true);
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        var enemyCount = Owner.GetAllOpponents().Count;
        if (enemyCount <= 0)
            return;

        await PowerCmd.Apply<DexterityPower>(
            choiceContext,
            Owner.Creature,
            enemyCount * DynamicVars["DexterityPower"].IntValue,
            Owner.Creature,
            this);

        await PowerCmd.Apply<StrengthPower>(
            choiceContext,
            Owner.Creature,
            enemyCount * DynamicVars["StrengthPower"].IntValue,
            Owner.Creature,
            this);
    }
}
