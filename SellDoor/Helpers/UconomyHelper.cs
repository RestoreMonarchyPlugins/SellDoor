using Rocket.Unturned.Player;
using SDG.Unturned;
using Steamworks;
using System;
using System.Reflection;
using Logger = Rocket.Core.Logging.Logger;

namespace RestoreMonarchy.SellDoor.Helpers
{
    internal static class UconomyHelper
    {
        private static readonly FieldInfo ExperienceField =
            typeof(PlayerSkills).GetField("_experience", BindingFlags.Instance | BindingFlags.NonPublic);

        internal static bool IsUconomyInstalled()
        {
            return true;
        }

        internal static long IncreaseBalance(string playerId, long amount)
        {
            UnturnedPlayer player = UnturnedPlayer.FromCSteamID(new CSteamID(ulong.Parse(playerId)));
            if (player == null) return 0;

            PlayerSkills skills = player.Player.skills;

            uint currentXp = skills.experience;

            long newXpLong = (long)currentXp + amount;
            if (newXpLong < 0) newXpLong = 0;
            if (newXpLong > uint.MaxValue) newXpLong = uint.MaxValue;
            uint newXp = (uint)newXpLong;

            skills.ServerSetExperience(newXp);

            return newXp;
        }

        internal static long GetBalance(string playerId)
        {
            UnturnedPlayer player = UnturnedPlayer.FromCSteamID(new CSteamID(ulong.Parse(playerId)));
            if (player == null) return 0;

            return player.Player.skills.experience;
        }
    }
}
