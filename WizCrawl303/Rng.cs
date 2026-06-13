using System;

namespace WizCrawl303
{
    public class Rng
    {
        private ulong _s0, _s1;

        public Rng(ulong seed)
        {
            _s0 = SplitMix64(ref seed);
            _s1 = SplitMix64(ref seed);
        }

        public Rng() : this((ulong)DateTime.UtcNow.Ticks) { }

        private static ulong SplitMix64(ref ulong state)
        {
            ulong z = (state += 0x9E3779B97F4A7C15);
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EB;
            return z ^ (z >> 31);
        }

        private ulong NextU64()
        {
            ulong x = _s0;
            ulong y = _s1;
            _s0 = y;
            x ^= x << 23;
            _s1 = x ^ y ^ (x >> 17) ^ (y >> 26);
            return _s1 + y;
        }

        public int Next() => (int)(NextU64() & 0x7FFFFFFF);

        public int Next(int max) => (int)(NextU64() % (ulong)max);

        public int Next(int min, int max) => min + (int)(NextU64() % (ulong)(max - min));

        public double NextDouble() => (NextU64() >> 11) * (1.0 / (1ul << 53));
    }
}
