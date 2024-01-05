using System.Collections.Concurrent;
using HarmonyLib;
using BepInEx;
using BepInEx.Configuration;
using KBEngine;
using BepInEx.Logging;

namespace zrgMod;

[BepInPlugin("zrgMod", "zrgMod", "1.0.0")]
public class Plugin : BaseUnityPlugin
{
    private void Awake()
    {
        Harmony.CreateAndPatchAll(typeof(Plugin), "zrgMod");
    }

    [HarmonyPostfix, HarmonyPatch(typeof(MainUICreateAvatar), "CreateFinsh")]
    public static void MainUICreateAvatar_CreateFinsh_Postfix()
    {
        // 玩家拥有殇道初明天赋：悟道点+20
        if (PlayerEx.HasTianFu(690001))
        {
            PlayerEx.Player.WuDaoDian += 20;
        }

        // 玩家拥有固灵根天赋：五系权重+50
        if (PlayerEx.HasTianFu(690011))
        {
            for (int i = 0; i <= 4; i++)
            {
                PlayerEx.Player.SetLingGen(i, PlayerEx.Player.LingGeng[i] + 50);
            }
        }

        // 玩家拥有天赋【炼丹狂魔】：
        // 初始丹道感悟境界达到融会贯通(+100000)
        // 初始解锁1~4级的所有丹道技能
        if (PlayerEx.HasTianFu(690021))
        {
            PlayerEx.Player.wuDaoMag.addWuDaoEx(21, 100000);
            foreach (var id in new int[] { 2101, 2111, 2112, 2121, 2122, 2123, 2131 })
            {
                PlayerEx.Player.wuDaoMag.addWuDaoSkill(21, id);
                PlayerEx.Player.WuDaoDian += jsonData.instance.WuDaoJson[id.ToString()]["Cast"].I;
            }
        }

        // 玩家拥有天赋【炼器狂魔】：
        // 初始器道感悟境界达到融会贯通(+100000)
        // 初始解锁1~4级的所有器道技能
        if (PlayerEx.HasTianFu(690031))
        {
            PlayerEx.Player.wuDaoMag.addWuDaoEx(22, 100000);
            foreach (var id in new int[] { 2201, 2202, 2211, 2212, 2213, 2221, 2231 })
            {
                PlayerEx.Player.wuDaoMag.addWuDaoSkill(22, id);
                PlayerEx.Player.WuDaoDian += jsonData.instance.WuDaoJson[id.ToString()]["Cast"].I;
            }
        }

        // 玩家拥有天赋【布阵狂魔】：
        // 初始阵道感悟境界达到融会贯通(+100000)
        // 初始解锁1~4级的所有阵道技能
        if (PlayerEx.HasTianFu(690041))
        {
            PlayerEx.Player.wuDaoMag.addWuDaoEx(10, 100000);
            foreach (var id in new int[] { 1001, 1011, 1021, 1022, 1031, 1032 })
            {
                PlayerEx.Player.wuDaoMag.addWuDaoSkill(10, id);
                PlayerEx.Player.WuDaoDian += jsonData.instance.WuDaoJson[id.ToString()]["Cast"].I;
            }
        }
    }

    [HarmonyPostfix, HarmonyPatch(typeof(LunDaoHuiHe), "Init")]
    public static void LunDaoHuiHe_Init_Postfix(LunDaoHuiHe __instance)
    {
        // 玩家拥有殇道初明天赋：论道回合+1
        if (PlayerEx.HasTianFu(690001))
        {
            __instance.totalHui++;
            __instance.shengYuHuiHe = __instance.totalHui - __instance.curHui;
            Traverse.Create(__instance).Method("upDateHuiHeText").GetValue();
        }
    }
}
