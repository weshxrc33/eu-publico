// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
internal class UIHudSafeZoneInfoController : UIBaseController // TypeDefIndex: 32225
{

	// Fields
	public const uint VISIBILITY_STATE_EighthLand = 268435456;
	public const uint VISIBILITY_STATE_SeafoodLittleGirlGame = 268435456;
	public const uint VISIBILITY_STATE_GB_GPGulag = 268435456;
	public const uint VISIBILITY_STATE_HEXBRDeathOrReviveCountdown = 67108864;
	private const uint VISIBILITY_STATE_LEGACY_SAFEZONE = 16777216;
	private UIHudSafeZoneInfoView m_View; // 0xB0
	private bool m_UseSafeZoneInfoV2; // 0xB8
	private SafeZone m_SafeZone; // 0xC0
	private bool m_UseStringBuilder; // 0xC8
	private StringBuilder m_Timer; // 0xD0
	private MutableString m_Timer1; // 0xD8
	private MutableString m_Timer2; // 0xE0
	private string Lable_Stable; // 0xE8
	private string Lable_PreShrink; // 0xF0
	private string Lable_Shrink; // 0xF8
	private string Lable_Warning; // 0x100
	private string Sprite_Stable; // 0x108
	private string Sprite_PreShrink; // 0x110
	private string Sprite_Shrink; // 0x118
	private uint m_TimeLength; // 0x120
	private uint mSeconds; // 0x124
	private uint min; // 0x128
	private uint sec; // 0x12C
	private bool m_IsInSafeZone; // 0x130
	private bool m_IsPrevOneMinuteCount; // 0x131
	private bool m_IsOneMinuteCount; // 0x132
	private bool m_IsPrevInSafeZoneDuringShrink; // 0x133
	private bool m_IsInSafeZoneDuringShrink; // 0x134
	private bool m_UpdateWarningTipsForMode; // 0x135
	private static readonly Color YELLOW; // 0x0
	private static readonly Color RED; // 0x10
	private static readonly Color WarnColor; // 0x20
	private ESafeZoneModeSetting m_ZoneMode; // 0x138
	protected uint STACKICON_VISIBLE; // 0x13C
	protected uint AFFIX_POPUP_VISIBLE; // 0x140
	protected BitArrayBoolean m_SafeZoneVisibility; // 0x148
	private JNEBMDEDJMP m_LastSpanType; // 0x150
	private string Metropolis_Area_Open; // 0x158
	private uint m_MetropolisAreaID; // 0x160
	private uint m_MetropolisAreaState; // 0x164

	// Methods

	// RVA: 0x559A2F8 Offset: 0x559A2F8 VA: 0x559A2F8
	public static ResourceID GetResourceID() { }

	// RVA: 0x559A3A4 Offset: 0x559A3A4 VA: 0x559A3A4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x559B190 Offset: 0x559B190 VA: 0x559B190 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x559B384 Offset: 0x559B384 VA: 0x559B384
	private void RefreshTeammateEighthIcon(uint PlayerID, uint iconType) { }

	// RVA: 0x559B034 Offset: 0x559B034 VA: 0x559B034
	private void RefreshEightInLandState() { }

	// RVA: 0x559B400 Offset: 0x559B400 VA: 0x559B400
	private void Update() { }

	// RVA: 0x559AE94 Offset: 0x559AE94 VA: 0x559AE94
	private void SetUIData() { }

	// RVA: 0x559C1BC Offset: 0x559C1BC VA: 0x559C1BC
	private bool CheckNeedHideSelf(SafeZone.ZoneDefinition zoneStatus) { }

	// RVA: 0x559C328 Offset: 0x559C328 VA: 0x559C328
	private static void AppendMinOrSec(StringBuilder sb, uint min) { }

	// RVA: 0x559B544 Offset: 0x559B544 VA: 0x559B544
	private void UpdateSafeZone() { }

	// RVA: 0x559C688 Offset: 0x559C688 VA: 0x559C688
	private string GetShrinkLabel() { }

	// RVA: 0x559C7E4 Offset: 0x559C7E4 VA: 0x559C7E4
	private void OnMetropolisAreaLocalPlayerEnter(UiMetropolisAreaLocalplayerEnterContext ctx) { }

	// RVA: 0x559CA34 Offset: 0x559CA34 VA: 0x559CA34
	private void OnMetropolisAreaStateChange(uint areaid, uint state) { }

	// RVA: 0x559C88C Offset: 0x559C88C VA: 0x559C88C
	private void UpdateMetropolisAreaInfo() { }

	// RVA: 0x559C3CC Offset: 0x559C3CC VA: 0x559C3CC
	private void UpdateWarningTips() { }

	// RVA: 0x559CAD0 Offset: 0x559CAD0 VA: 0x559CAD0
	private void OnSettingChange() { }

	// RVA: 0x559CB30 Offset: 0x559CB30 VA: 0x559CB30
	private void OnStartMatchEndShow() { }

	// RVA: 0x559CB94 Offset: 0x559CB94 VA: 0x559CB94
	private void UpdateRootActive() { }

	// RVA: 0x559CC58 Offset: 0x559CC58 VA: 0x559CC58
	private void OnAffixPopupShow(bool value) { }

	// RVA: 0x559CCD8 Offset: 0x559CCD8 VA: 0x559CCD8
	private void ShowHideZoneInfo(bool value) { }

	// RVA: 0x559CD58 Offset: 0x559CD58 VA: 0x559CD58
	private void OnSeaFoodLittleGirlHudVisibleChange(bool value) { }

	// RVA: 0x559C5E8 Offset: 0x559C5E8 VA: 0x559C5E8
	private void UpdateLabelInfo() { }

	// RVA: 0x559CDCC Offset: 0x559CDCC VA: 0x559CDCC
	private void ShowTutorialCountDown() { }

	// RVA: 0x559CEC0 Offset: 0x559CEC0 VA: 0x559CEC0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x559CFA4 Offset: 0x559CFA4 VA: 0x559CFA4
	public void .ctor() { }

	// RVA: 0x559D08C Offset: 0x559D08C VA: 0x559D08C
	private static void .cctor() { }

	// RVA: 0x559D0F4 Offset: 0x559D0F4 VA: 0x559D0F4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x559D0FC Offset: 0x559D0FC VA: 0x559D0FC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x559D104 Offset: 0x559D104 VA: 0x559D104
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
