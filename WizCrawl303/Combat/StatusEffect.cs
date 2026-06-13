using System;

namespace WizCrawl303.Combat
{
    public enum EffectType
    {
        None,
        Poison,
        Regeneration,
        Confusion,
        Slow,
        Haste
    }

    public class StatusEffect
    {
        public EffectType Type;
        public int Duration;
        public int Strength;
        public string SourceName;

        public StatusEffect() { }

        public StatusEffect(EffectType type, int duration, int strength, string source)
        {
            Type = type;
            Duration = duration;
            Strength = strength;
            SourceName = source;
        }

        public bool IsExpired => Duration <= 0;
    }
}
