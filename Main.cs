[assembly: Rage.Attributes.Plugin("JMCalloutsRemastered", Description = "LSPDFR Callout Pack", Author = "JM Modifications")]

namespace JMCalloutsRemastered
{

    public class Main : Plugin
    {
        public static bool CalloutInterface;
        private static bool CurrentSoundStopped = true;
        private static WaveOutEvent CurrentSound;

        public override void Initialize()
        {
            try
            {
                Functions.OnOnDutyStateChanged += Functions_OnOnDutyStateChanged;
                Game.AddConsoleCommands();
                Settings.LoadSettings();
            }
            catch (Exception ex)
            {
                Game.DisplayNotification("commonmenu", "mp_alerttriangle", "JM Callouts Remastered", "~r~Error Found", "~w~Please check JMCalloutsRemastered.log file for more details.");
                if(Settings.EnableDebugLogging)
                {
                    Game.DisplayHelp("An error occurred while initializing the plugin. Please check the log file for more details.");
                    LoggingManager.Log("JMCalloutsRemastered [LOG]: An error occurred while initializing the plugin: " + ex.Message);
                }
            }
        }



        private static void Functions_OnOnDutyStateChanged(bool onDuty)
        {
            bool flag = !onDuty;
            if (!flag)
            {

                GameFiber.StartNew(delegate
                {
                    RegisterCallouts();
                    Game.Console.Print();
                    Game.Console.Print("=============================================== JM Callouts Remastered by JM Modifications ================================================");
                    Game.Console.Print();
                    Game.Console.Print("[LOG]: Callouts and settings were loaded successfully.");
                    Game.Console.Print("[LOG]: The config file was loaded successfully.");
                    Game.Console.Print("[VERSION]: Detected Version: " + Assembly.GetExecutingAssembly().GetName().Version.ToString());
                    Game.Console.Print("[LOG]: Checking for a new JM Callouts Remastered version...");
                    Game.Console.Print();
                    Game.Console.Print();
                    Game.Console.Print("For support, Join the official Jon Jon Games Discord: https://discord.gg/N9KgZx4KUn");
                    Game.Console.Print();
                    Game.Console.Print();
                    Game.Console.Print("If you're banned from the Discord and want to appeal, file an appeal here: https://appeal.gg/N9KgZx4KUn");
                    Game.Console.Print();
                    Game.Console.Print();
                    Game.Console.Print("=============================================== JM Callouts Remastered by JM Modifications ================================================");
                    Game.Console.Print();

                    Game.DisplayNotification("web_jonjongames", "web_jonjongames", "JM Callouts Remastered", "~g~v" + Assembly.GetExecutingAssembly().GetName().Version.ToString() + " ~r~by ~o~JM Modifications", "~b~successfully loaded!");


                    bool helpMessages = Settings.HelpMessages;
                    if (helpMessages == true)
                    {
                        Game.DisplayHelp("You can change the settings in the JMCalloutsRemastered.ini at anytime", 5000);
                    }
                    else
                    {
                        LoggingManager.Log("Help messages are disabled. You can enable them in the JMCalloutsRemastered.ini file.");
                        return;
                    }

                    bool missionMessages = Settings.MissionMessages;
                    if (missionMessages == true)
                    {
                        BigMessageThread bigMessage = new BigMessageThread();
                        bigMessage.MessageInstance.ShowColoredShard("MISSION STARTED!", $"{OnDutyMessage.PickRandom()}", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
                    }
                    else
                    {
                        LoggingManager.Log("Mission messages are disabled. You can enable them in the JMCalloutsRemastered.ini file.");
                        return;
                    }

                    bool consoleCommandHelp = Settings.ConsoleCommandHelp;
                    if(consoleCommandHelp == true)
                    {
                        Game.DisplayHelp("If you are having issues with the ~y~" + Settings.EndCall.ToString() + "~w~ key, You can use the console command 'EndCurrentJMCalloutsRemasteredCallout' to end the current callout.");
                    }
                    else
                    {
                        LoggingManager.Log("Console command help is disabled. You can enable it in the JMCalloutsRemastered.ini file.");
                        return;
                    }

                    bool subtitleDisplay = Settings.Subtitles;
                    if (subtitleDisplay == true)
                    {
                        Game.LogTrivial("[LOG]: Subtitles are enabled.");
                        LoggingManager.Log("JMCallouts Remastered [LOG]: Subtitles are enabled.");
                    }
                    else
                    { 
                        Game.LogTrivial("[LOG]: Subtitles are disabled.");
                        LoggingManager.Log("JMCallouts Remastered [LOG]: Subtitles are disabled.");
                        Settings.Subtitles = false;
                        return;
                    }

                    VersionChecker.PluginCheck.IsUpdateAvailableAsync().GetAwaiter().GetResult();

                    GameFiber.Wait(300);
                });
            }
        }

        private static void RegisterCallouts()
        {
            if (Functions.GetAllUserPlugins().ToList().Any(a => a != null && a.FullName.Contains("CalloutInterface")) == true)
            {
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial("User has Callout Interface 1.4.1 by Opus INSTALLED. starting integration.......");
                    LoggingManager.Log("User has Callout Interface 1.4.1 by Opus INSTALLED. starting integration.......");
                }
                CalloutInterface = true;
            }
            else
            {
                if (Settings.EnableDebugLogging)
                {
                    Game.LogTrivial("User does NOT have CalloutInterface installed. Stopping integration....");
                    LoggingManager.Log("User does NOT have CalloutInterface installed. Stopping integration....");
                }
                CalloutInterface = false;
            }

            if (Settings.BluelineDispatch == true)
            {
                Game.DisplayNotification("3dtextures", "mpgroundlogo_cops", "Blueline Dispatch", "~g~ENABLED", "Starting blueline dispatch integration");
            }
            else
            {
                Game.DisplayNotification("3dtextures", "mpgroundlogo_cops", "Blueline Dispatch", "~r~DISABLED", "Blueline dispatch integration is disabled");
            }

            Game.Console.Print();
            Game.Console.Print();
            Game.Console.Print("================================================== JM Callouts Remastered ===================================================");
            Game.Console.Print();
            try
            {
                if (Settings._911HangUp) { Functions.RegisterCallout(typeof(_911HangUp)); }
                if (Settings.IllegalCampfireOnPublicBeach) { Functions.RegisterCallout(typeof(IllegalCampfireOnPublicBeach)); }
                if (Settings.IntoxicatedIndividual) { Functions.RegisterCallout(typeof(IntoxicatedIndividual)); }
                if (Settings.PossibleProstitution) { Functions.RegisterCallout(typeof(PossibleProstitution)); }
                if (Settings.PublicDisturbance) { Functions.RegisterCallout(typeof(PublicDisturbance)); }
                if (Settings.RefuseToLeave) { Functions.RegisterCallout(typeof(RefuseToLeave)); }
                if (Settings.RefuseToPay) { Functions.RegisterCallout(typeof(RefuseToPay)); }
                if (Settings.Soliciting) { Functions.RegisterCallout(typeof(Soliciting)); }
                if (Settings.TrespassingOnPrivateProperty) { Functions.RegisterCallout(typeof(TrespassingOnPrivateProperty)); }
                if (Settings.TrespassingOnRailRoadProperty) { Functions.RegisterCallout(typeof(TrespassingOnRailRoadProperty)); }
                if (Settings.TrespassingOnConstructionProperty) { Functions.RegisterCallout(typeof(TrespassingOnConstructionProperty)); }
                if (Settings.LostIndividual) { Functions.RegisterCallout(typeof(LostIndividual)); }
                if (Settings.DeadBody) { Functions.RegisterCallout(typeof(DeadBody)); }
                if (Settings.SolicitingDelPerro) { Functions.RegisterCallout(typeof(SolicitingDelPerro)); }
                if (Settings.StolenEmergencyVehicle) { Functions.RegisterCallout(typeof(StolenEmergencyVehicle)); }
                if (Settings.TrespassingOnSchoolGrounds) { Functions.RegisterCallout(typeof(TrespassingOnSchoolGrounds)); }
                if (Settings.PersonOnTheHighway) { Functions.RegisterCallout(typeof(PersonOnTheHighway)); }
                if (Settings.StolenConstructionEquipment) { Functions.RegisterCallout(typeof(StolenConstructionEquipment)); }
                if (Settings.DomesticDisturbance) { Functions.RegisterCallout(typeof(DomesticDisturbance)); }
                if (Settings.AbandonedCarOnRailroadTracks) { Functions.RegisterCallout(typeof(AbandonedCarOnRailroadTracks)); }
                if (Settings.Stalking) { Functions.RegisterCallout(typeof(Stalking)); }
                if (Settings.PurpleAlert) { Functions.RegisterCallout(typeof(PurpleAlert)); }
                if (Settings.PeepingTom) { Functions.RegisterCallout(typeof(PeepingTom)); }
                if (Settings.TheTacoDispute) { Functions.RegisterCallout(typeof(TheTacoDispute)); }
                if (Settings.SuspiciousPerson) { Functions.RegisterCallout(typeof(SuspiciousPerson)); }
                if (Settings.FirstAmendmentAuditors) { Functions.RegisterCallout(typeof(FirstAmendmentAuditors)); }
                if (Settings.Rocketman) { Functions.RegisterCallout(typeof(Rocketman)); }
                if (Settings.PrankCall) { Functions.RegisterCallout(typeof(PrankCall)); }
                if (Settings.InjuredPerson) { Functions.RegisterCallout(typeof(InjuredPerson)); }
                if (Settings.PersonCarryingAnExplosiveWeapon) { Functions.RegisterCallout(typeof(PersonCarryingAnExplosiveWeapon)); }
                if (Settings.HomelessPerson) { Functions.RegisterCallout(typeof(HomelessPerson)); }
                if (Settings.DomesticDisturbanceGrapeseed) { Functions.RegisterCallout(typeof(DomesticDisturbanceGrapeSeed)); }
                if (Settings.DomesticDistrubancePaletoBay) { Functions.RegisterCallout(typeof(DomesticDisturbancePaletoBay)); }
                if (Settings.DomesticDisturbanceSandyShores) { Functions.RegisterCallout(typeof(DomesticDisturbanceSandyShores)); }
                if (Settings.DomesticDisturbanceHarmony) { Functions.RegisterCallout(typeof(DomesticDisturbanceHarmony)); }
                if (Settings.PublicOrdinanceEasterEgg1) { Functions.RegisterCallout(typeof(PublicOrdinanceEasterEgg1)); }
                if (Settings.PublicOrdinanceEasterEgg2) { Functions.RegisterCallout(typeof(PublicOrdinanceEasterEgg2)); }
                if (Settings.BicycleBlockingRoadway) { Functions.RegisterCallout(typeof(BicycleBlockingRoadway)); }
                if (Settings.UnauthorizedAccessMovieStudio) { Functions.RegisterCallout(typeof(UnauthorizedAccessMovieStudio)); }
                if (Settings.StolenMoneyTruck) { Functions.RegisterCallout(typeof(StolenMoneyTruck)); }
                if (Settings.MaritalDispute) { Functions.RegisterCallout(typeof(MaritalDispute)); }
                if (Settings.SupervisorRequested) { Functions.RegisterCallout(typeof(SupervisorRequested)); }
                if (Settings.OfficerInvolvedShooting) { Functions.RegisterCallout(typeof(OfficerInvolvedShooting)); }
                if (Settings.TrespassingOnCasinoTrack) { Functions.RegisterCallout(typeof(TrespassingOnCasinoTrack)); }
                if (Settings.OfficerNotResponding) { Functions.RegisterCallout(typeof(OfficerNotResponding)); }
                if (Settings.IllegalProstitution) { Functions.RegisterCallout(typeof(IllegalProstitution)); }
                if (Settings.SquattersTrespassingOnAbandonedMotelProperty) { Functions.RegisterCallout(typeof(SquattersTrespassingOnAbandonedMotelProperty)); }
            }
            catch (Exception ex)
            {
                Game.Console.Print("[ERROR]: An error occurred while loading the callouts. Please check the log file for more details.");
                if (Settings.EnableDebugLogging == true)
                {
                    Game.LogTrivial("JM Callouts Remastered [LOG]: An error occurred while loading the callouts: " + ex.Message);
                    LoggingManager.Log("JM Callouts Remastered [LOG]: An error occurred while loading the callouts: " + ex.Message);
                }
                Game.DisplayNotification("commonmenu", "mp_alerttriangle", "JM Callouts Remastered", "~r~Error Found", "~w~Please check JMCalloutsRemastered.log file for more details.");
            }
            Game.Console.Print("[LOG]: All callouts of the JMCalloutsRemastered.ini were loaded successfully.");
            Game.Console.Print();
            Game.Console.Print("================================================== JM Callouts Remastered ===================================================");
            Game.Console.Print();

            Game.Console.Print("[LOG]: All callouts of the JMCalloutsRemastered.ini were loaded successfully.");
        }

