// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
internal class UIHudSafeZoneMiniInfoController : UIBaseController // TypeDefIndex: 32226
{

	// Fields
	public const uint VISIBILITY_STATE_EighthLand = 268435456;
	public const uint VISIBILITY_STATE_SeafoodLittleGirlGame = 268435456;
	private const uint VISIBILITY_STATE_ADMIN_BOTTOM_INFO = 268435456;
	private UIHudSafeZoneMiniInfoView m_View; // 0xB0
	private bool m_IsAdminAbuseLayout; // 0xB8
	private bool m_IsBottomInfoVisible; // 0xB9
	private SafeZone m_SafeZone; // 0xC0
	private bool m_UseStringBuilder; // 0xC8
	private StringBuilder m_Timer; // 0xD0
	private MutableString m_Timer1; // 0xD8
	private string Lable_Warning; // 0xE0
	private string Sprite_Stable; // 0xE8
	private string Sprite_PreShrink; // 0xF0
	private string Sprite_Shrink; // 0xF8
	private uint mSeconds; // 0x100
	private uint min; // 0x104
	private uint sec; // 0x108
	private bool m_IsInSafeZone; // 0x10C
	private bool m_IsPrevOneMinuteCount; // 0x10D
	private bool m_IsOneMinuteCount; // 0x10E
	private bool m_IsPrevInSafeZoneDuringShrink; // 0x10F
	private bool m_IsInSafeZoneDuringShrink; // 0x110
	private uint m_DelayCallID; // 0x114
	private string m_TimeText; // 0x118
	private Color m_TimeColor; // 0x120
	private static readonly Color YELLOW; // 0x0
	private static readonly Color RED; // 0x10
	private static readonly Color WarnColor; // 0x20
	private ESafeZoneModeSetting m_ZoneMode; // 0x130
	private JNEBMDEDJMP m_LastSpanType; // 0x134
	private uint m_MetropolisAreaID; // 0x138
	private uint m_MetropolisAreaState; // 0x13C

	// Methods

	// RVA: 0x559D10C Offset: 0x559D10C VA: 0x559D10C
	public static ResourceID GetResourceID() { }

	// RVA: 0x559D1C0 Offset: 0x559D1C0 VA: 0x559D1C0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x559DC1C Offset: 0x559DC1C VA: 0x559DC1C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x559DFC4 Offset: 0x559DFC4 VA: 0x559DFC4
	private void RefreshTeammateEighthIcon(uint PlayerID, uint iconType) { }

	// RVA: 0x559DAC0 Offset: 0x559DAC0 VA: 0x559DAC0
	private void RefreshEightInLandState() { }

	// RVA: 0x559E040 Offset: 0x559E040 VA: 0x559E040
	private void Update() { }

	// RVA: 0x559D97C Offset: 0x559D97C VA: 0x559D97C
	private void SetUIData() { }

	// RVA: 0x559EA4C Offset: 0x559EA4C VA: 0x559EA4C
	internal void SetAdminAbuseLayout(bool adminCreated) { }

	// RVA: 0x559EC6C Offset: 0x559EC6C VA: 0x559EC6C
	internal void SetBottomInfoVisible(bool visible) { }

	// RVA: 0x559EBD8 Offset: 0x559EBD8 VA: 0x559EBD8
	private void RefreshAdminBottomInfoVisibility() { }

	// RVA: 0x559ED40 Offset: 0x559ED40 VA: 0x559ED40
	private bool CheckNeedHideSelf(SafeZone.ZoneDefinition zoneStatus, float serverTimeMs) { }

	// RVA: 0x559EE98 Offset: 0x559EE98 VA: 0x559EE98
	private static void AppendMinOrSec(StringBuilder sb, uint min) { }

	// RVA: 0x559E170 Offset: 0x559E170 VA: 0x559E170
	private void UpdateSafeZone(HGLGCJPLLHH match) { }

	// RVA: 0x559EF3C Offset: 0x559EF3C VA: 0x559EF3C
	private void OnMetropolisAreaLocalPlayerEnter(UiMetropolisAreaLocalplayerEnterContext ctx) { }

	// RVA: 0x559F13C Offset: 0x559F13C VA: 0x559F13C
	private void OnMetropolisAreaStateChange(uint areaid, uint state) { }

	// RVA: 0x559EFE4 Offset: 0x559EFE4 VA: 0x559EFE4
	private void UpdateMetropolisAreaInfo() { }

	// RVA: 0x559F1D8 Offset: 0x559F1D8 VA: 0x559F1D8
	private void OnSettingChange() { }

	// RVA: 0x559F238 Offset: 0x559F238 VA: 0x559F238
	private void DisplayUAVMiniTips(float time) { }

	// RVA: 0x559F3A0 Offset: 0x559F3A0 VA: 0x559F3A0
	private void DisableUAVMiniTips() { }

	// RVA: 0x559F448 Offset: 0x559F448 VA: 0x559F448
	private void OnUavCreate(LevelUAV ctx) { }

	// RVA: 0x559F678 Offset: 0x559F678 VA: 0x559F678
	private void OnUavReveal(UavRevealContext ctx) { }

	// RVA: 0x559F7DC Offset: 0x559F7DC VA: 0x559F7DC
	private void OnUavDestroy(LevelUAV ctx) { }

	// RVA: 0x559F930 Offset: 0x559F930 VA: 0x559F930
	private void OnStartMatchEndShow() { }

	// RVA: 0x559F994 Offset: 0x559F994 VA: 0x559F994
	private void OnSeaFoodLittleGirlHudVisibleChange(bool value) { }

	// RVA: 0x559FA08 Offset: 0x559FA08 VA: 0x559FA08 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x559FAEC Offset: 0x559FAEC VA: 0x559FAEC
	public void .ctor() { }

	// RVA: 0x559FB9C Offset: 0x559FB9C VA: 0x559FB9C
	private static void .cctor() { }

	// RVA: 0x559FC04 Offset: 0x559FC04 VA: 0x559FC04
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x559FC0C Offset: 0x559FC0C VA: 0x559FC0C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x559FC14 Offset: 0x559FC14 VA: 0x559FC14
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
