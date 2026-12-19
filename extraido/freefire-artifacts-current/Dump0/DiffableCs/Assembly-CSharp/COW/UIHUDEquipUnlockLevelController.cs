// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDEquipUnlockLevelController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 16616
{

	// Fields
	private UIHUDEquipUnlockLevelView m_View; // 0xF0
	private List<UIHudBanknoteShopLevelListController> m_LevelList; // 0xF8
	private int m_OneLevelSetCount; // 0x100
	private UITimeLabelHelper m_EndTime; // 0x108

	// Methods

	// RVA: 0x1E5CCE0 Offset: 0x1E5CCE0 VA: 0x1E5CCE0
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E5CD8C Offset: 0x1E5CD8C VA: 0x1E5CD8C Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1E5CFB4 Offset: 0x1E5CFB4 VA: 0x1E5CFB4 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1E5D040 Offset: 0x1E5D040 VA: 0x1E5D040 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E5D570 Offset: 0x1E5D570 VA: 0x1E5D570 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1E5D2D0 Offset: 0x1E5D2D0 VA: 0x1E5D2D0
	public void SetUpData() { }

	// RVA: 0x1E5D634 Offset: 0x1E5D634 VA: 0x1E5D634
	public void InitOneLevel(int levelIndex) { }

	// RVA: 0x1E5D7EC Offset: 0x1E5D7EC VA: 0x1E5D7EC
	public void ShowWindow(float showTime) { }

	// RVA: 0x1E5CE54 Offset: 0x1E5CE54 VA: 0x1E5CE54
	public void UpdateUnLockInfo() { }

	// RVA: 0x1E5DA34 Offset: 0x1E5DA34 VA: 0x1E5DA34
	public void RefreshSelectedItem() { }

	// RVA: 0x1E5DA88 Offset: 0x1E5DA88 VA: 0x1E5DA88
	public void OnConfirm() { }

	// RVA: 0x1E5DD5C Offset: 0x1E5DD5C VA: 0x1E5DD5C
	public void SendSelectInfoToServer() { }

	// RVA: 0x1E5DE88 Offset: 0x1E5DE88 VA: 0x1E5DE88
	private void Update() { }

	// RVA: 0x1E5DF18 Offset: 0x1E5DF18 VA: 0x1E5DF18
	public void .ctor() { }

	// RVA: 0x1E5DF20 Offset: 0x1E5DF20 VA: 0x1E5DF20
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E5DF28 Offset: 0x1E5DF28 VA: 0x1E5DF28
	public void <>iFixBaseProxy_OnUIDestory() { }
}
