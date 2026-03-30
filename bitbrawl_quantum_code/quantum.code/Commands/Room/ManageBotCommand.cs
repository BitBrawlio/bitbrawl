using Photon.Deterministic;
using Quantum.Core.Patterns;

namespace Quantum.Commands.Room
{
    public unsafe class ManageBotCommand : DeterministicCommand, ICommand
    {
        public int IndexTeam;
        public int IndexCharacter;
        public int IndexPlayer;
        public bool IsAdd;

        public override void Serialize(BitStream stream)
        {
            stream.Serialize(ref IndexTeam);
            stream.Serialize(ref IndexCharacter);
            stream.Serialize(ref IndexPlayer);
            stream.Serialize(ref IsAdd);
        }

        public void Execute(Frame f)
        {
            if (IsAdd)
            {
                if (GameplayUtilities.IsRoomFull(f))
                {
                    return;
                }

                PlayerLink botLink = new PlayerLink { Player = IndexPlayer };

                var botEntity = f.Create();

                var botTeam = GameplayUtilities.AddToExistOrCreateTeam(f, botEntity, IndexTeam);
                if (botTeam < 0)
                { 
                    f.Destroy(botEntity);
                    return;
                }
                
                RoomCharacterSelect botCharacterSelect = new RoomCharacterSelect
                {
                    IsReady = true,
                    SelectedIndex = IndexCharacter,
                    TeamIndex = botTeam
                };

                f.Add(botEntity, botLink);
                f.Add(botEntity, botCharacterSelect);
                var newController = new BotController { botID = botLink.Player };
                f.Add(botEntity, newController);
                f.Add<ReadyPlayer>(botEntity);

                f.Signals.OnRoomPlayerJoined(botLink.Player, botCharacterSelect.SelectedIndex, botTeam);
            }
            else
            {
                var filter = f.Filter<RoomCharacterSelect, PlayerLink>();
                while (filter.NextUnsafe(out var botEntity, out var characterSelect, out var botLink))
                {
                    if (((int)botLink->Player) != IndexPlayer)
                        continue;

                    GameplayUtilities.RemoveFromTeam(f, botEntity);

                    f.Signals.OnRoomPlayerLeft(botEntity, botLink->Player, true);
                    f.Destroy(botEntity);
                }
            }
        }

    }
}
