using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text.Json;

namespace FreedomManager.Mod
{
    public class LoaderHandler
    {
        //These updates can cause breaking changes, so they are verified by hand.
        //TODO: Figure out some nicer way to push this without updating whole mod manager
        public static readonly Uri latestStableBepInEx5 = new Uri("https://api.github.com/repos/BepInEx/BepInEx/releases/284094293");
        public static readonly Uri latestStableBepInEx5File = new Uri("https://github.com/BepInEx/BepInEx/releases/download/v5.4.23.5/BepInEx_win_x86_5.4.23.5.zip");
        public static readonly string latestStableBepInEx5Ver = "5.4.23.5";

        public bool bepinInstalled;
        public bool fp2Found;
        public FileVersionInfo fp2UnityVersion;

        public bool fp2libInstalled;
        public string fp2libVersion;
        private ModInfo fp2libInfo;

        public bool bepinUtilsInstalled;
        public string bepinVersion;
        public string doorstopVersion;

        public bool bepinDevtoolsInstalled;
        public string bepinDevtoolsVersion;

        public bool runningUnderSteam;

        private string gamePath;

        public LoaderHandler()
        {
            fp2Found = File.Exists("FP2.exe");
            bepinInstalled = File.Exists("winhttp.dll");
            bepinUtilsInstalled = (Directory.Exists("BepInEx\\plugins\\ConfigurationManager") || Directory.Exists("BepInEx\\plugins-disabled\\ConfigurationManager"));
            fp2libInstalled = File.Exists("BepInEx\\plugins\\lib\\fp2lib.json");

            gamePath = Path.GetFullPath("FP2.exe");
            runningUnderSteam = gamePath.Contains("steamapps");

            if (fp2Found)
            {
                fp2UnityVersion = FileVersionInfo.GetVersionInfo(gamePath);
            }

            if (fp2libInstalled)
            {
                fp2libInfo = JsonSerializer.Deserialize<ModInfo>(File.ReadAllText("BepInEx\\plugins\\lib\\fp2lib.json"));
                fp2libInfo.Dirname = "lib";
                fp2libInfo.Type = ModType.LIBRARY;
                fp2libVersion = fp2libInfo.Version;
            }
            else
            {
                fp2libVersion = "Not Installed";
            }

            if (bepinInstalled)
            {
                checkBepinVer();
            }

        }

        internal bool installBepinLoader()
        {
            if (!bepinInstalled)
            {
                using (WebClient client = new WebClient())
                {
                    client.DownloadFile(latestStableBepInEx5File, "BepInEx.zip");
                    FreedomManager.modHandler.InstallMod("BepInEx.zip", true);
                    bepinInstalled = true;
                    bepinVersion = latestStableBepInEx5Ver;
                }
                installBepinUtils(false);
                
            }
            else
            {
                File.Delete("winhttp.dll");
                bepinInstalled = false;
            }
            return bepinInstalled;
        }

        internal bool installBepinUtils(bool force)
        {
            if ((!bepinUtilsInstalled && bepinInstalled) || force)
            {

                using (WebClient client = new WebClient())
                {
                    //Delete the old loose version
                    if (File.Exists("BepInEx\\plugins\\ConfigurationManager.dll"))
                        File.Delete("BepInEx\\plugins\\ConfigurationManager.dll");

                    client.DownloadFile(new Uri("https://github.com/BepInEx/BepInEx.ConfigurationManager/releases/download/v18.3/BepInEx.ConfigurationManager.BepInEx5_v18.3.zip"), "BepInExSplash.zip");
                    FreedomManager.modHandler.InstallMod("BepInExSplash.zip", true);

                    ModInfo configMan = new ModInfo("Configuration Manager","ManlyMarco",ModType.BEPINMOD);
                    configMan.Version = "v18.3";
                    configMan.InternalMod = true;
                    string jsonString = JsonSerializer.Serialize(configMan);
                    File.WriteAllText("BepInEx\\plugins\\ConfigurationManager\\modinfo.json", jsonString);
                }
                bepinUtilsInstalled = true;
            }
            return bepinUtilsInstalled;
        }

        internal void checkFP2Lib()
        {
            if (File.Exists("BepInEx\\plugins\\lib\\fp2lib.json"))
            {
                fp2libInstalled = true;
                fp2libInfo = JsonSerializer.Deserialize<ModInfo>(File.ReadAllText("BepInEx\\plugins\\lib\\fp2lib.json"));
                fp2libInfo.Dirname = "lib";
                fp2libVersion = fp2libInfo.Version;
            }
            else
            {
                fp2libInstalled = false;
                fp2libVersion = "Not Installed";
            }
        }

        internal void checkBepinVer()
        {
            if (File.Exists(".doorstop_version"))
            {
                doorstopVersion = File.ReadAllText(".doorstop_version");
            }
            else
            {
                //Doorstop version file was added in 5.4.23. If not present, we are on 5.4.22 or lower.
                bepinVersion = "5.4.22.0";
                doorstopVersion = "3.4.0";
            }
        }
    }
}
