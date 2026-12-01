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
        private readonly Vector3 _victimPosition = new Vector3(-11.2562f, -1429.7890f, 31.1015f);
        private readonly float _victimHeading = 358.6149f;

        private readonly Vector3 _suspect1Position = new Vector3(-10.8436f, -1432.7220f, 31.1168f);
        private readonly float _suspect1Heading = 69.0030f;

        private readonly Vector3 _suspect2Position = new Vector3(-9.7338f, -1439.5030f, 31.1016f);
        private readonly float _suspect2Heading = 23.8456f;

        private readonly Vector3 _suspect3Position = new Vector3(-17.8061f, -1440.0080f, 31.1016f);
        private readonly float _suspect3Heading = 304.3584f;

        private readonly Vector3 _suspect4Position = new Vector3(-13.3535f, -1429.1390f, 31.1015f);
        private readonly float _suspect4Heading = 113.4051f;

        private const int SuspectArmor = 1500;

        // Blips
        private Blip _calloutBlip;
        private Blip _traceyBlip;
        private Blip _amandaBlip;
        private Blip _maryannBlip;
        private Blip _luciaBlip;

        // Spawn position
        private readonly Vector3 _spawnPosition = new Vector3(-114.8210f, -1472.6800f, 33.8227f);

        private bool _calloutEnded;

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
            if (!base.OnCalloutAccepted())
            {
                return false;
            }

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_GTA6_Heist_Crime_02");

            if (Settings.EnableDebugLogging)
            {
                Game.LogTrivial("[JM Callouts Remastered Log]: GTA 6 Heist callout accepted!");
                LoggingManager.Log("[JM Callouts Remastered LOG]: GTA 6 Heist callout accepted!");
            }

            _traceyDeSanta = new Ped("ig_tracydisanto", _suspect1Position, _suspect1Heading);
            _amandaDeSanta = new Ped("ig_amandatownley", _suspect2Position, _suspect2Heading);
            _maryann = new Ped("ig_maryann", _suspect3Position, _suspect3Heading);
            _luciaPed = new Ped("a_f_y_hipster_04", _suspect4Position, _suspect4Heading);
            _hostage = new Ped("a_f_y_tourist_01", _victimPosition, _victimHeading);

            SetSuspectArmor(_traceyDeSanta);
            SetSuspectArmor(_amandaDeSanta);
            SetSuspectArmor(_maryann);
            SetSuspectArmor(_luciaPed);

            ArmPed(_traceyDeSanta, WeaponHash.Pistol);
            ArmPed(_amandaDeSanta, WeaponHash.MicroSMG);
            ArmPed(_maryann, WeaponHash.AssaultRifle);
            ArmPed(_luciaPed, WeaponHash.CarbineRifle);

            if (IsPedValid(_hostage))
            {
                _hostage.Tasks.PutHandsUp(-1, _traceyDeSanta);
                NativeFunction.Natives.SET_PED_RELATIONSHIP_GROUP_HASH(_hostage, NativeFunction.Natives.GET_HASH_KEY<uint>("CIVMALE"));
            }

            uint hostileRelationshipGroup = ConfigureHostileRelationships();
            MakePedHostile(_traceyDeSanta, hostileRelationshipGroup);
            MakePedHostile(_amandaDeSanta, hostileRelationshipGroup);
            MakePedHostile(_maryann, hostileRelationshipGroup);
            MakePedHostile(_luciaPed, hostileRelationshipGroup);

            _calloutBlip = new Blip(_spawnPosition, 40f)
            {
                Color = System.Drawing.Color.Red,
                Alpha = 0.5f,
                IsRouteEnabled = true
            };

            _traceyBlip = CreateSuspectBlip(_traceyDeSanta, "Tracey De Santa");
            _amandaBlip = CreateSuspectBlip(_amandaDeSanta, "Amanda De Santa");
            _maryannBlip = CreateSuspectBlip(_maryann, "Maryann");
            _luciaBlip = CreateSuspectBlip(_luciaPed, "Lucia Caminos");

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_GTA6_Heist_Crimes", _spawnPosition);

            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "JM Callouts Remastered", "GTA 6 Heist", "GTA 6 Heist In Progress!");
            Game.DisplayNotification("~r~[GTA 6 Heist]~s~ Armed suspects identified as known associates. ~y~Tracey De Santa~s~, ~y~Amanda De Santa~s~, ~y~Lucia Caminos~s~ and ~y~Maryann~s~ are robbing the location. Proceed with extreme caution.");

            return true;
        }

        public override void OnCalloutNotAccepted()
        {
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

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            base.Process();

            if (_calloutEnded)
            {
                return;
            }

            bool allSuspectsDown =
                !IsActiveSuspect(_traceyDeSanta) &&
                !IsActiveSuspect(_amandaDeSanta) &&
                !IsActiveSuspect(_maryann) &&
                !IsActiveSuspect(_luciaPed);

            if (!allSuspectsDown)
            {
                return;
            }

            Game.DisplayNotification("~g~[GTA 6 Heist]~s~ All suspects have been neutralized or arrested. Good work, officer.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");
            End();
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

        private static void SetSuspectArmor(Ped ped)
        {
            if (IsPedValid(ped))
            {
                ped.Armor = SuspectArmor;
            }
        }

        private static Blip CreateSuspectBlip(Ped ped, string name)
        {
            if (!IsPedValid(ped))
            {
                return null;
            }

            return new Blip(ped)
            {
                Color = System.Drawing.Color.Red,
                Name = name
            };
        }

        private static void ArmPed(Ped ped, WeaponHash weapon)
        {
            if (!IsPedValid(ped))
            {
                return;
            }

            ped.Inventory.GiveNewWeapon(weapon, 999, true);
        }

        private static uint ConfigureHostileRelationships()
        {
            uint hostileRelationshipGroup = NativeFunction.Natives.GET_HASH_KEY<uint>("HATES_PLAYER");
            uint copRelationshipGroup = NativeFunction.Natives.GET_HASH_KEY<uint>("COP");

            NativeFunction.Natives.SET_RELATIONSHIP_BETWEEN_GROUPS(
                5,
                hostileRelationshipGroup,
                copRelationshipGroup);

            return hostileRelationshipGroup;
        }

        private static void MakePedHostile(Ped ped, uint hostileRelationshipGroup)
        {
            if (!IsPedValid(ped))
            {
                return;
            }

            ped.BlockPermanentEvents = false;
            ped.IsPersistent = true;

            NativeFunction.Natives.SET_PED_RELATIONSHIP_GROUP_HASH(ped, hostileRelationshipGroup);
            ped.Tasks.FightAgainstClosestHatedTarget(150f);
        }

        private static bool IsActiveSuspect(Ped ped)
        {
            return IsPedValid(ped) && !ped.IsDead && !LSPD_First_Response.Mod.API.Functions.IsPedArrested(ped);
        }

        private static bool IsPedValid(Ped ped)
        {
            return ped != null && ped.IsValid() && ped.Exists();
        }

        private static void CleanUpPed(Ped ped)
        {
            if (!IsPedValid(ped))
            {
                return;
            }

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
