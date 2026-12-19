using BaseLib.Utils;
using LoneSwordKnight.Code.Abstract;
using LoneSwordKnight.Code.Character;
using LoneSwordKnight.Code.Commands;
using LoneSwordKnight.Code.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Saves.Runs;

namespace LoneSwordKnight.Code.Cards.Uncommon;

/// <summary>
/// 鹰眼：1C，消耗，标记5，本场游戏每打出一次，标记的数值永久增加3→4。
/// </summary>
[Pool(typeof(LoneSwordKnightCardPool))]
public sealed class Hawkeye : LoneSwordCardModel
{
    private const int BaseMark = 5;
    private int _bonusMark;

    public Hawkeye() : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
        WithKeywords(CardKeyword.Exhaust);
        WithPower<MarkPower>(BaseMark, 0, true);
        WithVar("MarkIncrease", 3, 1);
    }

    [SavedProperty]
    public int BonusMark
    {
        get => _bonusMark;
        set
        {
            AssertMutable();
            _bonusMark = value;
            UpdateMarkVar();
        }
    }

    public override void AfterCreated()
    {
        base.AfterCreated();
        UpdateMarkVar();
    }

    protected override void DeepCloneFields()
    {
        base.DeepCloneFields();
        UpdateMarkVar();
    }

    protected override void AfterDowngraded()
    {
        base.AfterDowngraded();
        UpdateMarkVar();
    }

    private void UpdateMarkVar()
    {
        if (DynamicVars.ContainsKey("MarkPower"))
            DynamicVars["MarkPower"].BaseValue = BaseMark + _bonusMark;
    }

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        UpdateMarkVar();

        if (cardPlay.Target != null)
            await LoneSwordCmd.ApplyMark(choiceContext, cardPlay.Target, DynamicVars["MarkPower"].IntValue, Owner.Creature, this);

        var increase = DynamicVars["MarkIncrease"].IntValue;
        BonusMark += increase;

        if (DeckVersion is Hawkeye deckCard)
            deckCard.BonusMark += increase;
    }
}
