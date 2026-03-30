namespace Quantum.Systems.Room
{
    public class RoomPlayerConnectingSystem : SystemSignalsOnly, ISignalOnPlayerDataSet, ISignalCreatePlayerEntity
    {
        public void CreatePlayerEntity(Frame f, PlayerRef player)
        {
            RuntimePlayer playerData = f.GetPlayerData(player);
            PlayerLink link = new PlayerLink { Player = player };
            var entity = f.Create();

            if (playerData.isSpectator)
            {
                f.Add(entity, link);
                f.Add(entity, new RoomSpectator());

                f.Events.RoomSpectatorJoined(player);
            }
            else
            {
                var team = GameplayUtilities.AddToAnyAvailableTeam(f, entity);

                RoomCharacterSelect characterSelect = new RoomCharacterSelect
                {
                    IsReady = false,
                    SelectedIndex = 0,
                    TeamIndex = team
                };

                f.Add(entity, link);
                f.Add(entity, characterSelect);

                f.Signals.OnRoomPlayerJoined(player, 0, team);
                
                if (playerData.botFlexData >= 10)
                {
                    var botCount = playerData.botFlexData;
                    while (botCount >= 10)
                    {
                        botCount = botCount / 10;
                    }
                    var selectedCharacter = playerData.botFlexData;
                    for (var i = 1; i <= botCount; i++)
                    {
                        PlayerLink botLink = new PlayerLink { Player = player + i };

                        var botEntity = f.Create();
                        var botTeam = GameplayUtilities.AddToAnyAvailableTeam(f, botEntity);

                        RoomCharacterSelect botCharacterSelect = new RoomCharacterSelect
                        {
                            IsReady = true,
                            SelectedIndex = selectedCharacter % 100,
                            TeamIndex = botTeam
                        };

                        f.Add(botEntity, botLink);
                        f.Add(botEntity, botCharacterSelect);
                        var newController = new BotController { botID = botLink.Player };
                        f.Add(botEntity, newController);
                         f.Add<ReadyPlayer>(botEntity);
                         
                        f.Signals.OnRoomPlayerJoined(botLink.Player, botCharacterSelect.SelectedIndex, botTeam);
                        selectedCharacter = selectedCharacter / 10;
                    }
                }
            }
        }

        public unsafe void OnPlayerDataSet(Frame f, PlayerRef player)
        {
            bool foundBot = false;
            var filter = f.Filter<RoomCharacterSelect, PlayerLink>();
            while (filter.NextUnsafe(out var botEntity, out var botCharacterSelect, out var botLink))
            {
                if ((botLink->Player) == player)
                {
                    var entity = f.Create();
                    f.Add(entity, new WaitingBotToLeave() { waitingPlayer = player });

                    GameplayUtilities.RemoveFromTeam(f, botEntity);

                    f.Signals.OnRoomPlayerLeft(botEntity, botLink->Player, true);
                    f.Destroy(botEntity);
                    foundBot = true;
                }
            }

            if (foundBot) return;

            f.Signals.CreatePlayerEntity(player);
        }

        unsafe void DestoryAllBot(Frame f)
        {
            var filter = f.Filter<RoomCharacterSelect, PlayerLink>();
            while (filter.NextUnsafe(out var botEntity, out var characterSelect, out var botLink))
            {
                GameplayUtilities.RemoveFromTeam(f, botEntity);

                f.Signals.OnRoomPlayerLeft(botEntity, botLink->Player, true);
                f.Destroy(botEntity);
            }
        }

    }
}