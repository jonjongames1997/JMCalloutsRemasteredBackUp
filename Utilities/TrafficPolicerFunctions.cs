using Traffic_Policer;
using Traffic_Policer.API;
using Rage;
static class TrafficPolicerFunctions
{
    // Credit to Albo1125's Traffic Policer API pdf document for original code. https://www.lcpdfr.com/forums/topic/60902-using-albo1125s-apis/

    public static bool IsVehicleInsured(Vehicle veh)
    {
        return Traffic_Policer.API.Functions.IsVehicleInsured(veh);
    }
    public static void DisplayInsuranceStatusForVehicle(Vehicle veh)
    {
        bool insurancestatus = IsVehicleInsured(veh);
        switch (insurancestatus)
        {
            case true:
                Game.DisplayNotification("~b~Mors Mutual Insurance Status: ~g~INSURED");
        break;
            case false:
                Game.DisplayNotification("~b~Mors Mutual Insurance Status: ~r~UNINSURED");
        break;

        }
    }
    public static void SetPedDrugsLevels(Ped ped, bool Cannabis, bool Cocaine)
    {

        Traffic_Policer.API.Functions.SetPedDrugsLevels(ped, Cannabis, Cocaine);
    }
}
