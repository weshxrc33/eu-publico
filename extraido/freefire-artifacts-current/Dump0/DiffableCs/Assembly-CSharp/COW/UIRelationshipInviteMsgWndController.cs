// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIRelationshipInviteMsgWndController : UIPopupWindowController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 23252
{

	// Fields
	private UIRelationshipInviteMsgWndView m_View; // 0xF0

	// Methods

	// RVA: 0x3ECD18C Offset: 0x3ECD18C VA: 0x3ECD18C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3ECD3B4 Offset: 0x3ECD3B4 VA: 0x3ECD3B4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3ECD478 Offset: 0x3ECD478 VA: 0x3ECD478
	public static ResourceID GetResourceID() { }

	// RVA: 0x3ECD524 Offset: 0x3ECD524 VA: 0x3ECD524
	public void SetUIData(List<RelationshipMessageInfo> msgInfos) { }

	// RVA: 0x3ECD708 Offset: 0x3ECD708 VA: 0x3ECD708 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3ECD7E8 Offset: 0x3ECD7E8 VA: 0x3ECD7E8 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3ECD858 Offset: 0x3ECD858 VA: 0x3ECD858 Slot: 80
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3ECDA10 Offset: 0x3ECDA10 VA: 0x3ECDA10 Slot: 81
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3ECDA9C Offset: 0x3ECDA9C VA: 0x3ECDA9C
	public void .ctor() { }

	// RVA: 0x3ECDAA4 Offset: 0x3ECDAA4 VA: 0x3ECDAA4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3ECDAAC Offset: 0x3ECDAAC VA: 0x3ECDAAC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
