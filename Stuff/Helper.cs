namespace JMCalloutsRemastered.Stuff
{
    internal static class Helper
    {
        // Credit to Astro and Khorio //

        internal static Ped MainPlayer => Game.LocalPlayer.Character;
        internal static Random Rndm = new(DateTime.Now.Millisecond);
    }
}
