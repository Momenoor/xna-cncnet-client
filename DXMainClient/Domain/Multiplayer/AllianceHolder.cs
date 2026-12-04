using ClientCore;

using Rampastring.Tools;
using System.Collections.Generic;

namespace DTAClient.Domain.Multiplayer
{
    /// <summary>
    /// A helper class for setting up alliances in spawn.ini.
    /// Works for any number of teams (<see cref="ProgramConstants.TEAM_COUNT"/>).
    /// </summary>
    public static class AllianceHolder
    {
        private static readonly string[] AllyIndexNames =
        {
            "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight",
            "Nine", "Ten", "Eleven", "Twelve", "Thirteen", "Fourteen", "Fifteen", "Sixteen"
        };

        public static void WriteInfoToSpawnIni(
            List<PlayerInfo> players,
            List<PlayerInfo> aiPlayers,
            List<int> multiCmbIndexes,
            List<PlayerHouseInfo> playerHouseInfos,
            List<TeamStartMapping> teamStartMappings,
            IniFile spawnIni
        )
        {
            // teamMultiMemberIds[teamId - 1] = Multi IDs of that team's members
            var teamMultiMemberIds = new List<int>[ProgramConstants.TEAM_COUNT];
            for (int i = 0; i < teamMultiMemberIds.Length; i++)
                teamMultiMemberIds[i] = new List<int>();

            void AddMember(int teamId, int multiId)
            {
                if (teamId > 0 && teamId <= teamMultiMemberIds.Length)
                    teamMultiMemberIds[teamId - 1].Add(multiId);
            }

            for (int pId = 0; pId < players.Count; pId++)
            {
                var phi = playerHouseInfos[pId];
                int teamId = players[pId].TeamId;
                if (teamId <= 0)
                    teamId = teamStartMappings?.Find(sa => sa.StartingWaypoint == phi.StartingWaypoint)?.TeamId ?? 0;

                AddMember(teamId, multiCmbIndexes.FindIndex(c => c == pId) + 1);
            }

            int multiId = multiCmbIndexes.Count + 1;

            for (int aiId = 0; aiId < aiPlayers.Count; aiId++)
            {
                var phi = playerHouseInfos[multiCmbIndexes.Count + aiId];
                int teamId = aiPlayers[aiId].TeamId;
                if (teamId <= 0)
                    teamId = teamStartMappings?.Find(sa => sa.StartingWaypoint == phi.StartingWaypoint)?.TeamId ?? 0;

                AddMember(teamId, multiId);
                multiId++;
            }

            foreach (List<int> members in teamMultiMemberIds)
                WriteAlliances(members, spawnIni);
        }

        private static void WriteAlliances(List<int> teamHouseMemberIds, IniFile spawnIni)
        {
            foreach (int houseId in teamHouseMemberIds)
            {
                bool selfFound = false;

                for (int allyId = 0; allyId < teamHouseMemberIds.Count; allyId++)
                {
                    int allyHouseId = teamHouseMemberIds[allyId];

                    if (allyHouseId == houseId)
                        selfFound = true;
                    else
                    {
                        spawnIni.SetIntValue("Multi" + houseId + "_Alliances",
                            "HouseAlly" + GetHouseAllyIndexString(allyId, selfFound),
                            ClientConfiguration.Instance.ClientGameType == ClientType.RA
                                ? allyHouseId + 11  // Compared with other games, Red Alert uses house IDs shifted by +12 (from -1 to +11) in multiplayer
                                : allyHouseId - 1);
                    }
                }
            }
        }

        private static string GetHouseAllyIndexString(int allyId, bool selfFound)
        {
            if (selfFound)
                allyId = allyId - 1;

            if (allyId >= 0 && allyId < AllyIndexNames.Length)
                return AllyIndexNames[allyId];

            return "None" + allyId;
        }
    }
}
