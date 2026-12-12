namespace SugarDefense.Core
{
    public sealed class BattleWallet
    {
        public BattleWallet(int startingCoins)
        {
            Coins = startingCoins;
        }

        public int Coins { get; private set; }

        public bool CanAfford(int cost)
        {
            return Coins >= cost;
        }

        public bool TrySpend(int cost)
        {
            if (!CanAfford(cost))
            {
                return false;
            }

            Coins -= cost;
            return true;
        }

        public void AddCoins(int amount)
        {
            Coins += amount;
        }
    }
}
