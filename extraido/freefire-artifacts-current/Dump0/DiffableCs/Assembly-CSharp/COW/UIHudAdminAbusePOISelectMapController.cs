// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbusePOISelectMapController : UIPopupWindowController // TypeDefIndex: 15813
{

	// Fields
	private UIHudAdminAbusePOISelectMapView m_View; // 0xF0
	private UIMapUtil.MapOffsetContext m_MapOffsetContext; // 0xF8
	private UIHudMapContentAreaNamesView m_AreaNamesView; // 0x100
	private readonly Dictionary<uint, GameObject> m_HotzoneObjects; // 0x108
	private readonly Dictionary<UIToggleButton, IACLGAEILIF> m_HotzoneButtons; // 0x110
	private SafeZone m_CurrentSafeZone; // 0x118
	private bool m_CurrentSafeZoneRect; // 0x120
	private bool m_SafeZoneInitialized; // 0x121
	private Material m_SafeZoneDynamicMaterial; // 0x128
	private uint m_MiniMapLoadTicket; // 0x130
	private uint m_AreaNameLoadTicket; // 0x134
	private Action<uint> m_OnHotzoneSelected; // 0x138
	private uint m_SelectedHotzoneID; // 0x140

	// Methods

	// RVA: 0x1AEE774 Offset: 0x1AEE774 VA: 0x1AEE774
	public static ResourceID GetResourceID() { }

	// RVA: 0x1AEE820 Offset: 0x1AEE820 VA: 0x1AEE820 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1AEEAAC Offset: 0x1AEEAAC VA: 0x1AEEAAC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1AEEB08 Offset: 0x1AEEB08 VA: 0x1AEEB08 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1AEEF44 Offset: 0x1AEEF44 VA: 0x1AEEF44 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1AEEFA0 Offset: 0x1AEEFA0 VA: 0x1AEEFA0
	public void SetViewData(Action<uint> onHotzoneSelected, uint selectedHotzoneID, Transform bgSepAnchor) { }

	[IteratorStateMachine]
	// RVA: 0x1AF0098 Offset: 0x1AF0098 VA: 0x1AF0098
	private IEnumerator AlignMapContainer(Transform bgSepAnchor) { }

	// RVA: 0x1AEF104 Offset: 0x1AEF104 VA: 0x1AEF104
	private void InitMapOffsetContext() { }

	// RVA: 0x1AEF1AC Offset: 0x1AEF1AC VA: 0x1AEF1AC
	private ResourceID InitMapTexture(uint mapID) { }

	// RVA: 0x1AF0190 Offset: 0x1AF0190 VA: 0x1AF0190
	private void OnMiniMapLoaded(uint ticket, bool succeeded, Object resource) { }

	// RVA: 0x1AEFC8C Offset: 0x1AEFC8C VA: 0x1AEFC8C
	private void InitAreaNames(ResourceID areaNameRes) { }

	// RVA: 0x1AF02C8 Offset: 0x1AF02C8 VA: 0x1AF02C8
	private void OnAreaNameLoaded(uint ticket, bool succeeded, Object resource) { }

	// RVA: 0x1AF0454 Offset: 0x1AF0454 VA: 0x1AF0454
	private void InitAreaNamesView(GameObject areaNames) { }

	// RVA: 0x1AEEC64 Offset: 0x1AEEC64 VA: 0x1AEEC64
	private void CancelAsyncLoads() { }

	// RVA: 0x1AF0600 Offset: 0x1AF0600 VA: 0x1AF0600
	private void Update() { }

	// RVA: 0x1AF083C Offset: 0x1AF083C VA: 0x1AF083C
	private void RefreshSafeZoneMaterial() { }

	// RVA: 0x1AEF470 Offset: 0x1AEF470 VA: 0x1AEF470
	private void RefreshHotzones() { }

	// RVA: 0x1AF0C44 Offset: 0x1AF0C44 VA: 0x1AF0C44
	private void OnHotzoneSelected(UIToggleButton hotzoneButton) { }

	// RVA: 0x1AF0E44 Offset: 0x1AF0E44 VA: 0x1AF0E44
	private void OnCloseBtnClick() { }

	// RVA: 0x1AF0EA0 Offset: 0x1AF0EA0 VA: 0x1AF0EA0
	private void OnOKBtnClick() { }

	// RVA: 0x1AF0A94 Offset: 0x1AF0A94 VA: 0x1AF0A94
	private List<IACLGAEILIF> GetPlaceNameDataList() { }

	// RVA: 0x1AEED30 Offset: 0x1AEED30 VA: 0x1AEED30
	private void ClearHotzones() { }

	// RVA: 0x1AEFE6C Offset: 0x1AEFE6C VA: 0x1AEFE6C
	private void InitSafeZone() { }

	// RVA: 0x1AF0F28 Offset: 0x1AF0F28 VA: 0x1AF0F28
	public void BoostDepthAboveAdminAbusePanel() { }

	// RVA: 0x1AF0F88 Offset: 0x1AF0F88 VA: 0x1AF0F88
	public void .ctor() { }

	// RVA: 0x1AF1068 Offset: 0x1AF1068 VA: 0x1AF1068
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1AF1070 Offset: 0x1AF1070 VA: 0x1AF1070
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1AF1078 Offset: 0x1AF1078 VA: 0x1AF1078
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1AF1080 Offset: 0x1AF1080 VA: 0x1AF1080
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <AlignMapContainer>d__19 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15812
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Transform bgSepAnchor; // 0x20
	public UIHudAdminAbusePOISelectMapController <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1AF0164 Offset: 0x1AF0164 VA: 0x1AF0164
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1AF1088 Offset: 0x1AF1088 VA: 0x1AF1088 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1AF108C Offset: 0x1AF108C VA: 0x1AF108C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1AF1184 Offset: 0x1AF1184 VA: 0x1AF1184 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1AF118C Offset: 0x1AF118C VA: 0x1AF118C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1AF11CC Offset: 0x1AF11CC VA: 0x1AF11CC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
