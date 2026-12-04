using System;
using Terraria;
using Terraria.ID;
using TerrariaApi.Server;
using TShockAPI;

namespace HellevatorPlugin
{
    [ApiVersion(2, 1)]
    public class Hellevator : TerrariaPlugin
    {
        public override string Name => "Hellevator";
        public override string Author => "Custom";
        public override Version Version => new Version(1, 1, 0);
        public override string Description => "Membuat hellevator otomatis dari bawah kaki pemain sampai Underworld.";

        public Hellevator(Main game) : base(game) { }

        public override void Initialize()
        {
            Commands.ChatCommands.Add(new Command("hellevator.use", HandleHellevator, "hellevator"));
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
        }

        private void HandleHellevator(CommandArgs args)
        {
            TSPlayer player = args.Player;
            if (player == null || !player.Active) return;

            // Cek apakah player mengetik /hellevator help
            if (args.Parameters.Count > 0 && args.Parameters[0].Equals("help", StringComparison.OrdinalIgnoreCase))
            {
                player.SendInfoMessage("=== PANDUAN HELLEVATOR ===");
                player.SendInfoMessage("/hellevator start [TileID] - Membuat hellevator 5 blok di bawah kaki anda sampai Underworld.");
                player.SendInfoMessage("Contoh: /hellevator start (Default pakai Bubble)");
                player.SendInfoMessage("Contoh: /hellevator start 25 (Pakai balok kaca/glass, sesuaikan TileID)");
                return;
            }

            // Cek argumen "start"
            if (args.Parameters.Count == 0 || !args.Parameters[0].Equals("start", StringComparison.OrdinalIgnoreCase))
            {
                player.SendErrorMessage("Format salah! Ketik /hellevator help untuk bantuan.");
                return;
            }

            // Tentukan Tile ID untuk dinding (Default: TileID.Bubble = 369, kalau mau kaca bisa pakai Glass = 86, dll)
            int customTileID = TileID.Bubble; 
            if (args.Parameters.Count > 1 && int.TryParse(args.Parameters[1], out int parsedID))
            {
                customTileID = parsedID;
            }

            // Ambil posisi persis di bawah kaki player (dalam tile coordinate)
            int startX = (int)(player.TPlayer.position.X / 16f) + 1; // Ditengah-tengah karakter
            int startY = (int)(player.TPlayer.position.Y / 16f) + 3; // Pas di bawah kaki

            // Batas bawah sampai lapisan Underworld
            int targetY = Main.maxTilesY - 200; 

            player.SendSuccessMessage("[Hellevator] Sedang membangun jalur ke Underworld... Mohon tunggu sebentar.");

            // Eksekusi pembuatan lubang
            for (int y = startY; y < targetY; y++)
            {
                for (int x = startX - 3; x <= startX + 3; x++)
                {
                    if (!WorldGen.InWorld(x, y)) continue;

                    bool isLeftWall = (x == startX - 3);
                    bool isRightWall = (x == startX + 3);

                    if (isLeftWall || isRightWall)
                    {
                        // Pasang dinding pembatas agar air tidak masuk
                        WorldGen.KillTile(x, y, true, false, false);
                        WorldGen.PlaceTile(x, y, (ushort)customTileID, true, true, -1, 0); 
                        Main.tile[x, y].liquid = 0; // Bersihkan air di blok dinding
                    }
                    else
                    {
                        // Jalur utama (lebar 5 blok di tengah)
                        WorldGen.KillTile(x, y, true, false, false);
                        Main.tile[x, y].liquid = 0; // Kosongkan air dari "waterpark"

                        // Pasang tali (Rope) tepat di tengah jalur
                        if (x == startX)
                        {
                            WorldGen.PlaceTile(x, y, TileID.Rope, true, true, -1, 0);
                        }
                    }
                }
            }

            // Refresh area map untuk semua player agar langsung terlihat instan
            TSPlayer.All.SendTileRect((short)(startX - 4), (short)startY, (byte)9, (byte)(targetY - startY));
            player.SendSuccessMessage("[Hellevator] Selesai! Jalur ke Underworld berhasil dibuat.");
        }
    }
}
