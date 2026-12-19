// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbuseGamePlayKillEventBigMapInfoController : UIBaseController, IGameMissionCountdownUI // TypeDefIndex: 21092
{

	// Fields
	private const string LOC_DESC_HUNTER = "T_55_D_ADMINABUSE_MINIMAP1";
	private const string LOC_REWARD = "T_55_D_ADMINABUSE_MINIMAP2";
	private const string LOC_DESC_TARGET_TEAMMATE = "T_55_D_ADMINABUSE_MINIMAP3";
	private const string LOC_DESC_TARGET = "T_55_D_ADMINABUSE_MINIMAP4";
	private const string LOC_DESC_ADMIN = "T_55_D_ADMINABUSE_BOUNTY2";
	private const string LOC_TIME_PERMANENT = "T_55_D_ADMINABUSE_COMMON_TEXT9";
	private UIHudAdminAbuseGamePlayKillEventBigMapInfoView m_View; // 0xB0
	private COGOBFBPKKN m_EventData; // 0xB8
	private float m_TimeCount; // 0xC0
	private MutableString m_CountdownStr; // 0xC8
	private bool m_IsPermanent; // 0xD0

	// Properties
	public bool HasCountdown { get; }

	// Methods

	// RVA: 0x33DE520 Offset: 0x33DE520 VA: 0x33DE520 Slot: 56
	public bool get_HasCountdown() { }

	// RVA: 0x33DE61C Offset: 0x33DE61C VA: 0x33DE61C
	public static ResourceID GetResourceID() { }

	// RVA: 0x33DE6D0 Offset: 0x33DE6D0 VA: 0x33DE6D0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33DE8F0 Offset: 0x33DE8F0 VA: 0x33DE8F0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x33DE954 Offset: 0x33DE954 VA: 0x33DE954 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x33DE9D0 Offset: 0x33DE9D0 VA: 0x33DE9D0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x33DEA5C Offset: 0x33DEA5C VA: 0x33DEA5C
	public void SetViewData(COGOBFBPKKN data) { }

	// RVA: 0x33DF6D8 Offset: 0x33DF6D8 VA: 0x33DF6D8
	public bool IsBountyEvent() { }

	// RVA: 0x33DECC4 Offset: 0x33DECC4 VA: 0x33DECC4
	private void RefreshTitle(COGOBFBPKKN data) { }

	// RVA: 0x33DEEDC Offset: 0x33DEEDC VA: 0x33DEEDC
	private void RefreshDescription(COGOBFBPKKN data) { }

	// RVA: 0x33DF1B0 Offset: 0x33DF1B0 VA: 0x33DF1B0
	private void RefreshRewardLabel(COGOBFBPKKN data) { }

	// RVA: 0x33DF754 Offset: 0x33DF754 VA: 0x33DF754
	private void Update() { }

	// RVA: 0x33DF40C Offset: 0x33DF40C VA: 0x33DF40C
	private void UpdateCountdown(bool forceUpdate) { }

	// RVA: 0x33DF7CC Offset: 0x33DF7CC VA: 0x33DF7CC
	public void .ctor() { }

	// RVA: 0x33DF854 Offset: 0x33DF854 VA: 0x33DF854
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x33DF85C Offset: 0x33DF85C VA: 0x33DF85C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x33DF864 Offset: 0x33DF864 VA: 0x33DF864
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x33DF86C Offset: 0x33DF86C VA: 0x33DF86C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
