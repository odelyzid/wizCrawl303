using Xunit;
using WizCrawl303;

namespace WizCrawl303.Tests
{
    public class RngTests
    {
        [Fact]
        public void SameSeed_ProducesSameSequence()
        {
            var a = new Rng(0xDEADBEEF);
            var b = new Rng(0xDEADBEEF);

            for (int i = 0; i < 1000; i++)
                Assert.Equal(a.Next(), b.Next());
        }

        [Fact]
        public void DifferentSeed_ProducesDifferentSequence()
        {
            var a = new Rng(0x11111111);
            var b = new Rng(0x22222222);

            bool anyDifferent = false;
            for (int i = 0; i < 100; i++)
            {
                if (a.Next() != b.Next())
                {
                    anyDifferent = true;
                    break;
                }
            }
            Assert.True(anyDifferent);
        }

        [Fact]
        public void Next_MinMax_RespectsBounds()
        {
            var rng = new Rng(42);
            for (int i = 0; i < 1000; i++)
            {
                int val = rng.Next(1, 7);
                Assert.InRange(val, 1, 6);
            }
        }

        [Fact]
        public void NextDouble_IsInRange()
        {
            var rng = new Rng(99);
            for (int i = 0; i < 1000; i++)
            {
                double val = rng.NextDouble();
                Assert.InRange(val, 0.0, 1.0);
            }
        }

        [Fact]
        public void Next_SingleValue_ReturnsThatValue()
        {
            var rng = new Rng(13);
            Assert.Equal(5, rng.Next(5, 6));
        }
    }
}
