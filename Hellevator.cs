private void HellevatorCommand(CommandArgs args)
{
    TSPlayer player = args.Player;
    if (player == null || !player.Active) return;

    // Contoh penggunaan: /hellevator start [tileID]
    // Kalau tidak diisi, default pakai Bubble (misal TileID.Bubble atau ID custom)
    int customTileID = TileID.Bubble; 

    if (args.Parameters.Count > 1 && int.TryParse(args.Parameters[1], out int parsedID))
    {
        customTileID = parsedID;
    }

    int startX = (int)(player.TPlayer.position.X / 16f);
    int startY = (int)(player.TPlayer.position.Y / 16f);

    // Batas sampai lapisan Underworld (mulai dari Main.maxTilesY - 250 atau area lava)
    int targetY = Main.maxTilesY - 250; 

    for (int y = startY; y < targetY; y++)
    {
        for (int x = startX - 3; x <= startX + 3; x++)
        {
            if (!WorldGen.InWorld(x, y)) continue;

            bool isLeftWall = (x == startX - 3);
            bool isRightWall = (x == startX + 3);

            if (isLeftWall || isRightWall)
            {
                // Pasang dinding pembatas sesuai material yang di-custom
                WorldGen.KillTile(x, y, true, false, false);
                WorldGen.PlaceTile(x, y, (ushort)customTileID, true, true, -1, 0); 
                
                // Hapus air di area dinding supaya air tidak bocor
                Main.tile[x, y].liquid = 0;
            }
            else
            {
                // Bagian tengah jalur (lebar 5 blok): Hancurkan blok dan kosongkan airnya
                WorldGen.KillTile(x, y, true, false, false);
                Main.tile[x, y].liquid = 0;
                
                // Pasang tali (Rope) tepat di tengah sumbu X pemain
                if (x == startX)
                {
                    WorldGen.PlaceTile(x, y, TileID.Rope, true, true, -1, 0);
                }
            }
        }
    }

    // Refresh area dunia supaya langsung terlihat perubahannya oleh player
    TSPlayer.All.SendTileRect((short)(startX - 4), (short)startY, (byte)9, (byte)(targetY - startY));
    player.SendSuccessMessage($"[Hellevator] Berhasil membuat jalur sampai Underworld dengan dinding (Tile ID: {customTileID})!");
}
