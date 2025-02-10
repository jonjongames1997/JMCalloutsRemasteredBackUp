using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Marital Dispute - Mirror Park", CalloutProbability.Medium, "A marital dispute in progress", "Code 2", "LSPD")]

    public class MaritalDispute : Callout
    {
        // General Variables //
        private static readonly string[] malePedList = new string[] { "u_m_y_abner", "a_m_o_acult_02", "a_m_m_afriamer_01", "u_m_m_aldinapoli", "s_m_y_ammucity_01", "s_m_m_ammucountry" };
        private static readonly string[] femalePedList = new string[] { "ig_abigail", "csb_anita", "cs_denise", "a_f_m_fatcult_01", "ig_magenta", "ig_tonya" };
        private static Ped victim;
        private static Ped victim2;
        private static Vector3 spawnpoint;
        private static Vector3 spawnpoint2;
        private static Blip blip1;
        private static Blip blip2;
        private static float vicHeading1;
        private static float vicHeading2;
        private static string malefemale;
        private static string copGender;
        private static int counter;


        public override bool OnBeforeCalloutDisplayed()
        {
            spawnpoint = new(1254.27f, -668.40f, 67.61f);
            vicHeading1 = 317.27f;
            spawnpoint2 = new(1249.22f, -654.97f, 67.72f);
            vicHeading2 = 209.94f;
            ShowCalloutAreaBlipBeforeAccepting(spawnpoint, 1000f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JMCallouts_MaritalDispute_Audio_01", spawnpoint);
            CalloutInterfaceAPI.Functions.SendMessage(this, "Marital Dispute in progress");
            CalloutMessage = "A couple arguing loudly non-stop. Caller mentioned the spouse is armed with a weapon.";
            CalloutPosition = spawnpoint;

            return base.OnBeforeCalloutDisplayed();
        }


        public override bool OnCalloutAccepted()
        {
            Game.LogTrivial("[JM Callouts Remastered Log]: Marital Dispute callout accepted!");
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Marital Dispute", "~b~Dispatch: ~w~Victim has been spotted. Respond ~r~Code 2~w~.");

            if (Settings.HelpMessages == true)
            {
                Game.DisplayHelp("Press ~y~" + Settings.EndCall + "~w~ at anytime to end the callout");
                Game.LogTrivial("JM Callouts Remastered [LOG]: Help Messages still enabled! You can turn it off in the JMCalloutsRemastered.ini");
            }
            else
            {
                Settings.HelpMessages = false;
                Game.LogTrivial("JM Callouts Remastered [LOG]: Help Messages have been disabled! You can turn it on in the JMCalloutsRemastered.ini");
            }

            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Respond_Code_2_Audio");

            victim = new Ped(malePedList[new Random().Next((int)malePedList.Length)], spawnpoint, vicHeading1);
            victim.IsPersistent = true;
            victim.BlockPermanentEvents = true;
            victim.IsValid();

            victim2 = new Ped(femalePedList[new Random().Next((int)femalePedList.Length)], spawnpoint2, vicHeading2);
            victim2.IsPersistent = true;
            victim2.BlockPermanentEvents = true;
            victim2.IsValid();

            blip1 = victim.AttachBlip();
            blip1.Color = System.Drawing.Color.Yellow;
            blip1.IsRouteEnabled = true;

            blip2 = victim2.AttachBlip();
            blip2.Color = System.Drawing.Color.Yellow;

            if (victim.IsMale)
                malefemale = "Sir";
            else
                malefemale = "Ma'am";

            if (MainPlayer.IsMale)
                copGender = "Sir";
            else
                copGender = "Ma'am";

            counter = 0;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if (victim) victim.Delete();
            if (victim2) victim2.Delete();
            if (blip1) blip1.Delete();
            if (blip2) blip2.Delete();

            base.OnCalloutNotAccepted();
        }

        public override void Process()
        {
            if(MainPlayer.DistanceTo(victim) <= 10f)
            {
                if (Settings.HelpMessages == true)
                {
                    Game.DisplayHelp("Press ~y~" + Settings.Dialog + "~w~ to interact with the ~r~Victim~w~.");
                }
                else
                {
                    Settings.HelpMessages = false;
                }

                if (Game.IsKeyDown(Settings.Dialog))
                {
                    counter++;

                    if(counter == 1)
                    {
                        Game.DisplaySubtitle("~b~You~w~: Hello, what's seems to be the issue?");
                    }
                    if(counter == 2)
                    {
                        victim.Tasks.PlayAnimation(new AnimationDictionary("anim@amb@casino@brawl@fights@argue@"), "arguement_loop_mp_m_brawler_01", -1f, AnimationFlags.UpperBodyOnly);
                        Game.DisplaySubtitle("~y~Victim~w~: The wife and I were arguing about how I keep coming home late drunk and shit. I told her that I'm having a boys night out.");
                    }
                    if(counter == 3)
                    {
                        Game.DisplaySubtitle("~b~You~w~: Ok. Go on.");
                    }
                    if(counter == 4)
                    {
                        Game.DisplaySubtitle("~y~Victim~w~: Then she grabbed her chancla and threw punches at me. I got a few bruises here and there but I'm fine.");
                    }
                    if(counter == 5)
                    {
                        Game.DisplaySubtitle("~b~You~w~: You sure you don't need medical attention?");
                    }
                    if(counter == 6)
                    {
                        Game.DisplaySubtitle("~Victim~w~: I was on my way to the hospital anyway, I can drive myself there. Thanks though, " + Settings.Rank + ".");
                    }
                    if(counter == 7)
                    {
                        Game.DisplaySubtitle("~b~You~w~: Would you like to press charges against her?");
                    }
                    if(counter == 8)
                    {
                        Game.DisplaySubtitle("~y~Vicim~w~: HELL YEAH! That woman is psycho crazy.");
                    }
                    if(counter == 9)
                    {
                        Game.DisplaySubtitle("~b~You~w~: Ok, I will take it from here. Stay stay tight and we'll go from here.");
                    }
                    if(counter == 10)
                    {
                        Game.DisplaySubtitle("~y~Victim~w~: Ok. No worries, " + Settings.Rank + ".");
                    }
                    if(counter == 11)
                    {
                        Game.DisplaySubtitle("Convo ended. Deal with the situation you may see fit.");
                    }
                    if(counter == 12)
                    {
                        Game.DisplaySubtitle("~rSuspect~w~: You motherfucker you! Now you get what you dewserved, you ungrateful prick! I'll see you in hell!");
                        victim2.Inventory.GiveNewWeapon("WEAPON_GUSENBERG", 9999, true);
                        victim2.Tasks.FightAgainst(victim);
                        victim2.Armor = 1000;
                    }
                }
            }

            if (MainPlayer.IsDead) End();

            if (Game.IsKeyDown(Settings.EndCall)) End();

            base.Process();
        }

        public override void End()
        {
            if (victim) victim.Dismiss();
            if (victim2) victim2.Dismiss();
            if (blip1) blip1.Delete();
            if (blip2) blip2.Delete();
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "~w~JM Callouts Remastered", "~w~Marital Dispute", "~b~You~w~: Dispatch, we are ~g~Code 4~w~. Show me back 10-8.");
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudio("JMCallouts_Code_4_Audio");

            base.End();

            Game.LogTrivial("[LOG]: JM Callouts Remastered - Marital Dispute is Code 4!");
        }
    }
}
