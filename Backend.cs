using HarmonyLib;
using Il2Cpp;
using Il2CppNewtonsoft.Json.Linq;
using MelonLoader;
using System;
using System.Collections;
using System.Globalization;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace StumbleLightAuthenticateUser
{
    public class Core : MelonMod
    {
        public Core() { }

        public static IEnumerator AuthenticateUser()
        {
            string text = $"{{\"deviceId\":\"{Core.deviceId}\",\"country\":\"{Core.country}\",\"hash\":\"{Core.hash}\"}}";
            UnityWebRequest www = new UnityWebRequest(BackendUrl + "/user/login/", "POST");
            byte[] bytes = Encoding.UTF8.GetBytes(text);

            www.uploadHandler = new UploadHandlerRaw(bytes);
            www.downloadHandler = new DownloadHandlerBuffer();
            www.SetRequestHeader("Content-Type", "application/json");

            yield return www.SendWebRequest();

            JObject jobject = JObject.Parse(www.downloadHandler.text);

            if (jobject["banned"] != null && (bool)jobject["banned"])
            {
                MonoSingleton<PopupManager>.Instance.OpenPopup("BannedPopup", 0f);
                Core.authorized = false;
                yield break;
            }

            string country = User.Me.Country;

            User.Me.Username = (string)jobject["username"];
            User.Me.Country = (string)jobject["country"] ?? country;
            User.Me.SkillRating = jobject.GetValue<int?>("trophys") ?? 0;
            User.Me.Crowns = jobject.GetValue<int?>("crowns") ?? 0;
            User.Me.Id = jobject.GetValue<int?>("id") ?? 0;
            User.Me.Experience = jobject.GetValue<int?>("experience") ?? 0;

            User.Me.Balances.Clear();
            User.Me.Balances.Add(new BackendBalance
            {
                Name = "gems",
                Amount = jobject.GetValue<int?>("gems") ?? 0
            });
            User.Me.Balances.Add(new BackendBalance
            {
                Name = "coins",
                Amount = jobject.GetValue<int?>("coins") ?? 0
            });

            PlayerPrefs.SetInt("USER_ID", User.Me.Id);
            Core.authorized = true;
            yield break;
        }

        static Core() { }

        [HarmonyPatch(typeof(Il2CppStumble.Initializer), "Awake")]
        public class Patch_Initializer_Awake
        {
            public static void Prefix(Il2CppStumble.Initializer __instance)
            {
                try
                {
                    var env = __instance._runtimeConfiguration._environmentRuntimeConfiguration;
                    env._environmentId = "StumbleCorp";
                    env._displayEnvironment = true;
                    env._backendHost = "https://stumblefrance.onrender.com";
                }
                catch (Exception) { }
            }
        }

        [HarmonyPatch(typeof(LoginViewController), "Awake")]
        public class Patch_LoginViewController_Awake
        {
            public static void Postfix(LoginViewController __instance)
            {
                if (!Core.authorized)
                {
                }
            }
        }

        public static int userId;
        public static string BackendUrl = "https://stumblefrance.onrender.com";
        public static string hash = "VinAW5ATPxIZS3fe9OEqirN35SyOil4zMTgiHFAOfKkkamiTV0EqKjXibc9ZydTHAsSVBMWww71bnGieEDfB1jBT3xf9JnWZAr9W5cvDj2IUtBk0yOUEh0nMGsLiF8G7";
        public static string deviceId = SystemInfo.deviceUniqueIdentifier;
        public static string country = new RegionInfo(CultureInfo.CurrentCulture.Name).TwoLetterISORegionName;
        public static int TourX;
        public static bool authorized = false;
        public static float lastAuthTime = 0f;
        public static string CurrentMap = "";
    }

}
