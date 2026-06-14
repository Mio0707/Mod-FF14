using BaseLib.Utils;
using FF14Combo.FF14ComboCode.CardPools;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace FF14Combo.FF14ComboCode.Cards;

[Pool(typeof(KnightCardPool))]
public class PassageOfArmsCard() : FF14ComboCard(3, CardType.Skill, CardRarity.Rare, TargetType.AllAllies)
{
    public override bool GainsBlock => true;

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [
            new BlockVar(24, ValueProp.Move),
            new PowerVar<WeakPower>(2)
        ];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<WeakPower>()];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play)
    {
        foreach (var playerCreature in CombatState.PlayerCreatures.Where(creature => creature.IsAlive).ToList())
        {
            await CreatureCmd.GainBlock(playerCreature, DynamicVars.Block, play);
        }

        await PowerCmd.Apply<WeakPower>(
            CombatState.HittableEnemies,
            DynamicVars.Weak.BaseValue,
            Owner.Creature,
            this);
    }
}
