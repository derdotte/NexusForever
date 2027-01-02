namespace NexusForever.Game.Static.Quest
{
    [Flags]
    public enum CommunicatorMessageFlags
    {
        None         = 0x00,

        /// <summary>
        /// Message is only shown when the server sends it, the client shows all others itself once their conditions are met.
        /// </summary>
        SentByServer = 0x01
    }
}
