using CalloutInterfaceAPI;

namespace JMCalloutsRemastered.Callouts
{

    [CalloutInterface("[JM Callouts] Disabled Parking Without a Permit", CalloutProbability.Medium, "A vehicle is parked in a disabled parking space without a permit.", "Code 2", "LSPD")]
    public class DisabledParkingWithoutAPermit : Callout
    {
        private static Vehicle suspectVehicle;
        private static Vector3 parkingSpot;
        private static Blip vehicleBlip;
        private Texture _texture;
        private bool _displayPermit = false;
        private bool _textureInitialized = false;

        public override bool OnBeforeCalloutDisplayed()
        {
            // Example: Set a disabled parking spot location
            parkingSpot = new(440.0f, -981.0f, 30.7f); // Replace with actual disabled parking spot coordinates
            ShowCalloutAreaBlipBeforeAccepting(parkingSpot, 100f);
            LSPD_First_Response.Mod.API.Functions.PlayScannerAudioUsingPosition("JM_Callouts_Disabled_Parking_Without_Permit", parkingSpot);
            CalloutInterfaceAPI.Functions.SendMessage(this, "A vehicle is parked in a disabled parking space without a permit. Please respond to the location.");
            CalloutMessage = "Vehicle parked in disabled spot without permit.";
            CalloutPosition = parkingSpot;
            return base.OnBeforeCalloutDisplayed();
        }

        public override bool OnCalloutAccepted()
        {

            // Spawn a random vehicle at the parking spot
            suspectVehicle = new Vehicle("BLISTA", parkingSpot, 0f);
            suspectVehicle.IsPersistent = true;

            // Optionally, add a blip to the vehicle
            vehicleBlip = suspectVehicle.AttachBlip();
            vehicleBlip.Color = System.Drawing.Color.Blue;
            vehicleBlip.IsRouteEnabled = true;

            return base.OnCalloutAccepted();
        }

        public override void OnCalloutNotAccepted()
        {
            if(suspectVehicle != null && suspectVehicle.Exists())
            {
                suspectVehicle.Delete();  
            }

            base.OnCalloutNotAccepted();
        }

        private void InitTexture()
        {
            if (!_textureInitialized)
            {
                _texture = Game.CreateTextureFromFile("plugins\\LSPDFR\\JMCalloutsRemastered\\Textures\\DisabledParkingPermit.png");
                Game.RawFrameRender += RenderTexture;
                _textureInitialized = true;
            }
        }

        private void RenderTexture(object sender, GraphicsEventArgs e)
        {
            if (_displayPermit && _texture != null)
            {
                e.Graphics.DrawTexture(
                    _texture,
                    new RectangleF(
                        (float)Game.Resolution.Width / 1.6f,
                        (float)(Game.Resolution.Height / 12),
                        (float)_texture.Size.Width / 1.2f,
                        (float)_texture.Size.Height / 1.2f
                    )
                );
            }
        }

        public override void Process()
        {
            base.Process();

            if (MainPlayer.DistanceTo(parkingSpot) < 5f && Game.IsKeyDown(Settings.Dialog))
            {
                Game.DisplayNotification("~b~You have investigated the vehicle. No permit was found.");
                _displayPermit = false;
            }
            else if (MainPlayer.DistanceTo(parkingSpot) < 5f)
            {
                Game.DisplaySubtitle("~b~You have investigated the vehicle. Permit was found.");
                _displayPermit = true;
            }
            else
            {
                _displayPermit = false;
            }

            if (MainPlayer.IsDead || Game.IsKeyDown(Settings.EndCall))
            {
                bool missionMessages = Settings.MissionMessages;
                if (missionMessages == true)
                {
                    BigMessageThread bigMessage = new BigMessageThread();
                    bigMessage.MessageInstance.ShowColoredShard("MISSION FAILED!", "You'll get 'em next time!", RAGENativeUI.HudColor.Red, RAGENativeUI.HudColor.Black, 5000);
                }
                else
                {
                    missionMessages = false;
                    return;
                }

                End();
            }
        }

        public override void End()
        {
            if (vehicleBlip != null) vehicleBlip.Delete();
            if (suspectVehicle != null && suspectVehicle.Exists()) suspectVehicle.Delete();

            if (_textureInitialized)
            {
                Game.RawFrameRender -= RenderTexture;
                _texture.Equals(null); // Clear the texture reference
                _texture = null;
                _textureInitialized = false;
            }

            base.End();
        }

    }
}
