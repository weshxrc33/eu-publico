// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
public class LevelFloatingLand : BaseLevelObject // TypeDefIndex: 35520
{

	// Fields
	public static readonly int ReviveByOtherMode; // 0x0
	public static readonly Color Color_1; // 0x4
	public static readonly Color Color_2; // 0x14
	public static readonly Color Color_3; // 0x24
	public static readonly Color Color_4; // 0x34
	public static readonly Color Color_5; // 0x44
	public static readonly Color UIColor_1; // 0x54
	public static readonly Color UIColor_2; // 0x64
	public static readonly Color UIColor_3; // 0x74
	public static readonly Color UIColor_4; // 0x84
	public static readonly Color UIColor_5; // 0x94
	public static readonly ResourceID Color_Broken_Effect_1; // 0xA4
	public static readonly ResourceID Color_Broken_Effect_2; // 0xA8
	public static readonly ResourceID Color_Broken_Effect_3; // 0xAC
	public static readonly ResourceID Color_Broken_Effect_4; // 0xB0
	public static readonly ResourceID Color_Broken_Effect_5; // 0xB4
	public static readonly int CloseTipTime; // 0xB8
	public static readonly int EndCountdownTime; // 0xBC
	public static readonly int SuccessLeaveWaitTime; // 0xC0
	public static readonly int ReviveTime; // 0xC4
	public static readonly int DrumRebornDuration; // 0xC8
	private ResourceID[] CDLMJIPALLP; // 0x138
	private ColorLandDrawHelper IAAPLPECHGB; // 0x140
	private Dictionary<uint, LevelFloatingLand.FJHCNJDCAFI> KOLGOJOAFAB; // 0x148
	public Camera MiniMapCamera; // 0x150
	private float OJKINDDBLFE; // 0x158
	private bool BLPLAOKACCD; // 0x15C
	public uint CurrTeamProgressValue; // 0x160
	public int CurrTeamTimeDuration; // 0x164
	public int CurrTeamEndTime; // 0x168
	public int ActiveTime; // 0x16C
	private bool JAMIKAEONIK; // 0x170

	// Methods

	// RVA: 0x63B7904 Offset: 0x63B7904 VA: 0x63B7904
	public static bool CanReviveByOther() { }

	// RVA: 0x63B799C Offset: 0x63B799C VA: 0x63B799C
	public static ResourceID GetEffectByColorIndex(int FAKOAIIIDMI) { }

	// RVA: 0x63B7BC4 Offset: 0x63B7BC4 VA: 0x63B7BC4
	public static Color GetColorByIndex(int FAKOAIIIDMI) { }

	// RVA: 0x63B7DB0 Offset: 0x63B7DB0 VA: 0x63B7DB0
	public static Color GetUIColorByIndex(int FAKOAIIIDMI) { }

	// RVA: 0x63B7F98 Offset: 0x63B7F98 VA: 0x63B7F98 Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x63B8020 Offset: 0x63B8020 VA: 0x63B8020 Slot: 20
	protected override void OnStart() { }

	// RVA: 0x63B8084 Offset: 0x63B8084 VA: 0x63B8084 Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x63B80E8 Offset: 0x63B80E8 VA: 0x63B80E8 Slot: 25
	public override void OnFixedUpdate(float JGPEBEGNBGC, float JFNNEFJACOK) { }

	// RVA: 0x63B8380 Offset: 0x63B8380 VA: 0x63B8380
	private void CPNADKGFKCD() { }

	// RVA: 0x63B84EC Offset: 0x63B84EC VA: 0x63B84EC
	private void FBAGIHJJPJN() { }

	// RVA: 0x63B89C0 Offset: 0x63B89C0 VA: 0x63B89C0
	public void Init() { }

	// RVA: 0x63B8E54 Offset: 0x63B8E54 VA: 0x63B8E54 Slot: 24
	protected override void OnOnDestroy() { }

	// RVA: 0x63B8F84 Offset: 0x63B8F84 VA: 0x63B8F84
	public void OnJoinFloatingLand(uint MLEMDLEGAFG, byte FAKOAIIIDMI) { }

	// RVA: 0x63B9350 Offset: 0x63B9350 VA: 0x63B9350
	public void OnLeaveFloatingLand(uint MLEMDLEGAFG) { }

	// RVA: 0x63B95DC Offset: 0x63B95DC VA: 0x63B95DC
	public void ColorDraw(int ELODGGGIDLK, int DBDDKHDHPBO, int CNFHHCLDPJA, int JDPIDLHGDGB, byte BJJKDEBJACN) { }

	// RVA: 0x63B97B8 Offset: 0x63B97B8 VA: 0x63B97B8
	public void ColorDrawByIndex(int KPOPBJOJPNH, int JDPIDLHGDGB) { }

	// RVA: 0x63B986C Offset: 0x63B986C VA: 0x63B986C
	public void .ctor() { }

	// RVA: 0x63B9874 Offset: 0x63B9874 VA: 0x63B9874
	private static void .cctor() { }

	// RVA: 0x63B98D4 Offset: 0x63B98D4 VA: 0x63B98D4
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x63B98DC Offset: 0x63B98DC VA: 0x63B98DC
	public void <>iFixBaseProxy_OnAwake() { }

	// RVA: 0x63B98E4 Offset: 0x63B98E4 VA: 0x63B98E4
	public void <>iFixBaseProxy_OnFixedUpdate(float P0, float P1) { }

	// RVA: 0x63B98EC Offset: 0x63B98EC VA: 0x63B98EC
	public void <>iFixBaseProxy_OnOnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class FJHCNJDCAFI // TypeDefIndex: 35519
{

	// Fields
	public Player EBJFCDMDKEM; // 0x10
	public Vector3Int CIMMAKMBOBF; // 0x18

	// Methods

	// RVA: 0x63B9348 Offset: 0x63B9348 VA: 0x63B9348
	public void .ctor() { }
}
