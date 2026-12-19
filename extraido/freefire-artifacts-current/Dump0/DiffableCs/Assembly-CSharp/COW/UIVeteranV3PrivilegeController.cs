// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIVeteranV3PrivilegeController : UIPopupWindowController // TypeDefIndex: 23981
{

	// Fields
	private UIVeteranV3PrivilegeView m_View; // 0xF0
	private readonly string Animation_LongTerm_In; // 0xF8
	private UIModelVeteran m_VeteranModel; // 0x100
	private UIModelInventory m_InventoryModel; // 0x108
	private uint m_delayCallCloseAnim; // 0x110
	private List<UIVeteranV3PrivilegeItemController> m_CtrlItemList; // 0x118

	// Methods

	// RVA: 0x42143E4 Offset: 0x42143E4 VA: 0x42143E4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x42148F0 Offset: 0x42148F0 VA: 0x42148F0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x42149BC Offset: 0x42149BC VA: 0x42149BC
	public static ResourceID GetResourceID() { }

	// RVA: 0x4214A68 Offset: 0x4214A68 VA: 0x4214A68 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x4214AD0 Offset: 0x4214AD0 VA: 0x4214AD0
	private void OnCloseButtonClick() { }

	// RVA: 0x42146AC Offset: 0x42146AC VA: 0x42146AC
	public void ShowVeteranPrivilege() { }

	// RVA: 0x4215130 Offset: 0x4215130 VA: 0x4215130
	public void .ctor() { }

	// RVA: 0x42151E8 Offset: 0x42151E8 VA: 0x42151E8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x42151F0 Offset: 0x42151F0 VA: 0x42151F0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x42151F8 Offset: 0x42151F8 VA: 0x42151F8
	public bool <>iFixBaseProxy_ClosedByEsc() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PrivilegeType // TypeDefIndex: 23980
{

	// Fields
	public int value__; // 0x0
	public const UIVeteranV3PrivilegeController.PrivilegeType FightBuff = 1;
	public const UIVeteranV3PrivilegeController.PrivilegeType FreeTrialCard = 2;
	public const UIVeteranV3PrivilegeController.PrivilegeType GameBuff = 3;
	public const UIVeteranV3PrivilegeController.PrivilegeType Activity = 4;
	public const UIVeteranV3PrivilegeController.PrivilegeType BooyahPass = 5;
	public const UIVeteranV3PrivilegeController.PrivilegeType Max = 6;
}
