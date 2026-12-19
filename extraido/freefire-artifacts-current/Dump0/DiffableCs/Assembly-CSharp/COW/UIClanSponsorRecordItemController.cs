// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIClanSponsorRecordItemController : UIBaseController, UITable2.IUITable2Item // TypeDefIndex: 13571
{

	// Fields
	private UIClanSponsorRecordItemView m_View; // 0xB0
	private UIModelClan m_ModelClan; // 0xB8
	private UIBaseProfileInfoController m_CurrentCtrl; // 0xC0
	private UIBaseProfileInfoController m_HistoryCtrl; // 0xC8

	// Methods

	// RVA: 0x61A1964 Offset: 0x61A1964 VA: 0x61A1964
	public static ResourceID GetResourceID() { }

	// RVA: 0x61A1A08 Offset: 0x61A1A08 VA: 0x61A1A08 Slot: 26
	protected override void OnUIInit() { }

	[IDTag(0)]
	// RVA: 0x61A1BF8 Offset: 0x61A1BF8 VA: 0x61A1BF8
	public void SetUIData(ClanPrivilegeRecord data) { }

	[IDTag(1)]
	// RVA: 0x61A21AC Offset: 0x61A21AC VA: 0x61A21AC
	public void SetUIData(ClanPrivilegeHistoryRecord data) { }

	// RVA: 0x61A24F8 Offset: 0x61A24F8 VA: 0x61A24F8 Slot: 56
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x61A2658 Offset: 0x61A2658 VA: 0x61A2658 Slot: 57
	public void SetPosition(Vector2 position) { }

	// RVA: 0x61A26E8 Offset: 0x61A26E8 VA: 0x61A26E8 Slot: 58
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x61A27D8 Offset: 0x61A27D8 VA: 0x61A27D8
	public void .ctor() { }

	// RVA: 0x61A2860 Offset: 0x61A2860 VA: 0x61A2860
	public void <>iFixBaseProxy_OnUIInit() { }
}
