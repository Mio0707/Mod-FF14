using BaseLib.Utils;
using FF14Combo.FF14ComboCode.CardPools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace FF14Combo.FF14ComboCode.Cards;

[Pool(typeof(KnightCardPool))]
public class GuardianCard() : FF14ComboCard(3, CardType.Skill, CardRarity.Rare, TargetType.Self)
{
    private const string BlockNextTurnKey = "BlockNextTurn";

    public override bool GainsBlock => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [
            new BlockVar(40, ValueProp.Move),
            new BlockVar(BlockNextTurnKey, 20, ValueProp.Move)
        ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<BlockNextTurnPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        var blockNextTurn = (BlockVar)DynamicVars[BlockNextTurnKey];
        var blockNextTurnAmount = Hook.ModifyBlock(
            CombatState,
            Owner.Creature,
            blockNextTurn.BaseValue,
            blockNextTurn.Props,
            this,
            play,
            out _);

        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, play);
        await PowerCmd.Apply<BlockNextTurnPower>(
            Owner.Creature,
            blockNextTurnAmount,
            Owner.Creature,
            this);
    }
}
