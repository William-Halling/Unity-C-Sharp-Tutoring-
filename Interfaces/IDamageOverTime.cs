namespace RPG
{
    public interface IDamageOverTime
    {
        void TickStart(PlayerData actor);


        void TickEnd(PlayerData actor);
    }
}
