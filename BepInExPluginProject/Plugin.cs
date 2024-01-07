using System;
using System.Collections.Generic;
using HarmonyLib;
using BepInEx;
using KBEngine;
using System.Linq;
using BepInEx.Logging;
using GUIPackage;
using JSONClass;
using System.Reflection.Emit;
using System.Diagnostics;

namespace zrgMod;

[BepInPlugin("zrgMod", "zrgMod", "1.0.0")]
public class Plugin : BaseUnityPlugin
{
    public static ManualLogSource LogSource;

    private void Start()
    {
        LogSource = base.Logger;
        Harmony.CreateAndPatchAll(typeof(Plugin), "zrgMod");
        LogSource.LogInfo("zrgMod，启动！");
    }

    [HarmonyPostfix, HarmonyPatch(typeof(MainUICreateAvatar), "CreateFinsh")]
    public static void MainUICreateAvatar_CreateFinsh_Postfix()
    {
        // 玩家拥有天赋【殇道初明】：悟道点+8
        if (PlayerEx.HasTianFu(690001))
        {
            PlayerEx.Player.WuDaoDian += 8;
        }

        // 玩家拥有天赋【固灵根】：五系权重+50
        if (PlayerEx.HasTianFu(690011))
        {
            for (int i = 0; i <= 4; i++)
            {
                PlayerEx.Player.SetLingGen(i, PlayerEx.Player.LingGeng[i] + 50);
            }
        }

        // 玩家拥有天赋【炼丹狂魔】：
        // 初始丹道感悟境界达到初窥门径(+5000)
        // 初始丹道领悟识药、剔毒、控火、抗毒
        if (PlayerEx.HasTianFu(690021))
        {
            PlayerEx.Player.wuDaoMag.addWuDaoEx(21, 5000);
            foreach (var id in new int[] { 2101, 2111, 2121, 2122 })
            {
                PlayerEx.Player.wuDaoMag.addWuDaoSkill(21, id);
                PlayerEx.Player.WuDaoDian += jsonData.instance.WuDaoJson[id.ToString()]["Cast"].I;
            }
        }

        // 玩家拥有天赋【炼器狂魔】：
        // 初始器道感悟境界达到初窥门径(+5000)
        // 初始器道领悟朱雀、白虎、青龙、增速
        if (PlayerEx.HasTianFu(690031))
        {
            PlayerEx.Player.wuDaoMag.addWuDaoEx(22, 5000);
            foreach (var id in new int[] { 2201, 2202, 2211, 2221 })
            {
                PlayerEx.Player.wuDaoMag.addWuDaoSkill(22, id);
                PlayerEx.Player.WuDaoDian += jsonData.instance.WuDaoJson[id.ToString()]["Cast"].I;
            }
        }

        // 玩家拥有天赋【布阵狂魔】：
        // 初始阵道感悟境界达到初窥门径(+5000)
        // 初始阵道领悟奇门、八卦、聚灵、两仪
        // 初始学会《聚灵阵》
        if (PlayerEx.HasTianFu(690041))
        {
            PlayerEx.Player.wuDaoMag.addWuDaoEx(10, 5000);
            foreach (var id in new int[] { 1001, 1011, 1022, 1031 })
            {
                PlayerEx.Player.wuDaoMag.addWuDaoSkill(10, id);
                PlayerEx.Player.WuDaoDian += jsonData.instance.WuDaoJson[id.ToString()]["Cast"].I;
            }
            new GUIPackage.item(3801).realizeSeid1(1);
        }

        // 玩家拥有天赋【天生敏足】：
        // 初始学会《轻身术》和《罗烟步》
        if (PlayerEx.HasTianFu(690071))
        {
            new GUIPackage.item(4601).realizeSeid2(2);
            new GUIPackage.item(3540).realizeSeid1(1);
        }

        // 玩家拥有天赋【驭X灵体】：
        // 初始X之道悟道经验+1000
        if (PlayerEx.HasTianFu(690091)) { PlayerEx.Player.wuDaoMag.addWuDaoEx(1, 1000); }
        if (PlayerEx.HasTianFu(690101)) { PlayerEx.Player.wuDaoMag.addWuDaoEx(3, 1000); }
        if (PlayerEx.HasTianFu(690111)) { PlayerEx.Player.wuDaoMag.addWuDaoEx(2, 1000); }
        if (PlayerEx.HasTianFu(690121)) { PlayerEx.Player.wuDaoMag.addWuDaoEx(4, 1000); }
        if (PlayerEx.HasTianFu(690131)) { PlayerEx.Player.wuDaoMag.addWuDaoEx(5, 1000); }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(LunDaoHuiHe), "Init")]
    public static void LunDaoHuiHe_Init_Postfix(LunDaoHuiHe __instance)
    {
        // 玩家拥有天赋【殇道初明】：论道回合+1
        if (PlayerEx.HasTianFu(690001))
        {
            __instance.totalHui++;
            __instance.shengYuHuiHe = __instance.totalHui - __instance.curHui;
            Traverse.Create(__instance).Method("upDateHuiHeText").GetValue();
        }
    }

    [HarmonyTranspiler, HarmonyPatch(typeof(GUIPackage.item), "gongneng")]
    public static IEnumerable<CodeInstruction> GUIPackage_item_gongneng_Transpiler(
        IEnumerable<CodeInstruction> instructions,
        ILGenerator ilGenerator)
    {
        var ops = instructions.ToList();

        /*
586 | 07BE | ldloc.s V_27 (27)
587 | 07C0 | ldc.i4.0
588 | 07C1 | bge.s 591
589 | 07C3 | ldc.i4.0
590 | 07C4 | stloc.s V_27 (27)
591 | 07C6 | ldloc.s	V_26 (26)
592 | 07C8 | ldloc.s	V_27 (27)
593 | 07CA | callvirt	instance void KBEngine.Avatar::AddDandu(int32)
        */

        // 593
        var idx = ops.FindIndex(0, i => i.Calls(AccessTools.Method(typeof(Avatar), nameof(Avatar.AddDandu))));
        if (idx == -1)
        {
            return ops.AsEnumerable();
        }

        // 591
        var idx2 = idx - 2;

        // 588
        var idx3 = idx - 5;

        var label2 = ilGenerator.DefineLabel();
        ops[idx2].labels.Add(label2);

        var newLabel = ilGenerator.DefineLabel();
        ops[idx3].operand = newLabel;

        // 玩家拥有天赋【净丹仙贝】：服用废丹后免疫丹毒
        ops.InsertRange(idx2, new List<CodeInstruction>(){
            new (OpCodes.Ldarg_0) { labels = new List<Label>() { newLabel } },
            new (OpCodes.Call, AccessTools.Method(typeof(Plugin), nameof(Plugin.CheckTianFu690051), new Type[] { typeof(GUIPackage.item) })),
            new (OpCodes.Brfalse_S, label2),
            new (OpCodes.Ldc_I4_0),
            new (OpCodes.Stloc_S, 27)
        });

        return ops.AsEnumerable();
    }

    public static bool CheckTianFu690051(GUIPackage.item item)
    {
        return _ItemJsonData.DataDict[item.itemID].ItemFlag.Contains(50)
            && PlayerEx.HasTianFu(501) && PlayerEx.HasTianFu(690051);
    }
}
