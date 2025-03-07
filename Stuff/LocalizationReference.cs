using JMCalloutsRemastered;
using System;
using System.Collections.Generic;

namespace TAGsCallouts
{

    public static class Localization
    {
        public static string GetText(string key)
        {
            bool flag = Localization.Translations.ContainsKey(Localization.CurrentLanguage) && Localization.Translations[Localization.CurrentLanguage].ContainsKey(key);
            string result;
            if (flag)
            {
                result = Localization.Translations[Localization.CurrentLanguage][key];
            }
            else
            {
                result = "[MISSING:" + key + "]";
            }
            return result;
        }


        public static void SetLanguage(string language)
        {
            bool flag = Localization.Translations.ContainsKey(language);
            if (flag)
            {
                Localization.CurrentLanguage = language;
            }
        }


        public static string CurrentLanguage = "English";


        private static readonly Dictionary<string, Dictionary<string, string>> Translations = new Dictionary<string, Dictionary<string, string>>
        {
            {
                "English",
                new Dictionary<string, string>
                {
                    {
                        "AutoEndCallsMsg",
                        "[TC] You have ~r~Disabled ~w~'~o~AutoEndCall~w~', Remeber to press '~y~" + Settings.EndCall.ToString() + "~w~' to end the current call"
                    },
                    {
                        "main_endkey",
                        "Press the ~y~" + Settings.EndCall.ToString() + "~w~ key to end the current callout."
                    },
                    {
                        "main_interkey",
                        "Press '~y~" + Settings.Dialog.ToString() + "~w~' to talk to the suspect"
                    },
                    {
                        "main_dispatch",
                        "~y~Dispatch"
                    },
                    {
                        "steak_out_callout_message",
                        "Perform a Steak-out."
                    },
                    {
                        "steak_out_callout_advisory",
                        "~c~Reports of Suspicious Activity. Respond ~y~CODE-2~c~."
                    },
                    {
                        "steak_out_park_dispatch",
                        "~b~Dispatch:~w~ Park your vehicle and observe the area for suspicious activity."
                    },
                    {
                        "steak_out_player",
                        "Park nearby and stay in your vehicle."
                    },
                    {
                        "steak_out_observing",
                        "~y~Observing the area... Stay alert."
                    },
                    {
                        "steak_out_activity",
                        "~o~Suspicious activity detected! A suspect is fleeing the scene."
                    },
                    {
                        "steak_out_no_activity",
                        "~g~No suspicious activity detected. Dispatch notified."
                    },
                    {
                        "wlfc_sub1",
                        "~y~Suspect: ~w~Hi there Officer, how may I help you? Am I in any trouble? (1/5)"
                    },
                    {
                        "wlfc_sub2",
                        "~b~You: ~w~Hi. No no, you're not in any trouble. I'm just checking in on this address, as we've had a welfare check request come through. Apparently you hadn't answered your phone today and someone is concerned. Are you ok? (2/5)"
                    },
                    {
                        "wlfc_sub3",
                        "~y~Suspect: ~w~Oh nooo! I didn't mean to worry anyone. (3/5)"
                    },
                    {
                        "wlfc_sub4_1",
                        "~y~Suspect: ~w~I lost my phone on the bus today, I was actually just about to walk to the payphone down the road, to ring the bus depot to ask if it was handed in. (4/5)"
                    },
                    {
                        "wlfc_sub4_2",
                        "~y~Suspect: ~w~ Sorry my phone battery died. I forgot to charge it earlier! I noticed a missed call but, didn't think anything of it. (4/5)"
                    },
                    {
                        "wlfc_sub4_3",
                        "~y~Suspect: ~w~Let me check... Ohhh, My phone is on silent, haha! I'll call them back now. Sorry to cause such an inconvenience! (4/5)"
                    },
                    {
                        "wlfc_sub5_1",
                        "~b~You: ~w~Ouch. I'll let dispatch know that everything is algood here. Hopefully someone handed it in, at the bus depot! (5/5)"
                    },
                    {
                        "wlfc_sub5_2",
                        "~b~You: ~w~Alright, well as long as everything here is okay, I can leave you alone. You should return the missed call, the caller was really worried about you. (5/5)"
                    },
                    {
                        "wlfc_sub5_3",
                        "~b~You: ~w~No worries, I'm just glad that you're okay. I'll let dispatch know that everything is algood here. (5/5)"
                    },
                    {
                        "wlfc_complete",
                        "~b~Dispatch: ~w~The welfare check is complete. You can continue roleplaying this callout if you wish, but it has officially ended."
                    },
                    {
                        "wlfc_callmsg",
                        "[TC]~w~ Welfare Check"
                    },
                    {
                        "wlfc_calladv",
                        "A Call came through asking to check on their Friend. Hasn't Answered their phone all day. Respond ~y~CODE-2~c~."
                    },
                    {
                        "wlfc_callamb",
                        "We are going to call an ~y~ambulance~w~ to your current location, officer."
                    },
                    {
                        "wlfc_investigate",
                        "Investigate the area. If you don't find anyone here, then ~g~End~w~ the callout."
                    },
                    {
                        "wlfc_interact",
                        "Press ~y~Y ~w~to speak with the suspect."
                    },
                    {
                        "wlfc_noti1",
                        "~b~Dispatch:~w~ Someone called the police for a welfare check. Search the ~y~yellow area~w~ for the person. Respond with ~y~Code 2"
                    },
                    {
                        "wlfc_data",
                        "Loading ~g~Information~w~ of the ~y~LSPD Data~w~..."
                    },
                    {
                        "wlfc_title",
                        "Welfare Check"
                    },
                    {
                        "vof_callmsg",
                        "[TC] Vehicle On Fire"
                    },
                    {
                        "vof_calladv",
                        "~c~A Vehicle has been spotted on fire. Get to the scene and Call EMS/FIRE."
                    },
                    {
                        "vof_help1",
                        "Once at scene, Acess the Situation and help the Victim/s"
                    },
                    {
                        "vof_help2",
                        "Press '~y~ " + Settings.Interact.ToString() + " ~w~' to inspect the car"
                    },
                    {
                        "vof_nlkf1",
                        "~b~" + Settings.OfficerPlayerName + ":~w~ Inspects Car, Checks for Leaking Fuel."
                    },
                    {
                        "vof_nlkf2",
                        "~b~" + Settings.OfficerPlayerName + ": ~w~Checks on Dirver. Notices Driver is Passed out / D.O.A. (1/3)"
                    },
                    {
                        "vof_nlkf3",
                        "~y~GAME: ~w~Call for EMS/Fire to help Victim and put car out. (2/3)"
                    },
                    {
                        "vof_nlkf4",
                        "[TC] AllowAIFireEms is set to true in .ini, so callout will call for EMS Automatically, this can be DISABLED."
                    },
                    {
                        "vof_nlkf5",
                        "~y~GAME: ~w~You can now Handle the call how you would like to. (3/3)"
                    },
                    {
                        "vof_lkf1",
                        "~b~" + Settings.OfficerPlayerName + ": ~w~Notices Car is leaking fuel. (1/3)"
                    },
                    {
                        "vof_lkf2",
                        "~y~GAME: ~w~Step away from car incase of Explosion. Notify Dispatch and Fire. (2/3)"
                    },
                    {
                        "vof_lkf3",
                        "~y~GAME: ~w~You can now handle the Scene how ever you would like to. (3/3)"
                    },
                    {
                        "vof_lkf4",
                        "~y~GAME: ~w~You Notice that the car has stopped leaking fuel."
                    },
                    {
                        "csrb_callmsg",
                        "[TC] Store Robbery"
                    },
                    {
                        "csrb_calladv",
                        "A Conveinince Store has had A Silent Alarm tripped. Respond ~y~CODE-3~c~."
                    },
                    {
                        "csrb_sub1",
                        "~r~ SUSPECT: ~w~STAY AWAY YOU PIG"
                    },
                    {
                        "csrb_sub2",
                        "~r~ SUSPECT: ~w~DAYUM THE FIVE-0 IS HERE, RUNNNN"
                    },
                    {
                        "dga_callmsg",
                        "[TC] Dangerous Animal has been spotted"
                    },
                    {
                        "dga_calladv",
                        "~c~A WILD animal has been spotted. Go and Investigate the Scene."
                    },
                    {
                        "dga_title",
                        "~y~Wild Animal"
                    },
                    {
                        "dga_inv",
                        "[TC] Store Robbery"
                    },
                    {
                        "dga_1",
                        "~c~A Wild Animal has been spotted. Respond ~y~CODE-2~c~ and Determine if its dangerous."
                    },
                    {
                        "dga_2",
                        "~c~Reports have come in, stating that it's a Mountain Lion. Procced with ~o~Caution~c.~ "
                    },
                    {
                        "dga_hlp1",
                        "Investigate and Determine whether the Mountain Lion, is danerous or not."
                    },
                    {
                        "dga_hlp2",
                        "Press '" + Settings.Dialog.ToString() + "~w~' To speak to Animal"
                    },
                    {
                        "dga_sub1",
                        "~b~" + Settings.OfficerPlayerName + "~w~: Hiii there buddy, are you friendly?"
                    },
                    {
                        "dga_sub2",
                        "~o~Lion: Rooaarrrrr...."
                    },
                    {
                        "dga_sub3",
                        "~b~" + Settings.OfficerPlayerName + "~w~: Stay here buddy, stay friendly."
                    },
                    {
                        "dga_hlp3",
                        "If you can, call for animal control. Otherwise Press '~y~'I'~w~' and 'COUNTY Animal Control' will come for the animal. Just remember to self ~y~END ~w~Call when finished."
                    },
                    {
                        "dga_anctrl",
                        "~c~County Animal Control is on the way. The call will ~y~END ~w~ now"
                    },
                    {
                        "dbf_callmsg",
                        "[TC] Dead Person"
                    },
                    {
                        "dbf_calladv",
                        "~c~A Dead Body has been found. Respond ~y~CODE-3~c~ And investigate the scene"
                    },
                    {
                        "dbf_hlp1",
                        "The person need ~r~Medical Assistance"
                    },
                    {
                        "dtwk_callmsg",
                        "[TC] Detective Work"
                    },
                    {
                        "dtwk_noti1",
                        "~c~Get to the scene ASAP. When you are on scene go and talk to the head Detective."
                    },
                    {
                        "dtwk_noti2",
                        "Press '~y~" + Settings.Dialog.ToString() + "~c~:' to speak to the lead Detective."
                    },
                    {
                        "dtwk_sub1_1",
                        "~y~" + Settings.OfficerPlayerName + ":~w~ Hey "
                    },
                    {
                        "dtwk_sub1_2",
                        ". I was added to the call. What happened?"
                    },
                    {
                        "dtwk_sub2",
                        "~b~Detective:~w~ We've got a crime scene here. Take a look around... "
                    },
                    {
                        "dtwk_sub3",
                        "~b~Detective:~w~ The victim was found right here. See if you can find any clues."
                    },
                    {
                        "dtwk_sub4",
                        "~y~" + Settings.OfficerPlayerName + ":~w~Ok well that something we know for now. "
                    },
                    {
                        "dtwk_sub5",
                        "~b~Detective:~w~ Yep. Let me know if you find anything useful. "
                    },
                    {
                        "dtwk_sub6",
                        "~b~Detective:~w~ That's all I know for now."
                    },
                    {
                        "dtwk_hlp1",
                        "[TC] Press '~y~" + Settings.Interact.ToString() + "~c~' to see how many clues you have."
                    },
                    {
                        "mg_callmsg",
                        "[TC] Mugging in Progress"
                    },
                    {
                        "mg_title",
                        "~y~Mugging:"
                    },
                    {
                        "mg_spot",
                        "~c~A Mugging has been spotted. Respond ~r~CODE-3~c~ to the ~r~-SCENE-"
                    },
                    {
                        "mg_scenequick",
                        "Get to the ~r~-scene-~w~ Quickly."
                    },
                    {
                        "mg_sub1",
                        "~r~SUSPECT: ~w~Dayum the Five-O is here, gotta go.. Stay back PIGS!!!"
                    },
                    {
                        "osr_callmsg",
                        "[TC] Organized Street Race in Progress"
                    },
                    {
                        "osr_noti1",
                        "~b~Dispatch:~w~ Reports of an illegal street race in progress."
                    },
                    {
                        "pwg_callmsg",
                        "[TC] Person With A Gun In Public"
                    },
                    {
                        "pwg_title",
                        "~y~Person With A gun:"
                    },
                    {
                        "pwg_seen",
                        "~c~A Person with a gun has been seen in public. Respond ~r~CODE-3~c~ to the ~r~-SCENE-"
                    },
                    {
                        "pwg_sub1",
                        "~r~SUSPECT: ~w~Ohhhhh Sh*t, the police!!"
                    },
                    {
                        "sp_callmsg",
                        "[TC] Reports of Suspicious Activity"
                    },
                    {
                        "sp_calladv",
                        "~c~There have been reports of suspicious activity. Go and investigate the area. Respond ~y~CODE-2~c~."
                    },
                    {
                        "sp_hlp1",
                        "Investigate the area and question any suspicious person/s."
                    },
                    {
                        "sp_sub1",
                        "~o~Locate ~w~ the suspect and talk with them"
                    },
                    {
                        "sp_title",
                        "~y~Suspicious Person:"
                    },
                    {
                        "sp_noti1",
                        "~c~ The suspect is on the move, follow search new blipped area."
                    },
                    {
                        "sp_sub2",
                        "Catch the ~r~Wanted Suspect."
                    },
                    {
                        "pd_callmsg",
                        "[TC] Public Disturbance"
                    },
                    {
                        "pd_calladv",
                        "~c~A Witness has reported a Security Gaurd and Civilian arguing. Respond CODE-2 and Sort out Situation."
                    },
                    {
                        "pd_sir",
                        "Sir"
                    },
                    {
                        "pd_maam",
                        "Ma'am"
                    },
                    {
                        "pd_sub1",
                        "~b~" + Settings.OfficerPlayerName + "~w~: Hey guys, what seems to be the problem here? (1/11)"
                    },
                    {
                        "pd_sub2",
                        "~g~GAURD~w~: Hello offcier, This imbecile was causing a fuss with a few people. I stepped in and tried to calm them down. (2/11)"
                    },
                    {
                        "pd_sub3",
                        "~r~SUSPECT~w~: Nahhh man... Hes full of shit.. I ain't done nothin!! (3/11)"
                    },
                    {
                        "pd_sub4",
                        "~g~GAURD~w~: What do you mean. You were fighting with a couple just over there.. All because they looked over and saw you? (4/11)"
                    },
                    {
                        "pd_sub5",
                        "~r~SUSPECT~w~: Ayyeee... The fucckkkk. Nah bro I ain't do that.. You playin (5/11)"
                    },
                    {
                        "pd_sub6",
                        "~b~" + Settings.OfficerPlayerName + "~w~: Alright everyone needs to calm down. (6/11)"
                    },
                    {
                        "pd_sub7",
                        "~b~" + Settings.OfficerPlayerName + "~w~: Gaurd, do you have any security footage of the incident? (7/11)"
                    },
                    {
                        "pd_sub8",
                        "~g~GAURD~w~: Yeah I do.. Let me see ifff.. Here its on my phone. (8/11)"
                    },
                    {
                        "pd_sub9",
                        "~g~GAURD~w~: ~o~ *SHOWS YOU SECURITY FOOTAGE OF SUSPECT HARRASING A COUPLE. TIMESTAMPED ~w~'10 Minutes Ago'* (9/11)"
                    },
                    {
                        "pd_sub10",
                        "~b~" + Settings.OfficerPlayerName + "~w~: Ok, well this shows everything."
                    },
                    {
                        "pd_sub10_2",
                        ", As far as the security footage goes. You are guilty (10/11)"
                    },
                    {
                        "pd_sub11",
                        "~r~SUSPECT~w~: Ahhh shitt.... Nahh that must be FAKE!!!! (11/11)"
                    },
                    {
                        "pd_hlp1",
                        "~g~GAME~w~: Dialouge is Finished"
                    },
                    {
                        "pi_callmsg",
                        "[TC] Intoxicated person in public"
                    },
                    {
                        "pi_calladv",
                        "~c~An Intoxicated Individual has been spotted. Investigate the scene"
                    },
                    {
                        "pi_male",
                        "Male"
                    },
                    {
                        "pi_female",
                        "Female"
                    },
                    {
                        "pi_sir",
                        "Sir"
                    },
                    {
                        "pi_maam",
                        "Ma'am"
                    },
                    {
                        "pi_title",
                        "~y~Public Intoxication:"
                    },
                    {
                        "pi_noti1_1",
                        "~c~ There is a "
                    },
                    {
                        "pi_noti1_2",
                        " Intoxicated in public. Deal with the Intoxicated person"
                    },
                    {
                        "pi_sub1",
                        "~b~Player: ~s~Excuse me "
                    },
                    {
                        "pi_sub1_2",
                        ", Do you need any assistance? (1/4)"
                    },
                    {
                        "pi_sub2",
                        "~y~Suspect: ~s~Nahhh *hic* it's all *hic* finnne. (2/4)"
                    },
                    {
                        "pi_sub3",
                        "~b~Player: ~s~Being intoxicated in public is an Illegal Offense. I'm going to have to write you a citation. (3/4)"
                    },
                    {
                        "pi_sub4",
                        "~y~Suspect: ~s~A ciwhat? Get outta my facce. (4/4)"
                    },
                    {
                        "pi_sub5",
                        "~h~No Futher Dialouge. "
                    },
                    {
                        "pi_sub6",
                        "~h~Detain or Arrest the Suspect at your will."
                    },
                    {
                        "dv_callmsg",
                        "[TC] Domestic Violence"
                    },
                    {
                        "dv_calladv",
                        "A Neighbour has called to report a Domestic Incident in progress, Respond ~y~CODE-2~c~ and Investigate."
                    },
                    {
                        "dv_title",
                        ""
                    },
                    {
                        "dv_talktowitness",
                        "Press ~g~'" + Settings.Dialog.ToString() + "'~s~ To Talk to the ~h~~y~Witness"
                    },
                    {
                        "dv_1_sub1",
                        "~g~" + Settings.OfficerPlayerName + ": ~w~Hello Ma'am, there has been a report of Domestic Violence. Are you in any trouble?"
                    },
                    {
                        "dv_1_sub2",
                        "~y~Lady: ~w~Hi there officer, yes that is correct. My Husband hit me and then took off."
                    },
                    {
                        "dv_1_sub3",
                        "~g~" + Settings.OfficerPlayerName + ": ~w~Ok, Do you know what he was wearing? Which way he went? and what make and color the car is?"
                    },
                    {
                        "dv_1_sub4",
                        "~y~Lady: ~w~Im sorry, I can't remember what he was wearing. It was all a bit blurry afterwards. But he went '~o~That way~w~'."
                    },
                    {
                        "dv_1_sub5",
                        "~y~Lady: ~w~The car is a '~y~Sadler~w~' if that is any help"
                    },
                    {
                        "dv_1_sub6",
                        "~g~" + Settings.OfficerPlayerName + ": ~w~Thank you ma'am, that is pleanty of help, Myself and some other officers will be on the lookout him."
                    },
                    {
                        "dv_1_sub7",
                        "~g~" + Settings.OfficerPlayerName + ": ~w~For the meantime, do you need any Medical Assintance?"
                    },
                    {
                        "dv_1_sub8",
                        "~y~Lady: ~w~Yes please, that would be much appreciated"
                    },
                    {
                        "dv_1_sub9",
                        "~g~" + Settings.OfficerPlayerName + ": ~w~No worries, I will call for EMS to come check you out ma'am"
                    },
                    {
                        "dv_1_sub10",
                        "NO MORE DIALOUGE. ~r~EMS ~s~HAS BEEN CALLED. PROCCED TO LOOK FOR THE ~r~SUSPECT."
                    },
                    {
                        "dv_trafficeinfo",
                        "Traffic Info:"
                    },
                    {
                        "dv_lastseen",
                        "~r~SUSPECT ~w~ was last seen on ~y~'Senora Way'~n~~w~Find the ~r~SUSPECT ~w~ and arrest them."
                    },
                    {
                        "dv_2_sub1",
                        "~g~" + Settings.OfficerPlayerName + ": ~w~Hello Sir, there has been a report of Domestic Violence. Are you in any trouble?"
                    },
                    {
                        "dv_2_sub2",
                        "~y~Man: ~w~Hi there officer, yes that is correct. My Wife hit me and then took off."
                    },
                    {
                        "dv_2_sub3",
                        "~g~" + Settings.OfficerPlayerName + ": ~w~Ok, Do you know what she was wearing? Which way she went? and what make and color the car is?"
                    },
                    {
                        "dv_2_sub4",
                        "~y~Man: ~w~Im sorry, I can't remember what she was wearing. It was all a bit blurry afterwards. But she went '~o~That way~w~'."
                    },
                    {
                        "dv_2_sub5",
                        "~y~Man: ~w~The car is a '~y~Sadler~w~' if that is any help"
                    },
                    {
                        "dv_2_sub6",
                        "~g~" + Settings.OfficerPlayerName + ": ~w~Thank you Sir, that is pleanty of help, Myself and some other officers will be on the lookout her."
                    },
                    {
                        "dv_2_sub7",
                        "~g~" + Settings.OfficerPlayerName + ": ~w~For the meantime, do you need any Medical Assintance?"
                    },
                    {
                        "dv_2_sub8",
                        "~y~Man: ~w~Yes please, that would be much appreciated"
                    },
                    {
                        "dv_2_sub9",
                        "~g~" + Settings.OfficerPlayerName + ": ~w~No worries, I will call for EMS to come check you out Sir"
                    },
                    {
                        "dv_2_sub10",
                        "NO MORE DIALOUGE. ~r~EMS ~s~HAS BEEN CALLED. PROCCED TO LOOK FOR THE ~r~SUSPECT."
                    },
                    {
                        "fwa_callmsg",
                        ""
                    },
                    {
                        "fwa_calladv",
                        ""
                    }
                }
            },
            {
                "Spanish",
                new Dictionary<string, string>
                {
                    {
                        "AutoEndCallsMsg",
                        "[TC] Has ~r~deshabilitado~w~ '~o~AutoEndCall~w~', recuerda presionar '~y~" + Settings.EndCall.ToString() + "~w~' para finalizar la llamada actual"
                    },
                    {
                        "main_endkey",
                        "Presiona la tecla ~y~" + Settings.EndCall.ToString() + "~w~ para finalizar la llamada actual."
                    },
                    {
                        "main_interkey",
                        "Presiona '~y~" + Settings.Dialog.ToString() + "~w~' para hablar con el sospechoso"
                    },
                    {
                        "main_dispatch",
                        "~y~Despacho"
                    },
                    {
                        "steak_out_callout_message",
                        "Realiza una vigilancia."
                    },
                    {
                        "steak_out_callout_advisory",
                        "~c~Informes de actividad sospechosa. Responde ~y~CÓDIGO-2~c~."
                    },
                    {
                        "steak_out_park_dispatch",
                        "~b~Despacho:~w~ Estaciona tu vehículo y observa la zona en busca de actividad sospechosa."
                    },
                    {
                        "steak_out_player",
                        "Aparca cerca y quédate en tu vehículo."
                    },
                    {
                        "steak_out_observing",
                        "~y~Observando la zona... Mantente alerta."
                    },
                    {
                        "steak_out_activity",
                        "~o~¡Actividad sospechosa detectada! Un sospechoso está huyendo de la escena."
                    },
                    {
                        "steak_out_no_activity",
                        "~g~No se detectó actividad sospechosa. Despacho notificado."
                    },
                    {
                        "wlfc_sub1",
                        "~y~Sospechoso: ~w~Hola, oficial. ¿En qué puedo ayudarle? ¿Estoy en problemas? (1/5)"
                    },
                    {
                        "wlfc_sub2",
                        "~b~Tú: ~w~Hola. No, no estás en problemas. Solo estoy revisando esta dirección porque recibimos una solicitud de verificación de bienestar. Al parecer, no has respondido tu teléfono hoy y alguien está preocupado. ¿Estás bien? (2/5)"
                    },
                    {
                        "wlfc_sub3",
                        "~y~Sospechoso: ~w~¡Oh nooo! No quería preocupar a nadie. (3/5)"
                    },
                    {
                        "wlfc_sub4_1",
                        "~y~Sospechoso: ~w~Perdí mi teléfono en el autobús hoy. Justo iba a caminar hasta la cabina telefónica para llamar a la terminal y preguntar si lo han entregado. (4/5)"
                    },
                    {
                        "wlfc_sub4_2",
                        "~y~Sospechoso: ~w~Lo siento, se me acabó la batería del teléfono. ¡Olvidé cargarlo antes! Vi una llamada perdida, pero no le di importancia. (4/5)"
                    },
                    {
                        "wlfc_sub4_3",
                        "~y~Sospechoso: ~w~Déjame ver... ¡Ohhh, mi teléfono estaba en silencio, jaja! Los llamaré de vuelta ahora. ¡Siento haber causado esta molestia! (4/5)"
                    },
                    {
                        "wlfc_sub5_1",
                        "~b~Tú: ~w~Vaya. Informaré a la central de que todo está bien aquí. ¡Ojalá alguien lo haya entregado en la terminal de autobuses! (5/5)"
                    },
                    {
                        "wlfc_sub5_2",
                        "~b~Tú: ~w~Está bien, mientras todo esté en orden aquí, te dejo tranquilo. Deberías devolver la llamada, la persona estaba muy preocupada por ti. (5/5)"
                    },
                    {
                        "wlfc_sub5_3",
                        "~b~Tú: ~w~No hay problema, solo me alegra saber que estás bien. Informaré a la central de que todo está en orden aquí. (5/5)"
                    },
                    {
                        "wlfc_complete",
                        "~b~Central: ~w~La verificación de bienestar está completa. Puedes seguir roleando esta llamada si lo deseas, pero ha finalizado oficialmente."
                    },
                    {
                        "wlfc_callmsg",
                        "[TC]~w~ Verificación de bienestar"
                    },
                    {
                        "wlfc_calladv",
                        "Una llamada reportó preocupación por un amigo que no ha contestado el teléfono en todo el día. Responde ~y~CÓDIGO-2~c~."
                    },
                    {
                        "wlfc_callamb",
                        "Vamos a llamar una ~y~ambulancia~w~ a tu ubicación actual, oficial."
                    },
                    {
                        "wlfc_investigate",
                        "Investiga el área. Si no encuentras a nadie, ~g~termina~w~ la llamada."
                    },
                    {
                        "wlfc_interact",
                        "Presiona ~y~Y ~w~para hablar con el sospechoso."
                    },
                    {
                        "wlfc_noti1",
                        "~b~Despacho:~w~ Alguien llamó a la policía para realizar una verificación de bienestar. Busca en el área ~y~amarilla~w~ a la persona. Responde con ~y~Código 2"
                    },
                    {
                        "wlfc_data",
                        "Cargando ~g~Información~w~ de los datos ~y~LSPD~w~..."
                    },
                    {
                        "wlfc_title",
                        "Verificación de Bienestar"
                    },
                    {
                        "vof_callmsg",
                        "[TC] Vehículo en llamas"
                    },
                    {
                        "vof_calladv",
                        "~c~Se ha avistado un vehículo en llamas. Llega a la escena y llama a EMS/BOMBEROS."
                    },
                    {
                        "vof_help1",
                        "Una vez en la escena, evalúa la situación y ayuda a la(s) víctima(s)."
                    },
                    {
                        "vof_help2",
                        "Presiona '~y~ " + Settings.Interact.ToString() + " ~w~' para inspeccionar el vehículo."
                    },
                    {
                        "vof_nlkf1",
                        "~b~" + Settings.OfficerPlayerName + ":~w~ Inspecciona el vehículo y revisa si hay fuga de combustible."
                    },
                    {
                        "vof_nlkf2",
                        "~b~{Settings.PlayerName}: ~w~Revisa al conductor. Nota que está inconsciente o fallecido. (1/3)"
                    },
                    {
                        "vof_nlkf3",
                        "~y~JUEGO: ~w~Llama a EMS/Bomberos para ayudar a la víctima y extinguir el fuego. (2/3)"
                    },
                    {
                        "vof_nlkf4",
                        "[TC] AllowAIFireEms está configurado en 'true' en .ini, por lo que la llamada solicitará EMS automáticamente. Esto se puede DESACTIVAR."
                    },
                    {
                        "vof_nlkf5",
                        "~y~JUEGO: ~w~Ahora puedes manejar la llamada como prefieras. (3/3)"
                    },
                    {
                        "vof_lkf1",
                        "~b~" + Settings.OfficerPlayerName + ": ~w~Nota que el vehículo está perdiendo combustible. (1/3)"
                    },
                    {
                        "vof_lkf2",
                        "~y~JUEGO: ~w~Aléjate del vehículo en caso de explosión. Notifica a la central y a los bomberos. (2/3)"
                    },
                    {
                        "vof_lkf3",
                        "~y~JUEGO: ~w~Ahora puedes manejar la escena como prefieras. (3/3)"
                    },
                    {
                        "vof_lkf4",
                        "~y~JUEGO: ~w~Notas que el vehículo ha dejado de perder combustible."
                    },
                    {
                        "csrb_callmsg",
                        "[TC] Robo en Tienda"
                    },
                    {
                        "csrb_calladv",
                        "Se ha activado una alarma silenciosa en una tienda de conveniencia. Responde ~y~CÓDIGO-3~c~."
                    },
                    {
                        "csrb_sub1",
                        "~r~SOSPECHOSO: ~w~¡ALÉJATE, CERDO!"
                    },
                    {
                        "csrb_sub2",
                        "~r~SOSPECHOSO: ~w~¡MALDICIÓN, LA POLICÍA ESTÁ AQUÍ, CORRAN!"
                    },
                    {
                        "dga_callmsg",
                        "[TC] Se ha avistado un Animal Peligroso"
                    },
                    {
                        "dga_calladv",
                        "~c~Se ha avistado un animal salvaje. Ve e investiga la escena."
                    },
                    {
                        "dga_title",
                        "~y~Animal Salvaje"
                    },
                    {
                        "dga_inv",
                        "[TC] Robo en Tienda"
                    },
                    {
                        "dga_1",
                        "~c~Se ha avistado un animal salvaje. Responde ~y~CÓDIGO-2~c~ y determina si es peligroso."
                    },
                    {
                        "dga_2",
                        "~c~Los informes indican que es un puma. Procede con ~o~precaución~c.~"
                    },
                    {
                        "dga_hlp1",
                        "Investiga y determina si el puma es peligroso o no."
                    },
                    {
                        "dga_hlp2",
                        "Presiona '" + Settings.Dialog.ToString() + "~w~' para hablar con el animal"
                    },
                    {
                        "dga_sub1",
                        "~b~" + Settings.OfficerPlayerName + "~w~: Hola amigo, ¿eres amigable?"
                    },
                    {
                        "dga_sub2",
                        "~o~León: ¡Rooaarrrrr!"
                    },
                    {
                        "dga_sub3",
                        "~b~" + Settings.OfficerPlayerName + "~w~: Quédate aquí amigo, sé amigable."
                    },
                    {
                        "dga_hlp3",
                        "Si puedes, llama al control de animales. De lo contrario, presiona '~y~'I'~w~' y 'CONTROL DE ANIMALES DEL CONDADO' vendrá por el animal. Solo recuerda ~y~TERMINAR ~w~la llamada cuando hayas terminado."
                    },
                    {
                        "dga_anctrl",
                        "~c~El control de animales del condado está en camino. La llamada ~y~TERMINARÁ ~w~ ahora."
                    },
                    {
                        "dbf_callmsg",
                        "[TC] Persona Fallecida"
                    },
                    {
                        "dbf_calladv",
                        "~c~Se ha encontrado un cadáver. Responde ~y~CÓDIGO-3~c~ e investiga la escena"
                    },
                    {
                        "dbf_hlp1",
                        "La persona necesita ~r~asistencia médica"
                    },
                    {
                        "dtwk_callmsg",
                        "[TC] Trabajo de Detective"
                    },
                    {
                        "dtwk_noti1",
                        "~c~Dirígete a la escena lo antes posible. Una vez allí, habla con el detective principal."
                    },
                    {
                        "dtwk_noti2",
                        "Presiona '~y~" + Settings.Dialog.ToString() + "~c~:' para hablar con el detective principal."
                    },
                    {
                        "dtwk_sub1_1",
                        "~y~" + Settings.OfficerPlayerName + ":~w~ Hola "
                    },
                    {
                        "dtwk_sub1_2",
                        ". Me asignaron a este caso. ¿Qué ha sucedido?"
                    },
                    {
                        "dtwk_sub2",
                        "~b~Detective:~w~ Tenemos una escena del crimen aquí. Échale un vistazo... "
                    },
                    {
                        "dtwk_sub3",
                        "~b~Detective:~w~ La víctima fue encontrada justo aquí. Ve si puedes encontrar alguna pista."
                    },
                    {
                        "dtwk_sub4",
                        "~y~" + Settings.OfficerPlayerName + ":~w~ Bien, eso es algo que sabemos por ahora. "
                    },
                    {
                        "dtwk_sub5",
                        "~b~Detective:~w~ Sí. Avísame si encuentras algo útil. "
                    },
                    {
                        "dtwk_sub6",
                        "~b~Detective:~w~ Eso es todo lo que sé por ahora."
                    },
                    {
                        "dtwk_hlp1",
                        "[TC] Presiona '~y~" + Settings.Interact.ToString() + "~c~' para ver cuántas pistas has encontrado."
                    },
                    {
                        "mg_callmsg",
                        "[TC] Asalto en Progreso"
                    },
                    {
                        "mg_title",
                        "~y~Asalto:"
                    },
                    {
                        "mg_spot",
                        "~c~Se ha detectado un asalto. Responde ~r~CÓDIGO-3~c~ a la ~r~-ESCENA-"
                    },
                    {
                        "mg_scenequick",
                        "Llega a la ~r~-escena-~w~ rápidamente."
                    },
                    {
                        "mg_sub1",
                        "~r~SOSPECHOSO: ~w~¡Maldición, la poli está aquí! Tengo que irme... ¡Atrás, CERDOS!!!"
                    },
                    {
                        "osr_callmsg",
                        "[TC] Carrera Callejera Ilegal en Progreso"
                    },
                    {
                        "osr_noti1",
                        "~b~Despacho:~w~ Informes de una carrera callejera ilegal en progreso."
                    },
                    {
                        "pwg_callmsg",
                        "[TC] Persona Con Un Arma En Público"
                    },
                    {
                        "pwg_title",
                        "~y~Persona Con Un Arma:"
                    },
                    {
                        "pwg_seen",
                        "~c~Se ha visto a una persona con un arma en público. Responde ~r~CÓDIGO-3~c~ a la ~r~-ESCENA-"
                    },
                    {
                        "pwg_sub1",
                        "~r~SOSPECHOSO: ~w~Ohhhhh Mierda, ¡la policía!!"
                    },
                    {
                        "sp_callmsg",
                        "[TC] Informes de Actividad Sospechosa"
                    },
                    {
                        "sp_calladv",
                        "~c~Se han recibido informes de actividad sospechosa. Ve e investiga la zona. Responde ~y~CÓDIGO-2~c~."
                    },
                    {
                        "sp_hlp1",
                        "Investiga el área y cuestiona a cualquier persona sospechosa."
                    },
                    {
                        "sp_sub1",
                        "~o~Ubica ~w~ al sospechoso y habla con él."
                    },
                    {
                        "sp_title",
                        "~y~Persona Sospechosa:"
                    },
                    {
                        "sp_noti1",
                        "~c~ El sospechoso está en movimiento, sigue la nueva zona marcada."
                    },
                    {
                        "sp_sub2",
                        "Atrapa al ~r~sospechoso buscado."
                    },
                    {
                        "pd_callmsg",
                        "[TC] Altercado Público"
                    },
                    {
                        "pd_calladv",
                        "~c~Un testigo ha informado que un guardia de seguridad y un civil están discutiendo. Responde CÓDIGO-2 y resuelve la situación."
                    },
                    {
                        "pd_sir",
                        "Señor"
                    },
                    {
                        "pd_maam",
                        "Señora"
                    },
                    {
                        "pd_sub1",
                        "~b~" + Settings.OfficerPlayerName + "~w~: Hola, ¿cuál es el problema aquí? (1/11)"
                    },
                    {
                        "pd_sub2",
                        "~g~GUARDIA~w~: Hola oficial, este imbécil estaba causando problemas con algunas personas. Intervine e intenté calmarlo. (2/11)"
                    },
                    {
                        "pd_sub3",
                        "~r~SOSPECHOSO~w~: Nahhh hombre... Está mintiendo... ¡Yo no hice nada! (3/11)"
                    },
                    {
                        "pd_sub4",
                        "~g~GUARDIA~w~: ¿De qué hablas? Estabas peleando con una pareja justo allá... ¿Todo porque te miraron? (4/11)"
                    },
                    {
                        "pd_sub5",
                        "~r~SOSPECHOSO~w~: Ayyeee... Qué demonios. Nah bro, eso no pasó... Me estás acusando. (5/11)"
                    },
                    {
                        "pd_sub6",
                        "~b~" + Settings.OfficerPlayerName + "~w~: Está bien, todos deben calmarse. (6/11)"
                    },
                    {
                        "pd_sub7",
                        "~b~" + Settings.OfficerPlayerName + "~w~: Guardia, ¿tienes alguna grabación de seguridad del incidente? (7/11)"
                    },
                    {
                        "pd_sub8",
                        "~g~GUARDIA~w~: Sí, la tengo... Déjame ver... Aquí está en mi teléfono. (8/11)"
                    },
                    {
                        "pd_sub9",
                        "~g~GUARDIA~w~: ~o~ *MUESTRA IMÁGENES DE SEGURIDAD DEL SOSPECHOSO ACOSANDO A UNA PAREJA. MARCADO HACE ~w~'10 Minutos'* (9/11)"
                    },
                    {
                        "pd_sub10",
                        "~b~" + Settings.OfficerPlayerName + "~w~: Ok, esto lo muestra todo."
                    },
                    {
                        "pd_sub10_2",
                        ", Según las imágenes de seguridad, eres culpable. (10/11)"
                    },
                    {
                        "pd_sub11",
                        "~r~SOSPECHOSO~w~: Ahhh mierda... ¡Nooo, eso debe ser FALSO! (11/11)"
                    },
                    {
                        "pd_hlp1",
                        "~g~JUEGO~w~: Diálogo finalizado"
                    },
                    {
                        "pi_callmsg",
                        "[TC] Persona intoxicada en público"
                    },
                    {
                        "pi_calladv",
                        "~c~Se ha avistado a una persona intoxicada. Investiga la escena."
                    },
                    {
                        "pi_male",
                        "Hombre"
                    },
                    {
                        "pi_female",
                        "Mujer"
                    },
                    {
                        "pi_sir",
                        "Señor"
                    },
                    {
                        "pi_maam",
                        "Señora"
                    },
                    {
                        "pi_title",
                        "~y~Intoxicación pública:"
                    },
                    {
                        "pi_noti1_1",
                        "~c~ Hay una "
                    },
                    {
                        "pi_noti1_2",
                        " persona intoxicada en público. Maneja la situación."
                    },
                    {
                        "pi_sub1",
                        "~b~Jugador: ~s~Disculpe "
                    },
                    {
                        "pi_sub1_2",
                        ", ¿necesita ayuda? (1/4)"
                    },
                    {
                        "pi_sub2",
                        "~y~Sospechoso: ~s~Nahhh *hip* está todo *hip* biennn. (2/4)"
                    },
                    {
                        "pi_sub3",
                        "~b~Jugador: ~s~Estar intoxicado en público es un delito. Voy a tener que ponerte una multa. (3/4)"
                    },
                    {
                        "pi_sub4",
                        "~y~Sospechoso: ~s~¿Una qué? ¡Fuera de mi cara! (4/4)"
                    },
                    {
                        "pi_sub5",
                        "~h~No hay más diálogo."
                    },
                    {
                        "pi_sub6",
                        "~h~Detén o arresta al sospechoso según lo consideres necesario."
                    }
                }
            },
            {
                "French",
                new Dictionary<string, string>
                {
                    {
                        "AutoEndCallsMsg",
                        "[TC] Vous avez ~r~désactivé~w~ '~o~AutoEndCall~w~', n'oubliez pas d'appuyer sur '~y~" + Settings.EndCall.ToString() + "~w~' pour terminer l'appel en cours"
                    },
                    {
                        "main_endkey",
                        "Appuyez sur la touche ~y~" + Settings.EndCall.ToString() + "~w~ pour terminer l'appel en cours."
                    },
                    {
                        "main_interkey",
                        "Appuyez sur '~y~" + Settings.Dialog.ToString() + "~w~' pour parler au suspect"
                    },
                    {
                        "main_dispatch",
                        "~y~Dispatch"
                    },
                    {
                        "steak_out_callout_message",
                        "Effectuez une surveillance."
                    },
                    {
                        "steak_out_callout_advisory",
                        "~c~Signalement d'une activité suspecte. Répondez ~y~CODE-2~c~."
                    },
                    {
                        "steak_out_park_dispatch",
                        "~b~Dispatch:~w~ Garez votre véhicule et observez la zone pour toute activité suspecte."
                    },
                    {
                        "steak_out_player",
                        "Garez-vous à proximité et restez dans votre véhicule."
                    },
                    {
                        "steak_out_observing",
                        "~y~Observation de la zone... Restez vigilant."
                    },
                    {
                        "steak_out_activity",
                        "~o~Activité suspecte détectée ! Un suspect prend la fuite."
                    },
                    {
                        "steak_out_no_activity",
                        "~g~Aucune activité suspecte détectée. Dispatch notifié."
                    },
                    {
                        "wlfc_sub1",
                        "~y~Suspect: ~w~Bonjour, officier. Comment puis-je vous aider ? Suis-je en difficulté ? (1/5)"
                    },
                    {
                        "wlfc_sub2",
                        "~b~Vous: ~w~Bonjour. Non, vous n'êtes pas en difficulté. Je fais juste une vérification à cette adresse car nous avons reçu une demande de contrôle de bien-être. Apparemment, vous n'avez pas répondu au téléphone aujourd'hui et quelqu'un est inquiet. Tout va bien ? (2/5)"
                    },
                    {
                        "wlfc_sub3",
                        "~y~Suspect: ~w~Oh non ! Je ne voulais inquiéter personne. (3/5)"
                    },
                    {
                        "wlfc_sub4_1",
                        "~y~Suspect: ~w~J’ai perdu mon téléphone dans le bus aujourd’hui. J’allais justement me rendre à une cabine téléphonique pour appeler le dépôt et voir s’il a été retrouvé. (4/5)"
                    },
                    {
                        "wlfc_sub4_2",
                        "~y~Suspect: ~w~Désolé, la batterie de mon téléphone est morte. J’ai oublié de le charger plus tôt ! J’ai vu un appel manqué, mais je n’y ai pas prêté attention. (4/5)"
                    },
                    {
                        "wlfc_sub4_3",
                        "~y~Suspect: ~w~Voyons voir... Ohhh, mon téléphone était en silencieux, haha ! Je vais les rappeler tout de suite. Désolé pour le dérangement ! (4/5)"
                    },
                    {
                        "wlfc_sub5_1",
                        "~b~Vous: ~w~Aïe. Je vais informer la centrale que tout est en ordre ici. J’espère que quelqu’un l’a retrouvé au dépôt de bus ! (5/5)"
                    },
                    {
                        "wlfc_sub5_2",
                        "~b~Vous: ~w~D'accord, tant que tout va bien ici, je vous laisse tranquille. Vous devriez rappeler la personne qui a essayé de vous joindre, elle était très inquiète pour vous. (5/5)"
                    },
                    {
                        "wlfc_sub5_3",
                        "~b~Vous: ~w~Pas de souci, je suis juste content de savoir que vous allez bien. Je vais informer la centrale que tout est en ordre ici. (5/5)"
                    },
                    {
                        "wlfc_complete",
                        "~b~Centrale: ~w~Le contrôle de bien-être est terminé. Vous pouvez continuer à jouer ce scénario si vous le souhaitez, mais il est officiellement clos."
                    },
                    {
                        "wlfc_callmsg",
                        "[TC]~w~ Contrôle de bien-être"
                    },
                    {
                        "wlfc_calladv",
                        "Un appel a signalé une inquiétude concernant un ami qui n'a pas répondu au téléphone de toute la journée. Répondez en ~y~CODE-2~c~."
                    },
                    {
                        "wlfc_callamb",
                        "Nous allons appeler une ~y~ambulance~w~ à votre emplacement actuel, agent."
                    },
                    {
                        "wlfc_investigate",
                        "Examinez la zone. Si vous ne trouvez personne, ~g~Terminez~w~ l'appel."
                    },
                    {
                        "wlfc_interact",
                        "Appuyez sur ~y~Y ~w~pour parler avec le suspect."
                    },
                    {
                        "wlfc_noti1",
                        "~b~Dispatch:~w~ Quelqu'un a appelé la police pour une vérification de bien-être. Cherchez la personne dans la zone ~y~jaune~w~. Répondez avec ~y~Code 2"
                    },
                    {
                        "wlfc_data",
                        "Chargement des ~g~informations~w~ des données ~y~LSPD~w~..."
                    },
                    {
                        "wlfc_title",
                        "Vérification du Bien-être"
                    },
                    {
                        "vof_callmsg",
                        "[TC] Véhicule en feu"
                    },
                    {
                        "vof_calladv",
                        "~c~Un véhicule a été aperçu en feu. Rendez-vous sur place et appelez les pompiers/EMS."
                    },
                    {
                        "vof_help1",
                        "Une fois sur place, évaluez la situation et aidez la/les victime(s)."
                    },
                    {
                        "vof_help2",
                        "Appuyez sur '~y~" + Settings.Interact.ToString() + "~w~' pour inspecter le véhicule."
                    },
                    {
                        "vof_nlkf1",
                        "~b~" + Settings.OfficerPlayerName + ":~w~ Inspecte le véhicule et vérifie s'il y a une fuite de carburant."
                    },
                    {
                        "vof_nlkf2",
                        "~b~" + Settings.OfficerPlayerName + ": ~w~Vérifie l'état du conducteur. Remarque qu'il est inconscient ou décédé. (1/3)"
                    },
                    {
                        "vof_nlkf3",
                        "~y~JEU: ~w~Appelez les EMS/Pompiers pour aider la victime et éteindre le feu. (2/3)"
                    },
                    {
                        "vof_nlkf4",
                        "[TC] AllowAIFireEms est activé dans .ini, donc l'appel demandera automatiquement les EMS. Ceci peut être DÉSACTIVÉ."
                    },
                    {
                        "vof_nlkf5",
                        "~y~JEU: ~w~Vous pouvez maintenant gérer l'intervention comme vous le souhaitez. (3/3)"
                    },
                    {
                        "vof_lkf1",
                        "~b~" + Settings.OfficerPlayerName + " ~w~Remarque que le véhicule fuit du carburant. (1/3)"
                    },
                    {
                        "vof_lkf2",
                        "~y~JEU: ~w~Éloignez-vous du véhicule en cas d'explosion. Prévenez le dispatch et les pompiers. (2/3)"
                    },
                    {
                        "vof_lkf3",
                        "~y~JEU: ~w~Vous pouvez maintenant gérer la scène comme vous le souhaitez. (3/3)"
                    },
                    {
                        "vof_lkf4",
                        "~y~JEU: ~w~Vous remarquez que le véhicule a cessé de fuir du carburant."
                    },
                    {
                        "csrb_callmsg",
                        "[TC] Braquage de Magasin"
                    },
                    {
                        "csrb_calladv",
                        "Une alarme silencieuse s'est déclenchée dans une supérette. Répondez en ~y~CODE-3~c~."
                    },
                    {
                        "csrb_sub1",
                        "~r~SUSPECT: ~w~RECULEZ, FLIC !"
                    },
                    {
                        "csrb_sub2",
                        "~r~SUSPECT: ~w~MERDE, LES FLICS SONT LÀ, COUREZ !"
                    },
                    {
                        "dga_callmsg",
                        "[TC] Animal Dangereux Repéré"
                    },
                    {
                        "dga_calladv",
                        "~c~Un animal sauvage a été repéré. Allez enquêter sur la scène."
                    },
                    {
                        "dga_title",
                        "~y~Animal Sauvage"
                    },
                    {
                        "dga_inv",
                        "[TC] Braquage de Magasin"
                    },
                    {
                        "dga_1",
                        "~c~Un animal sauvage a été repéré. Répondez en ~y~CODE-2~c~ et déterminez s'il est dangereux."
                    },
                    {
                        "dga_2",
                        "~c~Les rapports indiquent qu'il s'agit d'un puma. Procédez avec ~o~prudence~c.~"
                    },
                    {
                        "dga_hlp1",
                        "Enquêtez et déterminez si le puma est dangereux ou non."
                    },
                    {
                        "dga_hlp2",
                        "Appuyez sur '" + Settings.Dialog.ToString() + "~w~' pour parler à l'animal"
                    },
                    {
                        "dga_sub1",
                        "~b~" + Settings.OfficerPlayerName + "~w~: Salut mon pote, tu es amical ?"
                    },
                    {
                        "dga_sub2",
                        "~o~Lion: Rooaarrrrr..."
                    },
                    {
                        "dga_sub3",
                        "~b~" + Settings.OfficerPlayerName + "~w~: Reste ici mon pote, reste tranquille."
                    },
                    {
                        "dga_hlp3",
                        "Si possible, appelez le contrôle des animaux. Sinon, appuyez sur '~y~'I'~w~' et 'SERVICE ANIMALIER DU COMTÉ' viendra chercher l'animal. N'oubliez pas de ~y~TERMINER ~w~l'appel lorsque vous avez fini."
                    },
                    {
                        "dga_anctrl",
                        "~c~Le service animalier du comté est en route. L'appel ~y~SE TERMINERA ~w~ maintenant."
                    },
                    {
                        "dbf_callmsg",
                        "[TC] Personne Décédée"
                    },
                    {
                        "dbf_calladv",
                        "~c~Un corps sans vie a été trouvé. Répondez en ~y~CODE-3~c~ et enquêtez sur la scène"
                    },
                    {
                        "dbf_hlp1",
                        "La personne a besoin d'~r~assistance médicale"
                    },
                    {
                        "dtwk_callmsg",
                        "[TC] Travail de Détective"
                    },
                    {
                        "dtwk_noti1",
                        "~c~Rendez-vous sur les lieux dès que possible. Une fois sur place, parlez au détective principal."
                    },
                    {
                        "dtwk_noti2",
                        "Appuyez sur '~y~" + Settings.Dialog.ToString() + "~c~:' pour parler au détective principal."
                    },
                    {
                        "dtwk_sub1_1",
                        "~y~" + Settings.OfficerPlayerName + ":~w~ Salut "
                    },
                    {
                        "dtwk_sub1_2",
                        ". J'ai été affecté à cette enquête. Que s'est-il passé ?"
                    },
                    {
                        "dtwk_sub2",
                        "~b~Détective:~w~ Nous avons une scène de crime ici. Jetez un coup d'œil... "
                    },
                    {
                        "dtwk_sub3",
                        "~b~Détective:~w~ La victime a été trouvée juste ici. Voyez si vous pouvez trouver des indices."
                    },
                    {
                        "dtwk_sub4",
                        "~y~" + Settings.OfficerPlayerName + ":~w~ D'accord, c'est déjà une information. "
                    },
                    {
                        "dtwk_sub5",
                        "~b~Détective:~w~ Oui. Faites-moi savoir si vous trouvez quelque chose d'utile. "
                    },
                    {
                        "dtwk_sub6",
                        "~b~Détective:~w~ C'est tout ce que je sais pour le moment."
                    },
                    {
                        "dtwk_hlp1",
                        "[TC] Appuyez sur '~y~" + Settings.Interact.ToString() + "~c~' pour voir combien d'indices vous avez trouvés."
                    },
                    {
                        "mg_callmsg",
                        "[TC] Agression en Cours"
                    },
                    {
                        "mg_title",
                        "~y~Agression:"
                    },
                    {
                        "mg_spot",
                        "~c~Une agression a été signalée. Répondez ~r~CODE-3~c~ vers la ~r~-SCÈNE-"
                    },
                    {
                        "mg_scenequick",
                        "Rendez-vous sur la ~r~-scène-~w~ rapidement."
                    },
                    {
                        "mg_sub1",
                        "~r~SUSPECT: ~w~Merde, les flics sont là ! Je dois filer... Reculez, PORCS !!!"
                    },
                    {
                        "osr_callmsg",
                        "[TC] Course de Rue Illégale en Cours"
                    },
                    {
                        "osr_noti1",
                        "~b~Dispatch:~w~ Signalement d'une course de rue illégale en cours."
                    },
                    {
                        "pwg_callmsg",
                        "[TC] Personne Armée En Public"
                    },
                    {
                        "pwg_title",
                        "~y~Personne Armée:"
                    },
                    {
                        "pwg_seen",
                        "~c~Une personne armée a été aperçue en public. Répondez ~r~CODE-3~c~ sur la ~r~-SCÈNE-"
                    },
                    {
                        "pwg_sub1",
                        "~r~SUSPECT: ~w~Ohhhhh Merde, la police !!"
                    },
                    {
                        "sp_callmsg",
                        "[TC] Signalement d'une Activité Suspecte"
                    },
                    {
                        "sp_calladv",
                        "~c~Des signalements indiquent une activité suspecte. Allez enquêter sur la zone. Répondez ~y~CODE-2~c~."
                    },
                    {
                        "sp_hlp1",
                        "Enquêtez sur la zone et interrogez toute personne suspecte."
                    },
                    {
                        "sp_sub1",
                        "~o~Localisez ~w~ le suspect et parlez-lui."
                    },
                    {
                        "sp_title",
                        "~y~Personne Suspecte:"
                    },
                    {
                        "sp_noti1",
                        "~c~ Le suspect est en mouvement, suivez la nouvelle zone marquée."
                    },
                    {
                        "sp_sub2",
                        "Attrapez le ~r~suspect recherché."
                    },
                    {
                        "pd_callmsg",
                        "[TC] Trouble à l'Ordre Public"
                    },
                    {
                        "pd_calladv",
                        "~c~Un témoin a signalé une altercation entre un agent de sécurité et un civil. Répondez en CODE-2 et gérez la situation."
                    },
                    {
                        "pd_sir",
                        "Monsieur"
                    },
                    {
                        "pd_maam",
                        "Madame"
                    },
                    {
                        "pd_sub1",
                        "~b~" + Settings.OfficerPlayerName + "~w~: Bonjour, quel est le problème ici ? (1/11)"
                    },
                    {
                        "pd_sub2",
                        "~g~AGENT DE SÉCURITÉ~w~: Bonjour officier, cet imbécile causait des problèmes avec quelques personnes. Je suis intervenu et j'ai essayé de le calmer. (2/11)"
                    },
                    {
                        "pd_sub3",
                        "~r~SUSPECT~w~: Nahhh mec... Il raconte des conneries... J'ai rien fait ! (3/11)"
                    },
                    {
                        "pd_sub4",
                        "~g~AGENT DE SÉCURITÉ~w~: Qu'est-ce que tu racontes ? Tu étais en train de te disputer avec un couple juste là-bas... Juste parce qu'ils t'ont regardé ? (4/11)"
                    },
                    {
                        "pd_sub5",
                        "~r~SUSPECT~w~: Ayyeee... C'est quoi ce délire. Non mec, j'ai rien fait... Tu mens ! (5/11)"
                    },
                    {
                        "pd_sub6",
                        "~b~" + Settings.OfficerPlayerName + "~w~: D'accord, tout le monde se calme. (6/11)"
                    },
                    {
                        "pd_sub7",
                        "~b~" + Settings.OfficerPlayerName + "~w~: Agent, avez-vous des images de surveillance de l'incident ? (7/11)"
                    },
                    {
                        "pd_sub8",
                        "~g~AGENT DE SÉCURITÉ~w~: Oui, j'en ai... Attendez... Voilà, elles sont sur mon téléphone. (8/11)"
                    },
                    {
                        "pd_sub9",
                        "~g~AGENT DE SÉCURITÉ~w~: ~o~ *MONTRE UNE VIDÉO DE SURVEILLANCE OÙ LE SUSPECT HARCÈLE UN COUPLE. HORODATÉ À ~w~'IL Y A 10 MINUTES'* (9/11)"
                    },
                    {
                        "pd_sub10",
                        "~b~" + Settings.OfficerPlayerName + "~w~: D'accord, ça montre tout."
                    },
                    {
                        "pd_sub10_2",
                        ", D'après les images de surveillance, vous êtes coupable. (10/11)"
                    },
                    {
                        "pd_sub11",
                        "~r~SUSPECT~w~: Ahhh merde... Non, ça doit être FAUX !!! (11/11)"
                    },
                    {
                        "pd_hlp1",
                        "~g~JEU~w~: Dialogue terminé"
                    },
                    {
                        "pi_callmsg",
                        "[TC] Personne en état d'ivresse en public"
                    },
                    {
                        "pi_calladv",
                        "~c~Un individu en état d'ivresse a été repéré. Enquêtez sur la scène."
                    },
                    {
                        "pi_male",
                        "Homme"
                    },
                    {
                        "pi_female",
                        "Femme"
                    },
                    {
                        "pi_sir",
                        "Monsieur"
                    },
                    {
                        "pi_maam",
                        "Madame"
                    },
                    {
                        "pi_title",
                        "~y~Ivresse publique:"
                    },
                    {
                        "pi_noti1_1",
                        "~c~ Il y a une "
                    },
                    {
                        "pi_noti1_2",
                        " personne en état d'ivresse en public. Gérez la situation."
                    },
                    {
                        "pi_sub1",
                        "~b~Joueur: ~s~Excusez-moi "
                    },
                    {
                        "pi_sub1_2",
                        ", avez-vous besoin d'aide ? (1/4)"
                    },
                    {
                        "pi_sub2",
                        "~y~Suspect: ~s~Nahhh *hic* tout va *hic* biennn. (2/4)"
                    },
                    {
                        "pi_sub3",
                        "~b~Joueur: ~s~Être en état d'ivresse en public est une infraction. Je vais devoir vous donner une contravention. (3/4)"
                    },
                    {
                        "pi_sub4",
                        "~y~Suspect: ~s~Une quoi ? Dégage de mon visage ! (4/4)"
                    },
                    {
                        "pi_sub5",
                        "~h~Pas de dialogue supplémentaire."
                    },
                    {
                        "pi_sub6",
                        "~h~Interpellez ou arrêtez le suspect selon votre jugement."
                    }
                }
            }
        };
    }
}