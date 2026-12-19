// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbuseGamePlayKillEventMiniInfoController : UIBaseController // TypeDefIndex: 21095
{

	// Fields
	private const string LOC_PROGRESS_HUNTER = "T_55_D_ADMINABUSE_MAINTAB6";
	private const string LOC_PROGRESS_TARGET_OR_TEAMMATE = "T_55_D_ADMINABUSE_MINIMAP4";
	private const string LOC_PROGRESS_COMMON_ENEMY = "T_55_D_ADMINABUSE_BOUNTY2";
	private const string LOC_TIME_PERMANENT = "T_55_D_ADMINABUSE_COMMON_TEXT9";
	private UIHudAdminAbuseGamePlayKillEventMiniInfoView m_View; // 0xB0
	private COGOBFBPKKN m_EventData; // 0xB8
	private float m_TimeCount; // 0xC0
	private MutableString m_CountdownStr; // 0xC8
	private bool m_IsPermanent; // 0xD0
	private int m_Duration; // 0xD4

	// Methods

	// RVA: 0x33E2964 Offset: 0x33E2964 VA: 0x33E2964
	public static ResourceID GetResourceID() { }

	// RVA: 0x33E2A18 Offset: 0x33E2A18 VA: 0x33E2A18 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33E2BB4 Offset: 0x33E2BB4 VA: 0x33E2BB4 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x33E2D80 Offset: 0x33E2D80 VA: 0x33E2D80 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x33E2E0C Offset: 0x33E2E0C VA: 0x33E2E0C
	public void SetViewData(COGOBFBPKKN data) { }

	// RVA: 0x33E3094 Offset: 0x33E3094 VA: 0x33E3094
	private void RefreshProgressText(COGOBFBPKKN data) { }

	// RVA: 0x33E3518 Offset: 0x33E3518 VA: 0x33E3518
	private void Update() { }

	// RVA: 0x33E321C Offset: 0x33E321C VA: 0x33E321C
	private void UpdateCountdown(bool forceUpdate) { }

	// RVA: 0x33E3590 Offset: 0x33E3590 VA: 0x33E3590
	public void .ctor() { }

	// RVA: 0x33E3618 Offset: 0x33E3618 VA: 0x33E3618
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x33E3620 Offset: 0x33E3620 VA: 0x33E3620
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x33E3628 Offset: 0x33E3628 VA: 0x33E3628
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
