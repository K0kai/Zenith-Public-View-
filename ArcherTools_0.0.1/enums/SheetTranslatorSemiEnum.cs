namespace ArcherTools_0._0._1.enums
{
    public static class SheetTranslatorSemiEnum
    {
        private static Dictionary<string, List<string>> PossibleExcelColumnNames = new Dictionary<string, List<string>>();
        private static bool Initialized = false;

        private static void InitializeExcelColumnNames()
        {
            var PalletNames = new List<string>()
            {
                "Pallet",
                "Pallets",
            };
            var OwnerNames = new List<string>()
            {
                "Owner",
                "Owners"
            };
            var LocationNames = new List<string>()
            {
                "Location",
                "Locations"
            };
            var ItemNames = new List<string>()
            {
                "Item",
                "Items",
                "Item Code"
            };
            var PiecesNames = new List<string>()
            {
                "Pieces",
            };
            var CartonsNames = new List<string>()
            {
                "Cartons",
            };
            var ToPickNames = new List<string>()
            {
                "To Pick",
                "ToPick",
                "To_Pick",
                "ToPickList"
            };
            PossibleExcelColumnNames.Clear();
            PossibleExcelColumnNames.Add("pallet_id", PalletNames);
            PossibleExcelColumnNames.Add("owner_id", OwnerNames);
            PossibleExcelColumnNames.Add("location_id", LocationNames);
            PossibleExcelColumnNames.Add("item_id", ItemNames);
            PossibleExcelColumnNames.Add("pieces", PiecesNames);
            PossibleExcelColumnNames.Add("cases", CartonsNames);
            PossibleExcelColumnNames.Add("to_pick", ToPickNames);


        }

        public static string GetColumnName(string keyword, string? wantedName, bool getFirst = false)
        {
            var DefaultValue = "UNNAMED";
            if (!Initialized)
                InitializeExcelColumnNames();

            if (PossibleExcelColumnNames.ContainsKey(keyword))
            {
                var ListOfNames = PossibleExcelColumnNames[keyword];

                if (string.IsNullOrEmpty(wantedName) || getFirst)
                    return ListOfNames.FirstOrDefault(DefaultValue);

                return ListOfNames.FirstOrDefault(x => x.Equals(wantedName), DefaultValue);
            }
            return DefaultValue;
        }
    }
}
