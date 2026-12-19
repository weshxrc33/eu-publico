// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbuseGamePlayKillEventBottomtipsController : UIBaseController // TypeDefIndex: 21093
{

	// Fields
	private const string LOC_OPENING_TARGET = "T_55_L_ADMINABUSE_BANNER_BOUNTY4";
	private const string LOC_OPENING_TEAMMATE = "T_55_L_ADMINABUSE_BANNER_BOUNTY5";
	private const string LOC_OPENING_OTHERS = "T_55_L_ADMINABUSE_BANNER_BOUNTY3";
	private const string LOC_KILL_END_TARGET_KILLED = "T_55_L_ADMINABUSE_BANNER_BOUNTY9";
	private const string LOC_KILL_END_OTHERS_KILLED = "T_55_L_ADMINABUSE_BANNER_BOUNTY11";
	private const string LOC_KILL_END_KILLER_TEAM = "T_55_L_ADMINABUSE_BANNER_BOUNTY15";
	private const string LOC_KILL_END_TIMEOUT_TARGET = "T_55_L_ADMINABUSE_BANNER_BOUNTY8";
	private const string LOC_KILL_END_TIMEOUT_OTHERS = "T_55_L_ADMINABUSE_BANNER_BOUNTY12";
	private const string LOC_KILL_END_TIMEOUT_TEAMMATE = "T_55_L_ADMINABUSE_BANNER_BOUNTY10";
	private const string LOC_KILL_END_OTHER_TEAM = "T_56_D_ADMINABUSE_BANNER_BOUNTY1";
	private const string LOC_COMMON_END_ADMIN_SURVIVE = "T_55_D_ADMINABUSE_PROGRESS4";
	private const string LOC_OPENING_TARGET_SOLO = "T_56_D_ADMINABUSE_TIP35";
	private const string LOC_KILL_END_TIMEOUT_TARGET_SOLO = "T_56_D_ADMINABUSE_TIP36";
	private const string LOC_KILL_END_KILLER_SOLO = "T_56_D_ADMINABUSE_TIP37";
	private const string LOC_KILL_END_SELF_KILL = "T_56_D_ADMINABUSE_TIP38";
	private const string LOC_KILL_END_SELF_KILL_TEAMMATE = "T_56_D_ADMINABUSE_TIP39";
	private const string LOC_KILL_END_SELF_KILL_OTHERS = "T_56_D_ADMINABUSE_TIP41";
	private const float BOTTOM_TIPS_DURATION = 3;
	private const string ANIMATION_JQ = "UIFX_UIHudAdminAbuseGamePlayKillEventBottomtips_JQ";
	private const string ANIMATION_CG = "UIFX_UIHudAdminAbuseGamePlayKillEventBottomtips_CG";
	private const string ANIMATION_SB = "UIFX_UIHudAdminAbuseGamePlayKillEventBottomtips_SB";
	public const string KILL_ICON_COMMON_EVENT_OPENING_TARGET = "FF_UI_AdminAbuse_Icon_b4";
	public const string KILL_ICON_KILL_EVENT_OPENING_TARGET = "FF_UI_AdminAbuse_Icon_b3";
	public const string KILL_ICON_KILL_EVENT_OPENING_OTHERS = "FF_UI_AdminAbuse_Icon_b5";
	public const string KILL_ICON_KILL_EVENT_END_SUCCESS = "FF_UI_AdminAbuse_Icon_b1";
	public const string KILL_ICON_KILL_EVENT_END_FAIL = "FF_UI_AdminAbuse_Icon_b2";
	public const string KILL_ICON_COMMON_ENEMY = "UI_Icon_Hunt";
	private UIHudAdminAbuseGamePlayKillEventBottomtipsView m_View; // 0xB0
	private Animation m_Animation; // 0xB8
	private uint m_HideDelayCallID; // 0xC0
	private COGOBFBPKKN m_EventData; // 0xC8

	// Properties
	public bool CanReuse { get; }

	// Methods

	// RVA: 0x33DF874 Offset: 0x33DF874 VA: 0x33DF874
	public bool get_CanReuse() { }

	// RVA: 0x33DF910 Offset: 0x33DF910 VA: 0x33DF910
	public static ResourceID GetResourceID() { }

	// RVA: 0x33DF9C4 Offset: 0x33DF9C4 VA: 0x33DF9C4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33DFC78 Offset: 0x33DFC78 VA: 0x33DFC78 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x33DFDB0 Offset: 0x33DFDB0 VA: 0x33DFDB0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x33DFE34 Offset: 0x33DFE34 VA: 0x33DFE34
	public void Prepare(COGOBFBPKKN data) { }

	// RVA: 0x33DFF58 Offset: 0x33DFF58 VA: 0x33DFF58
	public void ShowTips(COGOBFBPKKN data) { }

	// RVA: 0x33E0010 Offset: 0x33E0010 VA: 0x33E0010
	private void ShowKillEventStartTips(COGOBFBPKKN data) { }

	// RVA: 0x33E01BC Offset: 0x33E01BC VA: 0x33E01BC
	private void ShowTargetOpeningTips(COGOBFBPKKN data) { }

	// RVA: 0x33E0400 Offset: 0x33E0400 VA: 0x33E0400
	private void ShowTeammateOpeningTips(COGOBFBPKKN data) { }

	// RVA: 0x33E0644 Offset: 0x33E0644 VA: 0x33E0644
	private void ShowOthersOpeningTips(COGOBFBPKKN data, string iconName) { }

	// RVA: 0x33E00FC Offset: 0x33E00FC VA: 0x33E00FC
	private void ShowCommonEnemyStartTips(COGOBFBPKKN data) { }

	// RVA: 0x33E1224 Offset: 0x33E1224 VA: 0x33E1224
	public void ShowKillEndTips(UiHudAdminabuseEventEndContext context) { }

	// RVA: 0x33E0BF0 Offset: 0x33E0BF0 VA: 0x33E0BF0
	private float PlayTipsAnimation(string animationName) { }

	// RVA: 0x33E1C24 Offset: 0x33E1C24 VA: 0x33E1C24
	private static bool IsLocalKillEndSuccess(COGOBFBPKKN data, KDPKPGPCLPJ endReason, uint killerPlayerID) { }

	// RVA: 0x33E20A8 Offset: 0x33E20A8 VA: 0x33E20A8
	private static bool ShouldPlayRewardClaimSound(COGOBFBPKKN data, KDPKPGPCLPJ endReason, uint killerPlayerID) { }

	// RVA: 0x33E087C Offset: 0x33E087C VA: 0x33E087C
	public void SetKillIcon(string killIconSpriteName) { }

	// RVA: 0x33E21A8 Offset: 0x33E21A8 VA: 0x33E21A8
	private void CloseAfterKillEndTips() { }

	// RVA: 0x33E201C Offset: 0x33E201C VA: 0x33E201C
	public void Finish() { }

	// RVA: 0x33E16B0 Offset: 0x33E16B0 VA: 0x33E16B0
	private string BuildKillEndTipText(COGOBFBPKKN data, KDPKPGPCLPJ endReason, uint killerPlayerID, out List<ResourceID> spriteResList) { }

	// RVA: 0x33E1D14 Offset: 0x33E1D14 VA: 0x33E1D14
	private string BuildCommonEnemyEndTipText(COGOBFBPKKN data, KDPKPGPCLPJ endReason, uint killerPlayerID, out List<ResourceID> spriteResList) { }

	// RVA: 0x33E2204 Offset: 0x33E2204 VA: 0x33E2204
	private static string BuildSelfKillSharedRewardTipText(COGOBFBPKKN data, out List<ResourceID> spriteResList) { }

	// RVA: 0x33E09B8 Offset: 0x33E09B8 VA: 0x33E09B8
	private void RefreshTargetOpeningTipLabel(COGOBFBPKKN data, UILabel tipLabel) { }

	// RVA: 0x33E0DBC Offset: 0x33E0DBC VA: 0x33E0DBC
	private void RefreshTeammateOpeningTipLabel(COGOBFBPKKN data, UILabel tipLabel) { }

	// RVA: 0x33E0FF0 Offset: 0x33E0FF0 VA: 0x33E0FF0
	private void RefreshOthersOpeningTipLabel(COGOBFBPKKN data, UILabel tipLabel) { }

	// RVA: 0x33DFB9C Offset: 0x33DFB9C VA: 0x33DFB9C
	private void HideTips() { }

	// RVA: 0x33DFCFC Offset: 0x33DFCFC VA: 0x33DFCFC
	private void CancelHideDelayCall() { }

	// RVA: 0x33E2394 Offset: 0x33E2394 VA: 0x33E2394
	public void .ctor() { }

	// RVA: 0x33E241C Offset: 0x33E241C VA: 0x33E241C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x33E2424 Offset: 0x33E2424 VA: 0x33E2424
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x33E242C Offset: 0x33E242C VA: 0x33E242C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
