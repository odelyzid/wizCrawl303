using Xunit;

namespace WizCrawl303.Tests
{
    public class EnergySystemTests
    {
        public EnergySystemTests()
        {
            EnergySystem.Reset();
        }

        [Fact]
        public void Reset_SetsEnergyToZero()
        {
            EnergySystem.PlayerEnergy = 100;
            EnergySystem.Reset();
            Assert.Equal(0, EnergySystem.PlayerEnergy);
        }

        [Fact]
        public void GainTurn_GrantsMaxEnergy()
        {
            EnergySystem.Reset();
            EnergySystem.GainTurn();
            Assert.Equal(EnergySystem.MaxEnergy, EnergySystem.PlayerEnergy);
        }

        [Fact]
        public void Spend_ReducesEnergy()
        {
            EnergySystem.Reset();
            EnergySystem.GainTurn();
            int before = EnergySystem.PlayerEnergy;
            EnergySystem.Spend(EnergySystem.MoveCost);
            Assert.Equal(before - EnergySystem.MoveCost, EnergySystem.PlayerEnergy);
        }

        [Fact]
        public void CanAct_ReturnsTrue_WhenEnoughEnergy()
        {
            EnergySystem.Reset();
            EnergySystem.GainTurn();
            Assert.True(EnergySystem.CanAct(EnergySystem.MoveCost));
        }

        [Fact]
        public void CanAct_ReturnsFalse_WhenNotEnoughEnergy()
        {
            EnergySystem.Reset();
            Assert.False(EnergySystem.CanAct(EnergySystem.MoveCost));
        }

        [Fact]
        public void CanAct_ReturnsTrue_WhenExactMatch()
        {
            EnergySystem.Reset();
            EnergySystem.PlayerEnergy = 100;
            Assert.True(EnergySystem.CanAct(100));
        }

        [Fact]
        public void MultipleGains_Accumulates()
        {
            EnergySystem.Reset();
            EnergySystem.GainTurn();
            EnergySystem.GainTurn();
            Assert.Equal(EnergySystem.MaxEnergy * 2, EnergySystem.PlayerEnergy);
        }
    }
}
