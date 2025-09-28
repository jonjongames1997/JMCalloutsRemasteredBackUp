using CalloutInterfaceAPI;
using System;
using System.Collections.Generic;
using Rage;

namespace JMCalloutsRemastered.Callouts
{
    [CalloutInterface("[JM Callouts] Police Ambush", CalloutProbability.Medium, "An unknown 911 call", "Code 2", "LSPD")]
    public class PoliceAmbush : Callout
    {
        private static readonly string[] GunMen = new string[] { "s_m_y_ammucity_01", "g_m_y_armgoon_02", "s_m_y_armymech_01" };
        private static Vector3 ambushLocation;
        private static bool ambushTriggered = false;
        private static Vector3 FemaleOfficerSpawn;
        private static Vector3 MaleOfficerSpawn;
        private static Vehicle PoliceCar;
        private static Vector3 copcarSpawn;
        private static float copcarHeading;
        private static float FemaleOfficerHeading;
        private static float MaleOfficerHeading;
        private static Vector3 gunmenSpawn;
        private static float gunmenHeading;

        public override bool OnBeforeCalloutDisplayed()
        {
            // Set ambush location (example coordinates, adjust as needed)
            ambushLocation = new Vector3(425.0f, -980.0f, 30.0f);

            ShowCalloutAreaBlipBeforeAccepting(ambushLocation, 30f);
            CalloutInterfaceAPI.Functions.SendMessage(this, "An unkown 911 call has been received but no response.");
            CalloutMessage = "A 911 call came in but no answer";
            CalloutPosition = ambushLocation;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            // Spawn two armed gunmen
            for (int i = 0; i < 2; i++)
            {
                Vector3 spawnPos = ambushLocation.Around(5f);
                Ped gunman = new Ped("G_M_Y_MexGoon_01", spawnPos, 0f);
                gunman.Inventory.GiveNewWeapon("WEAPON_ASSAULTRIFLE", 60, true);
                gunman.BlockPermanentEvents = true;
                gunmen.Add(gunman);
                gunman.IsValid();
            }

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if(gunmen)

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            if (!ambushTriggered && Game.LocalPlayer.Character.DistanceTo(ambushLocation) < 20f)
            {
                ambushTriggered = true;
                foreach (var gunman in gunmen)
                {
                    if (gunman.Exists())
                    {
                        gunman.Tasks.FightAgainst(Game.LocalPlayer.Character);
                    }
                }
            }
        }

        public override void End()
        {
            foreach (var gunman in gunmen)
            {
                if (gunman.Exists()) gunman.Delete();
            }
            gunmen.Clear();
        }
    }
}
