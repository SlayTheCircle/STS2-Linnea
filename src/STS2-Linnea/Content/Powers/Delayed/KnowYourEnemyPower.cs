namespace LinneaMod.Content.Powers;

[RegisterPower]
public sealed class KnowYourEnemyPower : NextTurnPowerBase
{

#if MOD_GAME_0115_0
    public override decimal ModifyHpLostAfterOsty(Creature target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource, DamagePreviewTiming timing)
#else
    public override decimal ModifyHpLostAfterOsty(Creature target, decimal amount, ValueProp props, Creature? dealer, CardModel? cardSource)
#endif
        => target == Owner && IsDue ? amount / 2m : amount;
}