        public override void Finally()
        {
            Game.DisplayNotification("web_jonjongames", "web_jonjongames", "JM Callouts Remastered", " ~r~by ~o~JM Modifications", "~b~successfully unloaded!");

            Game.LogTrivial("[JMCallouts LOG]: JM Callouts Remastered has successfully unloaded! Unregistering callouts.");
            BigMessageThread bigMessage = new BigMessageThread();

            NativeFunction.Natives.PLAY_SOUND_FRONTEND(-1, "Mission_Pass_Notify", "DLC_HEISTS_GENERAL_FRONTEND_SOUNDS", true);

            bigMessage.MessageInstance.ShowColoredShard("Mission Passed:", $"{OffDutyMessage.PickRandom()}", RAGENativeUI.HudColor.Green, RAGENativeUI.HudColor.Black, 5000);
        }

        private static void LoadConfig()
        {
            // Load the configuration file
            Settings.LoadSettings();
            LoggingManager.Log("JM Callouts Remastered configuration file loaded successfully.");
        }

        public static void PlayDialogue(string DialogueFolder, int MaxIndex)
        {
            InitializationFile initializationFile = new InitializationFile("plugins\\LSPDFR\\JMCalloutsRemastered.ini");
            bool flag = initializationFile.ReadBoolean("CivVoices", "Enabled", true);
            if (flag)
            {
                string text = "Dialogue" + new Random().Next(1, MaxIndex + 1).ToString();
                AudioFileReader audioFileReader = new AudioFileReader(string.Concat(new string[]
                {
            "plugins\\LSPDFR\\JMCalloutsRemastered\\dialogues\\",
            DialogueFolder,
            "\\",
            text,
            ".wav"
                }));
                VolumeSampleProvider volumeSampleProvider = new VolumeSampleProvider(WaveExtensionMethods.ToSampleProvider(audioFileReader));
                volumeSampleProvider.Volume = float.Parse(initializationFile.ReadString("CivVoices", "Volume", "100")) / 100f;
                WaveOutEvent waveOutEvent = new WaveOutEvent();
                WaveExtensionMethods.Init(waveOutEvent, volumeSampleProvider, false);
                bool flag2 = Main.CurrentSound != null;
                if (flag2)
                {
                    Main.CurrentSound.Stop();
                    Main.CurrentSound.Dispose();
                    Main.CurrentSound = null;
                }
                waveOutEvent.Play();
                Main.CurrentSound = waveOutEvent;
            }
        }

