// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIRoomParamsInRoomItemController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23330
{

	// Fields
	private UIRoomParamsInRoomItemView m_View; // 0xB0
	private JJPFICKGFLK m_ParamData; // 0xB8
	private static readonly int OverFlowWidth; // 0x0
	private string m_TipsString; // 0xC0
	private Vector3 m_ValuePos; // 0xC8

	// Methods

	// RVA: 0x3F24D04 Offset: 0x3F24D04 VA: 0x3F24D04
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F24DB0 Offset: 0x3F24DB0 VA: 0x3F24DB0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F25014 Offset: 0x3F25014 VA: 0x3F25014 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3F25078 Offset: 0x3F25078 VA: 0x3F25078 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3F250DC Offset: 0x3F250DC VA: 0x3F250DC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3F25140 Offset: 0x3F25140 VA: 0x3F25140
	public void SetViewData(JJPFICKGFLK data) { }

	// RVA: 0x3F25F2C Offset: 0x3F25F2C VA: 0x3F25F2C
	private void OnMoreBtnClick() { }

	// RVA: 0x3F26118 Offset: 0x3F26118 VA: 0x3F26118 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3F2617C Offset: 0x3F2617C VA: 0x3F2617C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3F251C8 Offset: 0x3F251C8 VA: 0x3F251C8
	private void RefreshUI() { }

	// RVA: 0x3F2623C Offset: 0x3F2623C VA: 0x3F2623C
	public void RefreshLocKey() { }

	// RVA: 0x3F2629C Offset: 0x3F2629C VA: 0x3F2629C
	public void .ctor() { }

	// RVA: 0x3F26344 Offset: 0x3F26344 VA: 0x3F26344
	private static void .cctor() { }

	// RVA: 0x3F26394 Offset: 0x3F26394 VA: 0x3F26394
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F2639C Offset: 0x3F2639C VA: 0x3F2639C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3F263A4 Offset: 0x3F263A4 VA: 0x3F263A4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3F263AC Offset: 0x3F263AC VA: 0x3F263AC
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
