namespace EmlakPortali.Models
{
    public static class ListingOptions
    {
        public static List<string> HeatingTypes = new List<string> { "Kombi (Doğalgaz)", "Merkezi Sistem", "Yerden Isıtma", "Klima", "Soba", "Yok" };

        public static List<string> ParkingTypes = new List<string> { "Yok", "Açık Otopark", "Kapalı Otopark", "Açık ve Kapalı Otopark" };

        public static List<string> RoomCounts = new List<string> { "1+0", "1+1", "2+1", "3+1", "4+1", "5+1", "5+2", "6+" };
    }
}
