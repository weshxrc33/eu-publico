// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIAwardItemController : UIBaseController // TypeDefIndex: 19817
{

	// Fields
	private UIAwardItemView m_View; // 0xB0
	private BaseItemInfo m_Info; // 0xB8
	private int m_AwardKey; // 0xC0
	private UIAwardItemController.EquipmentState m_EquipmentState; // 0xC4

	// Properties
	public BaseItemInfo ItemInfo { get; set; }
	public int AwardKey { get; }

	// Methods

	// RVA: 0x2D7FA28 Offset: 0x2D7FA28 VA: 0x2D7FA28
	public BaseItemInfo get_ItemInfo() { }

	// RVA: 0x2D7FA88 Offset: 0x2D7FA88 VA: 0x2D7FA88
	public void set_ItemInfo(BaseItemInfo value) { }

	// RVA: 0x2D7FAF8 Offset: 0x2D7FAF8 VA: 0x2D7FAF8
	public int get_AwardKey() { }

	// RVA: 0x2D7FB58 Offset: 0x2D7FB58 VA: 0x2D7FB58
	public static ResourceID GetResourceID() { }

	// RVA: 0x2D7FC04 Offset: 0x2D7FC04 VA: 0x2D7FC04 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D7FE38 Offset: 0x2D7FE38 VA: 0x2D7FE38
	public void SetViewData(BaseItemInfo info) { }

	// RVA: 0x2D80008 Offset: 0x2D80008 VA: 0x2D80008
	public void SetToggleVisible(bool v) { }

	// RVA: 0x2D800E0 Offset: 0x2D800E0 VA: 0x2D800E0
	public void SetAwardCheckState() { }

	// RVA: 0x2D80304 Offset: 0x2D80304 VA: 0x2D80304
	public void SetAwardUnCheckState() { }

	// RVA: 0x2D80378 Offset: 0x2D80378 VA: 0x2D80378
	public void SetAwardEquippedState() { }

	// RVA: 0x2D803EC Offset: 0x2D803EC VA: 0x2D803EC
	public bool IsAlreadyEquipped() { }

	// RVA: 0x2D80454 Offset: 0x2D80454 VA: 0x2D80454
	public CSSharedItemDataManager.ItemType GetAwardType() { }

	// RVA: 0x2D804CC Offset: 0x2D804CC VA: 0x2D804CC
	public int GetAwardSubType() { }

	// RVA: 0x2D7FEF4 Offset: 0x2D7FEF4 VA: 0x2D7FEF4
	public static int GenAwardKey(BaseItemInfo info) { }

	// RVA: 0x2D80154 Offset: 0x2D80154 VA: 0x2D80154
	private void SetToggleValue(bool v) { }

	// RVA: 0x2D8054C Offset: 0x2D8054C VA: 0x2D8054C
	private void OnToggleSelected() { }

	// RVA: 0x2D801D0 Offset: 0x2D801D0 VA: 0x2D801D0
	private void RefreshUI() { }

	// RVA: 0x2D8086C Offset: 0x2D8086C VA: 0x2D8086C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2D808D0 Offset: 0x2D808D0 VA: 0x2D808D0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2D80934 Offset: 0x2D80934 VA: 0x2D80934
	public void .ctor() { }

	// RVA: 0x2D809CC Offset: 0x2D809CC VA: 0x2D809CC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2D809D4 Offset: 0x2D809D4 VA: 0x2D809D4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2D809DC Offset: 0x2D809DC VA: 0x2D809DC
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EquipmentState // TypeDefIndex: 19816
{

	// Fields
	public int value__; // 0x0
	public const UIAwardItemController.EquipmentState EQUIPMENTSTATE_NONE = 0;
	public const UIAwardItemController.EquipmentState EQUIPMENTSTATE_CHECK = 1;
	public const UIAwardItemController.EquipmentState EQUIPMENTSTATE_UNCHECK = 2;
	public const UIAwardItemController.EquipmentState EQUIPMENTSTATE_EQUIPPED = 3;
}
