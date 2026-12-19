// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudRoomOBCamHeightController : UIBaseController // TypeDefIndex: 21943
{

	// Fields
	private UIHudRoomOBCamHeightView m_View; // 0xB0
	private bool m_IsDragging; // 0xB8
	private int m_HeightPollFrameCount; // 0xBC

	// Methods

	// RVA: 0x38926D4 Offset: 0x38926D4 VA: 0x38926D4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3892788 Offset: 0x3892788 VA: 0x3892788 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3892AE8 Offset: 0x3892AE8 VA: 0x3892AE8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3892D10 Offset: 0x3892D10 VA: 0x3892D10 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3892D78 Offset: 0x3892D78 VA: 0x3892D78 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3892DDC Offset: 0x3892DDC VA: 0x3892DDC
	public void Update() { }

	// RVA: 0x3892E80 Offset: 0x3892E80 VA: 0x3892E80
	private GDKBIHNOKBH GetLocalObserver() { }

	// RVA: 0x3892F34 Offset: 0x3892F34 VA: 0x3892F34
	private static float HeightToRatio(float height) { }

	// RVA: 0x3893034 Offset: 0x3893034 VA: 0x3893034
	private static float RatioToHeight(float ratio) { }

	// RVA: 0x3892B54 Offset: 0x3892B54 VA: 0x3892B54
	private void RefreshHeight() { }

	// RVA: 0x3893110 Offset: 0x3893110 VA: 0x3893110
	private void UpdateHeightLabel(float height) { }

	// RVA: 0x3893368 Offset: 0x3893368 VA: 0x3893368
	private void OnHeightSliderChange() { }

	// RVA: 0x3893494 Offset: 0x3893494 VA: 0x3893494
	private void OnSliderDragStart() { }

	// RVA: 0x38934F8 Offset: 0x38934F8 VA: 0x38934F8
	private void OnSliderDragEnd() { }

	// RVA: 0x3893558 Offset: 0x3893558 VA: 0x3893558
	public void .ctor() { }

	// RVA: 0x38935E0 Offset: 0x38935E0 VA: 0x38935E0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x38935E8 Offset: 0x38935E8 VA: 0x38935E8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x38935F0 Offset: 0x38935F0 VA: 0x38935F0
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x38935F8 Offset: 0x38935F8 VA: 0x38935F8
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
