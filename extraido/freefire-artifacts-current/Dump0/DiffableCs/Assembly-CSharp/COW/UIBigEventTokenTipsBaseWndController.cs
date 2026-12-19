// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEventTokenTipsBaseWndController : UIPopupWindowController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 14771
{

	// Fields
	private UIModelBigEvent m_ModelBigEvent; // 0xF0
	protected UIEasyList TokenItemContainer; // 0xF8
	protected UILabel Desc; // 0x100
	protected uint m_TempTokenId; // 0x108

	// Methods

	// RVA: 0x1718660 Offset: 0x1718660 VA: 0x1718660
	public static ResourceID GetResourceID() { }

	// RVA: 0x1718704 Offset: 0x1718704 VA: 0x1718704 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1718860 Offset: 0x1718860 VA: 0x1718860
	public void SetToken(uint token_id, string token_desc = "") { }

	// RVA: 0x1718AA4 Offset: 0x1718AA4 VA: 0x1718AA4
	private void OnClickTokenLinkCallback() { }

	// RVA: 0x1718B00 Offset: 0x1718B00 VA: 0x1718B00 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x1718B68 Offset: 0x1718B68 VA: 0x1718B68 Slot: 82
	public virtual UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x1718C40 Offset: 0x1718C40 VA: 0x1718C40 Slot: 83
	public virtual void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1718D04 Offset: 0x1718D04 VA: 0x1718D04 Slot: 84
	public virtual uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1718978 Offset: 0x1718978 VA: 0x1718978
	protected void OnShowTipsTokenInfo() { }

	// RVA: 0x1718D88 Offset: 0x1718D88 VA: 0x1718D88
	public void .ctor() { }

	// RVA: 0x1718D90 Offset: 0x1718D90 VA: 0x1718D90
	public void <>iFixBaseProxy_OnUIInit() { }
}
