using System;
using Rage;
using LSPD_First_Response.Mod.API;
using LSPD_First_Response.Mod.Callouts;
using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{
    [CalloutInterface("[JM Callouts] GTA 6 Heist", CalloutProbability.High, "Multiple Armed Suspects robbing", "CODE 3", "SWAT")]

    public class GTA6Heist : Callout
    {
        // Suspects (story mode characters by ped model)
        private Ped _traceyDeSanta;
        private Ped _amandaDeSanta;
        private Ped _maryann;
        private Ped _luciaPed;

        // Hostage
        private Ped _hostage;
        private Vector3 victimPos = new Vector3(-11.2562f, -1429.7890f, 31.1015f);
        private readonly float victimHeading = 358.6149f;

        private Vector3 suspect1Pos = new Vector3(-10.8436f, -1432.7220f, 31.1168f);
        private readonly float suspect1Heading = 69.0030f;

        private Vector3 suspect2Pos = new Vector3(-9.7338f, -1439.5030f, 31.1016f);
        private readonly float suspect2Heading = 23.8456f;

        private Vector3 suspect3Pos = new Vector3(-17.8061f, -1440.0080f, 31.1016f);
        private readonly float suspect3Heading = 304.3584f;

        private Vector3 suspect4Pos = new Vector3(-13.3535f, -1429.1390f, 31.1015f);
        private readonly float suspect4Heading = 113.4051f;

        private readonly int suspectArmor = 1500;

        // Blips
        private Blip _calloutBlip;
        private Blip _traceyBlip;
        private Blip _amandaBlip;
        private Blip _maryannBlip;
        private Blip _luciaBlip;

        // Spawn position (Paleto Bay Bank area)
        private readonly Vector3 _spawnPosition = new Vector3(-114.8210f, -1472.6800f, 33.8227f);

        private bool _calloutEnded = false;

        public override bool OnBeforeCalloutDisplayed()
        {
            ShowCalloutAreaBlipBeforeAccepting(_spawnPosition, 100f);
            CalloutInterfaceAPI.Functions.SendMessage(this, "GTA 6 Heist in Progress. Armed suspects robbing a developer's home to leak sensitive info about GTA 6!");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_GTA6_Heist_Crime_01", _spawnPosition);
            CalloutMessage = "Multiple armed suspects reported. Approach with caution.";
            CalloutPosition = _spawnPosition;

            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {
            base.OnCalloutAccepted();

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_GTA6_Heist_Crime_02");

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: GTA 6 Heist callout accepted!");
                LoggingManager.Log("[JM Callouts Remastered LOG]: GTA 6 Heist callout accepted!");
            }

            // Spawn suspects
            _traceyDeSanta = new Ped("ig_tracydisanto", suspect1Pos, suspect1Heading);
            _amandaDeSanta = new Ped("ig_amandatownley", suspect2Pos, suspect2Heading);
            _maryann = new Ped("ig_maryann", suspect3Pos, suspect3Heading);
            _luciaPed = new Ped("a_f_y_hipster_04", suspect4Pos, suspect4Heading);

            _amandaDeSanta.Armor = suspectArmor;
            _traceyDeSanta.Armor = suspectArmor;
            _maryann.Armor = suspectArmor;
            _luciaPed.Armor = suspectArmor;

            // Spawn hostage
            _hostage = new Ped("a_f_y_tourist_01", victimPos, victimHeading);

            // Arm suspects
            ArmPed(_traceyDeSanta, WeaponHash.Pistol);
            ArmPed(_amandaDeSanta, WeaponHash.MicroSMG);
            ArmPed(_maryann, WeaponHash.AssaultRifle);
            ArmPed(_luciaPed, WeaponHash.CarbineRifle);

            // Make hostage crouch/surrender
            if (_hostage && _hostage.IsValid())
            {
                _hostage.Tasks.PutHandsUp(-1, _traceyDeSanta);
                NativeFunction.Natives.SET_PED_RELATIONSHIP_GROUP_HASH(_hostage, NativeFunction.Natives.GET_HASH_KEY<uint>("CIVMALE"));
            }

            // Make suspects hostile to player/cops
            MakePedHostile(_traceyDeSanta);
            MakePedHostile(_amandaDeSanta);
            MakePedHostile(_maryann);
            MakePedHostile(_luciaPed);

            // Add blips
            _calloutBlip = new Blip(_spawnPosition, 40f)
            {
                Color = System.Drawing.Color.Red,
                Alpha = 0.5f,
                IsRouteEnabled = true
            };

            _traceyBlip = new Blip(_traceyDeSanta)
            {
                Color = System.Drawing.Color.Red,
                Name = "Tracey De Santa"
            };

            _amandaBlip = new Blip(_amandaDeSanta)
            {
                Color = System.Drawing.Color.Red,
                Name = "Amanda De Santa"
            };

            _maryannBlip = new Blip(_maryann)
            {
                Color = System.Drawing.Color.Red,
                Name = "Maryann"
            };

            _luciaBlip = new Blip(_luciaPed)
            {
                Color = System.Drawing.Color.Red,
                Name = "Lucia Caminos"
            };

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_GTA6_Heist_Crimes", _spawnPosition);

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "JM Callouts Remastered", "GTA 6 Heist", "GTA 6 Heist In Progress!");
            Game.DisplayNotification("~r~[GTA 6 Heist]~s~ Armed suspects identified as known associates. ~y~Tracey De Santa~s~, ~y~Amanda De Santa~s~, ~y~Lucia Caminos~s~ and ~y~Maryann~s~ are robbing the location. Proceed with extreme caution.");

            return true;
        }

        public override void OnCalloutNotAccepted()
        {
            if (_amandaDeSanta != null && _amandaDeSanta.Exists()) _amandaDeSanta.Delete();
            if (_traceyDeSanta != null && !_traceyDeSanta.Exists()) _traceyDeSanta.Delete();
            if (_maryann != null && _maryann.Exists()) _maryann.Delete();
            if (_luciaPed != null && _luciaPed.Exists()) _luciaPed.Delete();
            if (_amandaBlip != null && _amandaBlip.Exists()) _amandaBlip.Delete();
            if (_traceyBlip != null && _traceyBlip.Exists()) _traceyBlip.Delete();
            if (_maryannBlip != null && _maryannBlip.Exists()) _maryannBlip.Delete();
            if (_luciaBlip != null && _luciaBlip.Exists()) _luciaBlip.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

            if (_calloutEnded) return;

            // End callout if all suspects are dead or arrested
            bool traceyDown = !IsActiveSuspect(_traceyDeSanta);
            bool amandaDown = !IsActiveSuspect(_amandaDeSanta);
            bool maryannDown = !IsActiveSuspect(_maryann);
            bool luciaDown = !IsActiveSuspect(_luciaPed);

            if (traceyDown && amandaDown && maryannDown && luciaDown)
            {
                Game.DisplayNotification("~g~[GTA 6 Heist]~s~ All suspects have been neutralized or arrested. Good work, officer.");
                LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");
                End();
            }
        }

        public override void End()
        {
            _calloutEnded = true;

            CleanUpPed(_traceyDeSanta);
            CleanUpPed(_amandaDeSanta);
            CleanUpPed(_maryann);
            CleanUpPed(_luciaPed);
            CleanUpPed(_hostage);

            SafeDeleteBlip(ref _calloutBlip);
            SafeDeleteBlip(ref _traceyBlip);
            SafeDeleteBlip(ref _amandaBlip);
            SafeDeleteBlip(ref _maryannBlip);
            SafeDeleteBlip(ref _luciaBlip);

            base.End();
        }

        // ── Helpers ──────────────────────────────────────────────────────────

        private static void ArmPed(Ped ped, WeaponHash weapon)
        {
            if (!IsPedValid(ped)) return;
            ped.Inventory.GiveNewWeapon(weapon, 999, true);
        }

        private static void MakePedHostile(Ped ped)
        {
            if (!IsPedValid(ped)) return;

            ped.BlockPermanentEvents = false;
            ped.IsPersistent = true;

            NativeFunction.Natives.SET_PED_RELATIONSHIP_GROUP_HASH(ped, NativeFunction.Natives.GET_HASH_KEY<uint>("HATES_PLAYER"));
            NativeFunction.Natives.SET_RELATIONSHIP_BETWEEN_GROUPS(5,
                NativeFunction.Natives.GET_HASH_KEY<uint>("HATES_PLAYER"),
                NativeFunction.Natives.GET_HASH_KEY<uint>("COP"));

            ped.Tasks.FightAgainstClosestHatedTarget(150f);
        }

        private static bool IsActiveSuspect(Ped ped)
        {
            if (!IsPedValid(ped)) return false;
            return !ped.IsDead && !LSPD_First_Response.Mod.API.Functions.IsPedArrested(ped);
        }

        private static bool IsPedValid(Ped ped)
        {
            return ped != null && ped.IsValid() && ped.Exists();
        }

        private static void CleanUpPed(Ped ped)
        {
            if (!IsPedValid(ped)) return;
            ped.IsPersistent = false;
            ped.Dismiss();
        }

        private static void SafeDeleteBlip(ref Blip blip)
        {
            if (blip != null && blip.IsValid())
            {
                blip.Delete();
            }
            blip = null;
        }
    }
}
