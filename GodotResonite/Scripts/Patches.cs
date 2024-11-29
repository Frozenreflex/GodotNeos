/*
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Reflection.Emit;
using FrooxEngine;
using Godot;
using HarmonyLib;
using Mono.Cecil;
using NYoutubeDL;
using Environment = System.Environment;
using File = System.IO.File;

namespace GodotNeos;

public static class Patches
{
    public static string YoutubeDLPath = "";
    public static void Patch()
    {
        GD.Print("Starting patch...");
        var harmony = new Harmony("Godot");
        //Youtube(harmony);
        ServicePointManagerFix(harmony);
        //ForceSkipTutorial(harmony, types[0]);
        GD.Print("Finished Patching");
    }

    public static void ForceSkipTutorial(Harmony harmony, Type type)
    {
        harmony.Patch(type.GetMethod("Bootstrap", AccessTools.all),
            transpiler: new HarmonyMethod(typeof(Patches).GetMethod(nameof(UserspaceBootstrapTranspiler))));
    }
    public static void Youtube(Harmony harmony)
    {
        //reimplementation of the youtubedl fix from Frozenreflex/NeosVideoPlayerFix
        //this should only apply on linux platforms
        if (Environment.OSVersion.Platform != PlatformID.Unix) return;

        var a = typeof(YoutubeDL);
        
        var ydlClass = AccessTools.AllTypes().First(i => i.ToString().EndsWith("Services.PreparationService"));
        var ydlMethod = ydlClass.GetMethod("SetupPrepare", BindingFlags.NonPublic | BindingFlags.Static);
        harmony.Patch(ydlMethod, new HarmonyMethod(typeof(Patches).GetMethod(nameof(SetupPreparePatch))));
        
        //find valid YTDL locations
        var path = Environment.GetEnvironmentVariable("PATH") ?? "";
        //var paths = new List<string>{ Engine.Current.AppPath };
        var paths = new List<string>{ Environment.CurrentDirectory };
        paths.AddRange(path.Split(Path.PathSeparator));
        var programs = new [] {"yt-dlp", "youtube-dl"};
        foreach (var p in programs)
        {
            var test = paths.Select(i => Path.Combine(i, p)).FirstOrDefault(File.Exists);
            if (string.IsNullOrWhiteSpace(test)) continue;
            YoutubeDLPath = test;
            GD.Print($"Patched NYoutubeDL with {p}: {test}");
            return;
        }
        GD.Print("Could not find a valid program to patch NYoutubeDL with");
    }
    private static void ServicePointManagerFix(Harmony harmony)
    {
        //in .NET Framework 4.6, ServicePointManager.SecurityProtocol does not have a default and needs to be set
        //manually. However, in .NET 6, it does have a default, and the values it is being set to here, while valid
        //in Framework 4.6, throws an error in 6
        var method = typeof(LibraryInitializer).GetMethod(nameof(LibraryInitializer.Initialize));
        var a = harmony.Patch(method,
            transpiler: new HarmonyMethod(typeof(Patches).GetMethod(nameof(LibraryInitializerTranspiler))));
        GD.Print(a);
    }
    //Prefixes
    public static void SetupPreparePatch(YoutubeDL ydl)
    {
        ydl.YoutubeDlPath = YoutubeDLPath;
    }
    //Transpilers
    public static IEnumerable<CodeInstruction> LibraryInitializerTranspiler(IEnumerable<CodeInstruction> instructions)
    {
        var codes = new List<CodeInstruction>(instructions);
        for (var i = 0; i < codes.Count; i++)
        {
            //    IL_0037: ldc.i4       4080 // 0x00000ff0
            //    IL_003c: call         void [System]System.Net.ServicePointManager::set_SecurityProtocol(valuetype [System]System.Net.SecurityProtocolType)
            if (!codes[i].LoadsConstant(0x00000ff0)) continue;
            GD.Print("Found protocol constant");
            //codes.RemoveRange(i, 2);
            codes[i].operand = (int)(SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12);
            break;
        }
        return codes;
    }
    //Transpilers
    public static IEnumerable<CodeInstruction> UserspaceBootstrapTranspiler(IEnumerable<CodeInstruction> instructions)
    {
        var codes = new List<CodeInstruction>(instructions)
        {
            [15] = new(OpCodes.Ldc_I4_1)
        };
        /*
        for (var i = 0; i < codes.Count; i++)
        {
            
            //force the "skip tutorial" flag to true
            if (codes[i].operand == null || !codes[i].operand.ToString().Contains("6") || codes[i].opcode != OpCodes.Stloc_S) continue;
            codes[i - 1].opcode = OpCodes.Ldc_I4_1;
            break;
        }
        */
/*
        return codes;
    }
}
*/