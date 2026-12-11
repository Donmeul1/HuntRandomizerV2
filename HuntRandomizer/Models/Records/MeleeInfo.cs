using HuntRandomizer.Models.Enums;

namespace HuntRandomizer.Models.Records
{
    public sealed record MeleeInfo(int MeleeDamageLight, int MeleeDamageHeavy, MeleeType MeleeTypeLight, MeleeType MeleeTypeHeavy);
}