        public static void PlayDialogue(string DialogueFolder, int MaxIndex, bool WaitStop)
        {
            InitializationFile initializationFile = new InitializationFile("plugins\\LSPDFR\\JMCalloutsRemastered.ini");
            bool flag = initializationFile.ReadBoolean("CivVoices", "Enabled", true);
            if (flag)
            {
                string text = "Dialogue" + new Random().Next(1, MaxIndex + 1).ToString();
                AudioFileReader audioFileReader = new AudioFileReader(string.Concat(new string[]
                {
                    "plugins\\LSPDFR\\JMCalloutsRemastered\\dialogues\\",
                    DialogueFolder,
                    "\\",
                    text,
                    ".wav"
                }));
                VolumeSampleProvider volumeSampleProvider = new VolumeSampleProvider(WaveExtensionMethods.ToSampleProvider(audioFileReader));
                volumeSampleProvider.Volume = float.Parse(initializationFile.ReadString("CivVoices", "Volume", "100")) / 100f;
                WaveOutEvent waveOutEvent = new WaveOutEvent();
                WaveExtensionMethods.Init(waveOutEvent, volumeSampleProvider, false);
                bool flag2 = Main.CurrentSound != null;
                if (flag2)
                {
                    Main.CurrentSound.Stop();
                    Main.CurrentSound.Dispose();
                    Main.CurrentSound = null;
                }
                waveOutEvent.PlaybackStopped += Main.OutputDevice_PlaybackStopped;
                waveOutEvent.Play();
                Main.CurrentSoundStopped = false;
                Main.CurrentSound = waveOutEvent;
                GameFiber.WaitUntil(() => Main.CurrentSoundStopped);
            }
        }

