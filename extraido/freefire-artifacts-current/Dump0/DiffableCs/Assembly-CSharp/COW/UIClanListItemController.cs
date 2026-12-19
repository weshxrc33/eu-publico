// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIClanListItemController : UIEasyListItemController // TypeDefIndex: 20067
{

	// Fields
	private UIClanListItemView m_View; // 0xC8
	private UIModelClan m_ModelClan; // 0xD0
	private ClanInfo m_ClanInfo; // 0xD8
	private EClanSearchLabelType m_SearchLabelType; // 0xE0

	// Methods

	// RVA: 0x2EEA51C Offset: 0x2EEA51C VA: 0x2EEA51C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2EEA5C8 Offset: 0x2EEA5C8 VA: 0x2EEA5C8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2EEA8BC Offset: 0x2EEA8BC VA: 0x2EEA8BC Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2EEBD0C Offset: 0x2EEBD0C VA: 0x2EEBD0C Slot: 57
	public override void OnItemBtnClick() { }

	// RVA: 0x2EEBE1C Offset: 0x2EEBE1C VA: 0x2EEBE1C
	public void UpdateRank(int rank) { }

	// RVA: 0x2EEBFA4 Offset: 0x2EEBFA4 VA: 0x2EEBFA4
	public void UpdateCSRank(int rank) { }

	// RVA: 0x2EEB0C4 Offset: 0x2EEB0C4 VA: 0x2EEB0C4
	private void UpdateLocalClan() { }

	// RVA: 0x2EEB2E8 Offset: 0x2EEB2E8 VA: 0x2EEB2E8
	private void UpdateClanIcon() { }

	// RVA: 0x2EEB534 Offset: 0x2EEB534 VA: 0x2EEB534
	private void UpdateMembersContainer() { }

	// RVA: 0x2EEB7E0 Offset: 0x2EEB7E0 VA: 0x2EEB7E0
	private void UpdateApprovalContainer() { }

	// RVA: 0x2EEBB70 Offset: 0x2EEBB70 VA: 0x2EEBB70
	private void OnClanItemStateChanged(ClanInfo ctx) { }

	// RVA: 0x2EEC128 Offset: 0x2EEC128 VA: 0x2EEC128
	public void .ctor() { }

	// RVA: 0x2EEC130 Offset: 0x2EEC130 VA: 0x2EEC130
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2EEC138 Offset: 0x2EEC138 VA: 0x2EEC138
	public void <>iFixBaseProxy_OnItemBtnClick() { }
}
