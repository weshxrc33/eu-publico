// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudGrenadeHintController : UIBaseController // TypeDefIndex: 21445
{

	// Fields
	private UIHudGrenadeHintView m_View; // 0xB0
	private List<UIHudGrenadeHintController.GrenadeLocationData> m_GrenadeLocationData; // 0xB8
	private List<Vector3> m_GrenadeLocation; // 0xC0
	private static readonly float WARNING_RATIO; // 0x0
	private List<UIHudGrenadeSubHintController> m_hintlist; // 0xC8
	private Dictionary<uint, UIHud3DHint> m_HintGrenadeDict; // 0xD0
	private Dictionary<HMGPJFPFGNN, UIHud3DHint> m_HintPlayerDict; // 0xD8
	private static readonly int POOLCOUNT; // 0x4
	private List<HMGPJFPFGNN> m_TriggerGrenadedPlayers; // 0xE0
	protected BitArray m_NeedFilter; // 0xE8

	// Methods

	// RVA: 0x359D46C Offset: 0x359D46C VA: 0x359D46C
	public static ResourceID GetResourceID() { }

	// RVA: 0x359D518 Offset: 0x359D518 VA: 0x359D518 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x359D934 Offset: 0x359D934 VA: 0x359D934 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x359DA54 Offset: 0x359DA54 VA: 0x359DA54
	private void OnOtherTrigger(bool trigger, uint triggerPlayerId) { }

	// RVA: 0x359DD1C Offset: 0x359DD1C VA: 0x359DD1C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x359DD88 Offset: 0x359DD88 VA: 0x359DD88
	private void ClearAllHints() { }

	// RVA: 0x359E3CC Offset: 0x359E3CC VA: 0x359E3CC
	private void RefreshGrenadeLocations() { }

	// RVA: 0x35A1204 Offset: 0x35A1204 VA: 0x35A1204
	private bool ShouldShowCombineHint(OKBBJAHKLLA combine, Player localPlayer) { }

	// RVA: 0x35A0264 Offset: 0x35A0264 VA: 0x35A0264
	private UIHudGrenadeHintController.HintType GetHintType(LLKBKJNHFAO.HFHDDCCPILO grenadeType) { }

	// RVA: 0x35A066C Offset: 0x35A066C VA: 0x35A066C
	private bool IsInLandmineRange(LevelLandmine landmine) { }

	[IDTag(1)]
	// RVA: 0x35A02EC Offset: 0x35A02EC VA: 0x35A02EC
	private bool ShouldShowHint(Player val) { }

	[IDTag(0)]
	// RVA: 0x359FDFC Offset: 0x359FDFC VA: 0x359FDFC
	private bool ShouldShowHint(BaseLevelObject val) { }

	// RVA: 0x35A0898 Offset: 0x35A0898 VA: 0x35A0898
	private bool ShouldShowKunaiHint(LevelKunai kunai) { }

	// RVA: 0x35A0B3C Offset: 0x35A0B3C VA: 0x35A0B3C
	private void RefreshHintInterfaceObj() { }

	// RVA: 0x35A1390 Offset: 0x35A1390 VA: 0x35A1390
	private void LateUpdate() { }

	// RVA: 0x35A2650 Offset: 0x35A2650 VA: 0x35A2650
	public void .ctor() { }

	// RVA: 0x35A28CC Offset: 0x35A28CC VA: 0x35A28CC
	private static void .cctor() { }

	// RVA: 0x35A2920 Offset: 0x35A2920 VA: 0x35A2920
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x35A2928 Offset: 0x35A2928 VA: 0x35A2928
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x35A2930 Offset: 0x35A2930 VA: 0x35A2930
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum HintType // TypeDefIndex: 21443
{

	// Fields
	public int value__; // 0x0
	public const UIHudGrenadeHintController.HintType GrenaeHint = 0;
	public const UIHudGrenadeHintController.HintType LandmineHint = 1;
	public const UIHudGrenadeHintController.HintType FlashHint = 2;
	public const UIHudGrenadeHintController.HintType FireKunai = 3;
	public const UIHudGrenadeHintController.HintType ThunderKunai = 4;
	public const UIHudGrenadeHintController.HintType WindKunai = 5;
	public const UIHudGrenadeHintController.HintType NanBombPaper = 6;
	public const UIHudGrenadeHintController.HintType HiraishenKunai = 7;
	public const UIHudGrenadeHintController.HintType Dart = 8;
	public const UIHudGrenadeHintController.HintType IIVPurpleBall = 9;
	public const UIHudGrenadeHintController.HintType IIVFiles = 10;
	public const UIHudGrenadeHintController.HintType FlameGrenadeHint = 11;
	public const UIHudGrenadeHintController.HintType ScanGrenadeHint = 12;
	public const UIHudGrenadeHintController.HintType RiftPassageHint = 13;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class GrenadeLocationData // TypeDefIndex: 21444
{

	// Fields
	public Vector3 location; // 0x10
	public UIHudGrenadeHintController.HintType hint; // 0x1C

	// Methods

	// RVA: 0x35A025C Offset: 0x35A025C VA: 0x35A025C
	public void .ctor() { }
}
