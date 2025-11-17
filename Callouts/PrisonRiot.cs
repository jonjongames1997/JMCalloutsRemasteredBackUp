using CalloutInterfaceAPI;
using System.IO;
using System.Linq;
using Rage;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Prison Riot", CalloutProbability.Medium, "A riot has broken out in the prison", "Code 3", "BCSO")]

    public class PrisonRiot : Callout
    {
        // General Variables
        private static Ped suspect1;
        private static Ped suspect2;
        private static Ped suspect3;
        private static Ped suspect4;
        private static Ped suspect5;
        private static Ped suspect6;
        private static Vector3 spawnpoint;
        private static Blip suspect1Blip;
        private static Blip suspect2Blip;
        private static Blip suspect3Blip;
        private static Blip suspect4Blip;
        private static Blip suspect5Blip;
        private static Blip suspect6Blip;
        private static int suspectArmour = 2500; // Armour value for the suspects
        private static int playerArmour = 2500; // Armour value for the player
        private static float suspect1Heading; // Heading for the suspect
        private static float suspect2Heading; // Heading for the suspect
        private static float suspect3Heading; // Heading for the suspect
        private static float suspect4Heading; // Heading for the suspect
        private static float suspect5Heading; // Heading for the suspect
        private static float suspect6Heading; // Heading for the suspect
        private static Vector3 suspect1Spawn;
        private static Vector3 suspect2Spawn;
        private static Vector3 suspect3Spawn;
        private static Vector3 suspect4Spawn;
        private static Vector3 suspect5Spawn;
        private static Vector3 suspect6Spawn;
        private static Ped prisonCop1;
        private static Ped prisonCop2;
        private static Blip prisonCop1Blip;
        private static Blip prisonCop2Blip;
        private static Vector3 prisonCop1Spawn;
        private static Vector3 prisonCop2Spawn;
        private static float prisonCop1Heading;
        private static float prisonCop2Heading;
        private static int prisonCopArmour = 2500; // Armour value for the prison cops
        private static readonly string[] CopCar = new string[] { "sheriff", "sheriff2" }; // List of possible cop car models 
        private static Vehicle emergencyVehicle;
        private static Vehicle emergencyVehicle2;
        private static Vector3 copCarSpawn;
        private static Vector3 copCar2Spawn;
        private static float copCarHeading;
        private static float copCar2Heading;

        public override bool OnBeforeCalloutDisplayed()
        {
            spawnpoint = new(1890.10413f, 2609.95117f, 45.7150154f); // Location where the callout spawns
            copCarSpawn = new(1864.49561f, 2608.32056f, 45.67202f); // Location where the first cop car spawns
            copCar2Spawn = new(1861.4021f, 2590.415f, 45.1712952f); // Location where the second cop car spawns
            suspect1Spawn = new(1876.76379f, 2613.54175f, 45.67206f); // The first suspect Ped spawn
            suspect2Spawn = new(1867.38f, 2620.551f, 45.6720543f); // The second suspect Ped spawn
            suspect3Spawn = new(1841.80469f, 2640.897f, 45.5439835f); // The third suspect Ped spawn
            suspect4Spawn = new(1833.94641f, 2617.40869f, 45.5603828f); // The fourth suspect Ped spawn
            suspect5Spawn = new(1847.14282f, 2592.02075f, 45.65121f); // The fifth suspect Ped spawn
            suspect6Spawn = new(1835.9126f, 2542.46362f, 45.8806076f); // The sixth suspect Ped spawn
            suspect1Heading = 92.9856339f; // Heading for the first suspect
            suspect2Heading = 161.5944f; // Heading for the second suspect
            suspect3Heading = 274.311676f; // Heading for the third suspect
            suspect4Heading = 288.0431f; // Heading for the fourth suspect
            suspect5Heading = 291.593079f; // Heading for the fifth suspect
            suspect6Heading = 227.406f; // Heading for the sixth suspect
            prisonCop1Spawn = new(1835.158f, 2542.57349f, 54.72564f); // The first prison cop Ped spawn
            prisonCop2Spawn = new(1824.02991f, 2554.15015f, 45.6720467f); // The second prison cop Ped spawn
            prisonCop1Heading = 278.9187f; // Heading for the first prison cop
            prisonCop2Heading = 43.80506f; // Heading for the second prison cop
            copCarHeading = 92.818f; // Heading for the first cop car
            copCar2Heading = 2.113f; // Heading for the second cop car
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 100f); // Show the callout area blip
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_PrisonRiot_Crime", spawnpoint); // Play scanner audio
            CalloutInterfaceAPI.Functions.SendMessage(this, "A riot has broken out in the prison"); // Send message to the player
            CalloutMessage = "Prison Riot Reported"; // Set the callout message
            CalloutPosition = spawnpoint; // Set the callout position

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered: Prison Riot callout accepted");
                LoggingManager.Log("JM Callouts Remastered: Prison Riot callout accepted");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~b~JM Callouts Remastered", "~y~Prison Riot", "A riot has broken out in the prison, respond Code 3."); // Display notification to the player

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Prison_Riot_Response", spawnpoint);

            // Set up the peds for the callout
            suspect1 = new Ped("g_m_y_ballaorig_01", suspect1Spawn, suspect1Heading);
            suspect1.BlockPermanentEvents = true;
            suspect1.IsPersistent = true;
            suspect1.IsValid();
            suspect1.Exists();

            suspect2 = new Ped("g_m_y_ballaeast_01", suspect2Spawn, suspect2Heading);
            suspect2.BlockPermanentEvents = true;
            suspect2.IsPersistent = true;
            suspect2.IsValid();
            suspect2.Exists();

            suspect3 = new Ped("g_f_y_ballas_01", suspect3Spawn, suspect3Heading);
            suspect3.BlockPermanentEvents = true;
            suspect3.IsPersistent = true;
            suspect3.IsValid();
            suspect3.Exists();

            suspect4 = new Ped("g_m_m_armgoon_01", suspect4Spawn, suspect4Heading);
            suspect4.BlockPermanentEvents = true;
            suspect4.IsPersistent = true;
            suspect4.IsValid();
            suspect4.Exists();

            suspect5 = new Ped("ig_claypain", suspect5Spawn, suspect5Heading);
            suspect5.BlockPermanentEvents = true;
            suspect5.IsPersistent = true;
            suspect5.IsValid();
            suspect5.Exists();

            suspect6 = new Ped("g_f_y_families_01", suspect6Spawn, suspect6Heading);
            suspect6.BlockPermanentEvents = true;
            suspect6.IsPersistent = true;
            suspect6.IsValid();
            suspect6.Exists();

            // Give the suspects weapons
            suspect1.Inventory.GiveNewWeapon("WEAPON_PUMPSHOTGUN", 9999, true);
            suspect2.Inventory.GiveNewWeapon("WEAPON_SAWNOFFSHOTGUN", 9999, true);
            suspect3.Inventory.GiveNewWeapon("WEAPON_MICROSMG", 9999, true);
            suspect4.Inventory.GiveNewWeapon("WEAPON_ASSAULTRIFLE", 9999, true);
            suspect5.Inventory.GiveNewWeapon("WEAPON_PISTOL", 9999, true);
            suspect6.Inventory.GiveNewWeapon("WEAPON_COMBATPISTOL", 9999, true);

            // Give Suspects Armor
            suspect1.Armor = suspectArmour;
            suspect2.Armor = suspectArmour;
            suspect3.Armor = suspectArmour;
            suspect4.Armor = suspectArmour;
            suspect5.Armor = suspectArmour;
            suspect6.Armor = suspectArmour;
            MainPlayer.Armor = playerArmour;
            prisonCop1.Armor = prisonCopArmour;
            prisonCop2.Armor = prisonCopArmour;

            // Set up the police vehicles for the callout
            emergencyVehicle = new Vehicle(CopCar.PickRandom(), copCarSpawn, copCarHeading);
            emergencyVehicle.IsPersistent = true;
            emergencyVehicle.IsValid();
            emergencyVehicle.Exists();

            if(emergencyVehicle != null && emergencyVehicle.IsValid())
            {
                emergencyVehicle.IsSirenOn = true;
                emergencyVehicle.IsSirenSilent = true;
            }
            else
            {
                Game.LogTrivial("emergencyVehicle is null or invalid. Cannot enable emergency lights.");
                LoggingManager.Log("emergencyVehicle is null or invalid. Cannot enable emergency lights.");
            }

            if (emergencyVehicle2 != null && emergencyVehicle2.IsValid())
            {
                emergencyVehicle2.IsSirenOn = true;
                emergencyVehicle2.IsSirenSilent = true;
            }
            else
            {
                Game.LogTrivial("emergencyVehicle is null or invalid. Cannot enable emergency lights.");
                LoggingManager.Log("emergencyVehicle is null or invalid. Cannot enable emergency lights.");
            }

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (suspect1.Exists()) suspect1.Delete();
            if (suspect2.Exists()) suspect2.Delete();
            if (suspect3.Exists()) suspect3.Delete();
            if (suspect4.Exists()) suspect4.Delete();
            if (suspect5.Exists()) suspect5.Delete();
            if (suspect6.Exists()) suspect6.Delete();
            if (prisonCop1.Exists()) prisonCop1.Delete();
            if (prisonCop2.Exists()) prisonCop2.Delete();
            if (emergencyVehicle.Exists()) emergencyVehicle.Delete();
            if (emergencyVehicle2.Exists()) emergencyVehicle2.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {

            if(MainPlayer.DistanceTo(prisonCop1) < 100f)
            {
                if (Game.IsKeyDown(System.Windows.Forms.Keys.Y))
                {
                    LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_Prison_Riot_On_Scene_01", spawnpoint);
                    Game.DisplaySubtitle("~b~You~w~: Dispatch, I'm on scene. Send me more units. Shots fired!");
                    PolicingRedefined.API.BackupAPI.RequestBackup(EBackupUnit.StatePatrol, PolicingRedefined.Backup.Entities.EBackupResponseCode.Code3, true, true, true);
                    PolicingRedefined.API.BackupAPI.RequestBackup(EBackupUnit.LocalFemalePatrol, PolicingRedefined.Backup.Entities.EBackupResponseCode.Code3, true, true, true);
                    PolicingRedefined.API.BackupAPI.RequestBackup(EBackupUnit.LocalPatrol, PolicingRedefined.Backup.Entities.EBackupResponseCode.Code3, true, true, true);
                    PolicingRedefined.API.BackupAPI.RequestPanicBackup(true, true);
                }

                suspect1.Tasks.FightAgainst(prisonCop1);
                suspect2.Tasks.FightAgainst(prisonCop2);
                suspect3.Tasks.FightAgainst(MainPlayer);
                suspect4.Tasks.FightAgainst(MainPlayer);
                suspect5.Tasks.FightAgainst(MainPlayer);
                suspect6.Tasks.FightAgainst(MainPlayer);
                prisonCop1.Tasks.FightAgainst(suspect1);
                prisonCop2.Tasks.FightAgainst(suspect2);


                if (MainPlayer.IsDead)
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("Mission Failed!", "You'll get em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                    End();
                }

                if (Game.IsKeyDown(System.Windows.Forms.Keys.End))
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("Callout Complete!", "Nice work, Officer!", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
                    End();
                }
            }


            base.Process();
        }

        public override void End()
        {
            if (suspect1.Exists()) suspect1.Dismiss();
            if (suspect2.Exists()) suspect2.Dismiss();
            if (suspect3.Exists()) suspect3.Dismiss();
            if (suspect4.Exists()) suspect4.Dismiss();
            if (suspect5.Exists()) suspect5.Dismiss();
            if (suspect6.Exists()) suspect6.Dismiss();
            if (prisonCop1.Exists()) prisonCop1.Dismiss();
            if (prisonCop2.Exists()) prisonCop2.Dismiss();
            if (emergencyVehicle.Exists()) emergencyVehicle.Delete();
            if (emergencyVehicle2.Exists()) emergencyVehicle2.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~b~JM Callouts Remastered", "~y~Prison Riot", "~b~You~w~: Dispatch, we are ~g~Code 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("JM Callouts Remastered: Prison Riot callout ended");
                LoggingManager.Log("JM Callouts Remastered: Prison Riot callout ended");
            }
            else
            {
                Settings.EnableDebugLogging = false;
            }

            base.End();
        }
    }
}