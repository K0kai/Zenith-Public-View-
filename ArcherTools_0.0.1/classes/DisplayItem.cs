using System.ComponentModel;

namespace ArcherTools_0._0._1.classes
{
    class DisplayItem
    {
        public Item Source { get; }

        public int Line { get => Source.Line; set => Source.Line = value; }
        public string? Po { get => Source.Po; set => Source.Po = value; }
        public int TotalPcs { get => Source.ItemPieces; set => Source.ItemPieces = value; }

        // Only for display
        public string Flags => string.Join(", ", Source.Flags.Select(kv => $"{kv.Key}: {kv.Value}"));
        public string Configurations => string.Join("; ", Source.Configurations.Select(c => c.ToString()));

        public DisplayItem(Item original)
        {
            Source = original;
        }

        public static List<DisplayItem> ToDisplayItems(List<Item> items)
        {
            var DisplayItems = new List<DisplayItem>();
            if (items != null && items.Count > 0)
            {
                foreach (var item in items)
                {
                    var dpit = new DisplayItem(item);
                    DisplayItems.Add(dpit);
                }
            }
            return DisplayItems;
        }

        public static BindingList<DisplayItem> ToBindingDisplayItems(IEnumerable<Item> items)
        {
            var DisplayItems = new BindingList<DisplayItem>();
            if (items != null && items.Count() > 0)
            {
                foreach (var item in items)
                {
                    var dpit = new DisplayItem(item);
                    DisplayItems.Add(dpit);
                }
            }
            return DisplayItems;
        }
    }
}
