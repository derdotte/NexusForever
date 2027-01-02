using NexusForever.Network.Message;

namespace NexusForever.Network.World.Message.Model
{
    [Message(GameMessageOpcode.ClientCommunicatorAction)]
    public class ClientCommunicatorAction : IReadable
    {
        public ushort QuestId { get; private set; }
        public bool Offered { get; private set; } // 1 = a communicator message offers the quest, 0 = the offer is gone

        public void Read(GamePacketReader reader)
        {
            QuestId = reader.ReadUShort(15u);
            Offered = reader.ReadBit();
        }
    }
}
