using System.Collections.Generic;
using SugarDefense.Data;

namespace SugarDefense.Core
{
    public sealed class ItemInventory
    {
        private readonly Dictionary<ItemKind, int> stockByKind = new Dictionary<ItemKind, int>();

        public void SetStock(ItemKind kind, int stock)
        {
            stockByKind[kind] = stock;
        }

        public void AddStock(ItemKind kind, int amount)
        {
            stockByKind[kind] = GetStock(kind) + amount;
        }

        public int GetStock(ItemKind kind)
        {
            return stockByKind.TryGetValue(kind, out int stock) ? stock : 0;
        }

        public bool TryUse(ItemKind kind)
        {
            int current = GetStock(kind);
            if (current <= 0)
            {
                return false;
            }

            stockByKind[kind] = current - 1;
            return true;
        }
    }
}
