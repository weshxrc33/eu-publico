// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudEscortEquipSetSelectionController : UIBaseController // TypeDefIndex: 21353
{

	// Fields
	private UIHudEscortEquipSetSelectionView m_View; // 0xB0
	private UIEscortEquipSetItemController m_SelectSetUI; // 0xB8
	private List<UIEscortEquipSetItemController> m_SetItemUIs; // 0xC0
	private UITimeLabelHelper m_EndTime; // 0xC8
	private const int m_MaxItemCout = 6;

	// Methods

	// RVA: 0x34F434C Offset: 0x34F434C VA: 0x34F434C
	public static ResourceID GetResourceID() { }

	// RVA: 0x34F43F8 Offset: 0x34F43F8 VA: 0x34F43F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34F52A0 Offset: 0x34F52A0 VA: 0x34F52A0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x34F5430 Offset: 0x34F5430 VA: 0x34F5430
	private void OnRefreshEquip() { }

	// RVA: 0x34F548C Offset: 0x34F548C VA: 0x34F548C
	private void OnUpdateEquip() { }

	// RVA: 0x34F4F74 Offset: 0x34F4F74 VA: 0x34F4F74
	private int GetEquipSetUIIndex(uint equipSetID) { }

	// RVA: 0x34F4ED8 Offset: 0x34F4ED8 VA: 0x34F4ED8
	public void SetStartState() { }

	// RVA: 0x34F5128 Offset: 0x34F5128 VA: 0x34F5128
	private void OnSelectItem(int index) { }

	// RVA: 0x34F4E08 Offset: 0x34F4E08 VA: 0x34F4E08
	private void SetConfirmButtonState(bool canclick) { }

	// RVA: 0x34F5528 Offset: 0x34F5528 VA: 0x34F5528
	private void OnConfirm() { }

	// RVA: 0x34F4DAC Offset: 0x34F4DAC VA: 0x34F4DAC
	private void RequestEquipInfo() { }

	// RVA: 0x34F5758 Offset: 0x34F5758 VA: 0x34F5758
	private void Update() { }

	// RVA: 0x34F57E8 Offset: 0x34F57E8 VA: 0x34F57E8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x34F584C Offset: 0x34F584C VA: 0x34F584C
	public void .ctor() { }

	// RVA: 0x34F58D4 Offset: 0x34F58D4 VA: 0x34F58D4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x34F58DC Offset: 0x34F58DC VA: 0x34F58DC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x34F58E4 Offset: 0x34F58E4 VA: 0x34F58E4
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
