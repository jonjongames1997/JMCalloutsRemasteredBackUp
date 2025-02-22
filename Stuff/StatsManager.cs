namespace JMCalloutsRemastered.Stuff
{
    internal class StatsManager
    {
        public static void StatsDisplayUI()
        {
            int num = (int)Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~o~JM Callouts Remastered", "~y~Statistics~w~:", String.Format("~w~Arrests: ~g~{0} ~w~~n~Shootouts Involved: ~g~{1} ~w~~n~Pursuit Chases: ~g~{2} ~w~~n~Calls Accepted: ~g~{3}", new object[]
            {
                Settings.Arrests.ToString(),
                Settings.PursuitChases.ToString(),
                Settings.ShootoutsInvolved.ToString(),
                Settings.CallsAccepted
            }));
        }
    }
}
