namespace Core
{
    public class Events
    {
        public struct PlayerDiedEvent { }
        public struct EnemyKilledEvent { public int TotalKills; }
        public struct RoomClearedEvent { }
        public struct GameStartEvent { }
        public struct GameRestartEvent { }

    }
}