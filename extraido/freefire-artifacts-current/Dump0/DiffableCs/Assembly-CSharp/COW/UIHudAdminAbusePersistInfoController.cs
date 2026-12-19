// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbusePersistInfoController : UIBaseController // TypeDefIndex: 15798
{

	// Fields
	private const string AdminEnterUpperKey = "T_56_D_ADMINABUSE_BANNER1";
	private const string AdminEnterLowerKey = "T_56_D_ADMINABUSE_BANNER2";
	private const string AdminStayKey = "T_55_L_ADMINABUSE_BANNER2";
	private const string AdminDefaultIcon = "FF_UI_AdminAbuse_people_bg01";
	private UIHudAdminAbusePersistInfoView m_View; // 0xB0
	private Animation m_EnterAnimation; // 0xB8
	private UIHudAdminAbuseEnterFullScreenController m_EnterFullScreenCtrl; // 0xC0
	private UIHudVFXAdminAbuseTrackController m_EnterTrackCtrl; // 0xC8
	private VisualInstanceHolder m_FullScreenEffect; // 0xD0
	private COGOBFBPKKN m_EventData; // 0xD8
	private UIHudAdminAbusePersistInfoController.EState m_CurrentState; // 0xE0
	private uint m_EnterTrackFinishDelay; // 0xE4
	private uint m_EnterTipsDelay; // 0xE8
	private bool m_IsReJoin; // 0xEC
	private bool m_HasShowMatchResult; // 0xED

	// Methods

	// RVA: 0x1AE0E40 Offset: 0x1AE0E40 VA: 0x1AE0E40
	public static ResourceID GetResourceID() { }

	// RVA: 0x1AE0EEC Offset: 0x1AE0EEC VA: 0x1AE0EEC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1AE17C0 Offset: 0x1AE17C0 VA: 0x1AE17C0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1AE141C Offset: 0x1AE141C VA: 0x1AE141C
	private void InitStayInfo() { }

	// RVA: 0x1AE1A68 Offset: 0x1AE1A68 VA: 0x1AE1A68
	public void SetViewData(bool isReJoin) { }

	// RVA: 0x1AE1D14 Offset: 0x1AE1D14 VA: 0x1AE1D14
	private void PlayAdminEnter(UiHudAdminabuseEnterFullScreenContext data) { }

	// RVA: 0x1AE2000 Offset: 0x1AE2000 VA: 0x1AE2000
	private void OnEnterFullScreenFinished(Vector3 startPos) { }

	// RVA: 0x1AE2290 Offset: 0x1AE2290 VA: 0x1AE2290
	private void OnEnterTrackTimeout() { }

	// RVA: 0x1AE23AC Offset: 0x1AE23AC VA: 0x1AE23AC
	private void OnEnterTrackFinished() { }

	// RVA: 0x1AE25B4 Offset: 0x1AE25B4 VA: 0x1AE25B4
	private void TriggerAdminEnterInfo() { }

	// RVA: 0x1AE1CA8 Offset: 0x1AE1CA8 VA: 0x1AE1CA8
	private void RefreshPersistState() { }

	// RVA: 0x1AE1668 Offset: 0x1AE1668 VA: 0x1AE1668
	private void ShowState(UIHudAdminAbusePersistInfoController.EState state) { }

	// RVA: 0x1AE29E0 Offset: 0x1AE29E0 VA: 0x1AE29E0
	private void RefreshFullScreenEffect() { }

	// RVA: 0x1AE2C88 Offset: 0x1AE2C88 VA: 0x1AE2C88
	private void OnMatchEnd() { }

	// RVA: 0x1AE19EC Offset: 0x1AE19EC VA: 0x1AE19EC
	private void ClearFullScreenEffect() { }

	// RVA: 0x1AE28FC Offset: 0x1AE28FC VA: 0x1AE28FC
	private void ResetAnim() { }

	// RVA: 0x1AE1908 Offset: 0x1AE1908 VA: 0x1AE1908
	private void CancelEnterFullScreen() { }

	// RVA: 0x1AE2D2C Offset: 0x1AE2D2C VA: 0x1AE2D2C
	private void OnEventStart(UiHudAdminabuseEventStartContext data) { }

	// RVA: 0x1AE2DE0 Offset: 0x1AE2DE0 VA: 0x1AE2DE0
	private void OnEventEnd(UiHudAdminabuseEventEndContext data) { }

	// RVA: 0x1AE2EA4 Offset: 0x1AE2EA4 VA: 0x1AE2EA4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1AE2F2C Offset: 0x1AE2F2C VA: 0x1AE2F2C
	private void <OnUIInit>b__17_0(StartObserveTargetContext context) { }

	// RVA: 0x1AE2F30 Offset: 0x1AE2F30 VA: 0x1AE2F30
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1AE2F38 Offset: 0x1AE2F38 VA: 0x1AE2F38
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EState // TypeDefIndex: 15796
{

	// Fields
	public int value__; // 0x0
	public const UIHudAdminAbusePersistInfoController.EState None = 0;
	public const UIHudAdminAbusePersistInfoController.EState AdminEnterFullScreen = 1;
	public const UIHudAdminAbusePersistInfoController.EState AdminEnterTrack = 2;
	public const UIHudAdminAbusePersistInfoController.EState AdminStay = 3;
	public const UIHudAdminAbusePersistInfoController.EState Event = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0 // TypeDefIndex: 15797
{

	// Fields
	public UIHudAdminAbusePersistInfoController <>4__this; // 0x10
	public Vector3 startPos; // 0x18

	// Methods

	// RVA: 0x1AE1FF8 Offset: 0x1AE1FF8 VA: 0x1AE1FF8
	public void .ctor() { }

	// RVA: 0x1AE2F40 Offset: 0x1AE2F40 VA: 0x1AE2F40
	internal void <PlayAdminEnter>b__0() { }
}
