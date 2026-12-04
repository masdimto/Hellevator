using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using TerrariaApi.Server;
using TShockAPI;

namespace HellevatorPlugin // <-- Di luar namespace jangan pakai private/public!
{
    [ApiVersion(2, 1)]
    public class Hellevator : TerrariaPlugin // <-- Modifier 'public' atau 'private' HANYA valid di dalam class/method/property
    {
        public override string Name => "Hellevator";
        public override string Author => "Custom";
        public override Version Version => new Version(1, 0, 0);
        public override string Description => "Custom Hellevator with Bubble walls";

        public Hellevator(Main game) : base(game) { }

        public override void Initialize()
        {
            Commands.ChatCommands.Add(new Command("hellevator.use", HellevatorCommand, "hellevator"));
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
        }

        private void HellevatorCommand(CommandArgs args)
        {
            // Logika command hellevator kamu di sini...
        }
    }
}
