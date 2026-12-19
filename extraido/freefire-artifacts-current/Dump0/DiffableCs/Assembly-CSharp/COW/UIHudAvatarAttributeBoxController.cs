// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudAvatarAttributeBoxController : UIBaseController // TypeDefIndex: 17008
{

	// Fields
	private UIHudAvatarAttributeBoxView m_View; // 0xB0
	private UIHudAvatarAttributeBagTipsController m_TipCtrl; // 0xB8
	private List<UIAvatarAttributeBoxItemController> m_CachItemCtrList; // 0xC0
	private AvatarAttributesInfoConfigManager m_ConfigMgr; // 0xC8

	// Methods

	// RVA: 0x204BC44 Offset: 0x204BC44 VA: 0x204BC44
	public static ResourceID GetResourceID() { }

	// RVA: 0x204BCF0 Offset: 0x204BCF0 VA: 0x204BCF0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x204BF84 Offset: 0x204BF84 VA: 0x204BF84
	public void SetShowData(List<uint> ownAttributes, uint mapID, uint gamemodeID, uint difficulty) { }

	// RVA: 0x204C308 Offset: 0x204C308 VA: 0x204C308
	private void TryGetOrCreateBoxItem(uint attributeId, int itemIndex, AvatarAttributesInfoConfigManager configDataManager, uint difficulty) { }

	// RVA: 0x204C650 Offset: 0x204C650 VA: 0x204C650
	private void HideNoUsedItemController(int beginIndex) { }

	// RVA: 0x204C754 Offset: 0x204C754 VA: 0x204C754
	private UIAvatarAttributeBoxItemController GetItemController(int index) { }

	// RVA: 0x204C828 Offset: 0x204C828 VA: 0x204C828
	private void OnItemSelect(UiHuntingGroundSelectAttributeBagContext ctx) { }

	// RVA: 0x204CAD0 Offset: 0x204CAD0 VA: 0x204CAD0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x204CBD4 Offset: 0x204CBD4 VA: 0x204CBD4
	private void CloseUI() { }

	// RVA: 0x204CC48 Offset: 0x204CC48 VA: 0x204CC48
	public void .ctor() { }

	// RVA: 0x204CD00 Offset: 0x204CD00 VA: 0x204CD00
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x204CD08 Offset: 0x204CD08 VA: 0x204CD08
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
