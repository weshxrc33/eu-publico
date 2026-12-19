// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIRoomTeamInfoController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 23380
{

	// Fields
	private UIRoomTeamInfoView m_View; // 0xF0
	private List<UIRoomTeamInfoItemController> m_MemberList; // 0xF8
	private UIModelCustomRoom m_ModelRoom; // 0x100

	// Methods

	// RVA: 0x3F4EBBC Offset: 0x3F4EBBC VA: 0x3F4EBBC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F4EC68 Offset: 0x3F4EC68 VA: 0x3F4EC68 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F4EF04 Offset: 0x3F4EF04 VA: 0x3F4EF04 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3F4F03C Offset: 0x3F4F03C VA: 0x3F4F03C
	public void RefreshViewData() { }

	// RVA: 0x3F504F4 Offset: 0x3F504F4 VA: 0x3F504F4 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3F5058C Offset: 0x3F5058C VA: 0x3F5058C
	private void OnMaskClick() { }

	// RVA: 0x3F50600 Offset: 0x3F50600 VA: 0x3F50600 Slot: 40
	public override void Hide() { }

	// RVA: 0x3F50950 Offset: 0x3F50950 VA: 0x3F50950 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3F509DC Offset: 0x3F509DC VA: 0x3F509DC Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3F50AA8 Offset: 0x3F50AA8 VA: 0x3F50AA8
	public void .ctor() { }

	// RVA: 0x3F50B34 Offset: 0x3F50B34 VA: 0x3F50B34
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3F50B3C Offset: 0x3F50B3C VA: 0x3F50B3C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3F50B44 Offset: 0x3F50B44 VA: 0x3F50B44
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x3F50B4C Offset: 0x3F50B4C VA: 0x3F50B4C
	public void <>iFixBaseProxy_Hide() { }
}