        private static void OutputDevice_PlaybackStopped(object sender, StoppedEventArgs e)
        {
            Main.CurrentSoundStopped = true;
        }

        public static void PlayDialogue(string DialogueFolder, bool CustomIndex, int Index)
        {
            InitializationFile initializationFile = new InitializationFile("plugins\\LSPDFR\\JMCalloutsRemastered.ini");
            bool flag = initializationFile.ReadBoolean("CivVoices", "Enabled", true);
            if (flag)
            {
                string text = "Dialogue" + Index.ToString();
                AudioFileReader audioFileReader = new AudioFileReader(string.Concat(new string[]
                {
                    "plugins\\LSPDFR\\JMCalloutsRemastered\\dialogues\\",
                    DialogueFolder,
                    "\\",
                    text,
                    ".wav"
                }));
                VolumeSampleProvider volumeSampleProvider = new VolumeSampleProvider(WaveExtensionMethods.ToSampleProvider(audioFileReader));
                volumeSampleProvider.Volume = float.Parse(initializationFile.ReadString("CivVoices", "Volume", "100")) / 100f;
                WaveOutEvent waveOutEvent = new WaveOutEvent();
                WaveExtensionMethods.Init(waveOutEvent, volumeSampleProvider, false);
                bool flag2 = Main.CurrentSound != null;
                if (flag2)
                {
                    Main.CurrentSound.Stop();
                    Main.CurrentSound.Dispose();
                    Main.CurrentSound = null;
                }
                waveOutEvent.Play();
                Main.CurrentSound = waveOutEvent;
            }
        }

        public static void GenerateDialogue(string DialogueType)
        {
            string name = "JMCalloutsRemastered.Callouts.Dialogues." + DialogueType + ".xml";
            Assembly executingAssembly = Assembly.GetExecutingAssembly();
            using (Stream manifestResourceStream = executingAssembly.GetManifestResourceStream(name))
            {
                XElement xelement = XElement.Load(manifestResourceStream);
                IEnumerable<XElement> source = xelement.Descendants("Dialogue");
                Random random = new Random();
                int index = random.Next(0, source.Count<XElement>());
                XElement xelement2 = source.ElementAt(index);
                IEnumerable<XElement> source2 = source.ElementAt(index).Descendants("Line");
                for (int i = 0; i <= source2.Count<XElement>() - 1; i++)
                {
                    Game.DisplaySubtitle(source2.ElementAt(i).ToString());
                    GameFiber.Wait(2000);
                }
            }
        }
    }
}