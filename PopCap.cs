using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using BulwarkStudios.Stanford.Citizens;
using BulwarkStudios.Stanford.Common.UI;
using TMPro;
using UnityEngine;

namespace UncappedPopulation;

public static class PopCap
{
    [DllImport("kernel32.dll")]
    static extern bool VirtualProtect(IntPtr address, UIntPtr size, uint newProtect, out uint oldProtect);
    
    internal static void setCap(int newCap)
    {
        var gameAssembly = Process.GetCurrentProcess().Modules.Cast<ProcessModule>()
            .First(m => m.ModuleName == "GameAssembly.dll");
        var instruction = gameAssembly.BaseAddress + 0xB02400;
        VirtualProtect(instruction + 1, (UIntPtr)4, 0x40, out var oldProtect);
        Marshal.WriteInt32(instruction + 1, newCap);
        VirtualProtect(instruction + 1, (UIntPtr)4, oldProtect, out _);
        ECSRenderingInfo.MAX_CITIZEN_COUNT = newCap;
        Plugin.Log.LogInfo("Changed population cap to " + newCap);
    }

    internal static void onChangedToInGame()
    {
        if (!Plugin.enabled) return;
        var crew = GameObject.Find("Canvas/1920x1080/Top/Top Bar/Dynamic/CrewMembers");
        List<GameObject> topBarResources = [crew.transform.GetChild(0).gameObject, crew.transform.GetChild(1).gameObject];
        var val = Plugin.setting.getValue();
        var digits = val.ToString().Length;
        foreach (var go in topBarResources)
        {
            var topBarResource = go.GetComponent<UITopBarResource>();
            topBarResource.maxResourceDisplay = val;
            topBarResource.valueText.m_MaxCapacity = digits;
        }

        List<Transform> sectorWarnings = [];
        var warnings = GameObject.Find("Canvas/1920x1080/Bottom/UI Bottom Bar/Warnings");
        for (var i = 1; i < 7; i++)
            sectorWarnings.Add(warnings.transform.FindChild("Sector" + i + "Warnings"));
        foreach (var go in sectorWarnings)
        {
            var horizontal = go.FindChild("Horizontal");
            for (var i = 0; i < horizontal.childCount; i++)
            {
                var child = horizontal.GetChild(i);
                child.FindChild("Text (TMP)").GetComponent<TextMeshProUGUI>().enableWordWrapping = false;
            }
        }
    }
}