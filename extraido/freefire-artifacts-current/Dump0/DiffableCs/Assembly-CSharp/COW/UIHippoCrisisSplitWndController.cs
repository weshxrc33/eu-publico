// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHippoCrisisSplitWndController : UIPopupWindowController // TypeDefIndex: 16979
{

	// Fields
	private UIHippoCrisisSplitWndView m_View; // 0xF0
	private uint m_MaxNum; // 0xF8
	private CHJDJHMPOJG m_ItemData; // 0x100
	private UIModelHippoCrisis m_ModelHippoCrisis; // 0x108
	private uint m_SelectNum; // 0x110
	private EHippoInventory.EquipType m_SourceEquipType; // 0x114
	private EHippoInventory.EquipType m_DstEquipType; // 0x118
	private EDragReleaseResponseAreaType m_DstAreaType; // 0x11C
	private EHippoCrisisEquipmentSlot m_SourceEquipmentSlot; // 0x120
	private IHippoCrisisBackPackItemUIData m_ItemUIData; // 0x128
	private uint BatchPlusNum; // 0x130

	// Methods

	// RVA: 0x203838C Offset: 0x203838C VA: 0x203838C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2038438 Offset: 0x2038438 VA: 0x2038438 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x20387C8 Offset: 0x20387C8 VA: 0x20387C8 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x2038864 Offset: 0x2038864 VA: 0x2038864 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x20388C8 Offset: 0x20388C8 VA: 0x20388C8
	public void SetData(IHippoCrisisBackPackItemUIData itemUIData, EHippoInventory.EquipType sourceEquipType, EHippoInventory.EquipType dstEquipType, EDragReleaseResponseAreaType dstAreaType, EHippoCrisisEquipmentSlot sourceEquipmentSlot) { }

	// RVA: 0x2038D34 Offset: 0x2038D34 VA: 0x2038D34
	private void RefreshView() { }

	// RVA: 0x2039628 Offset: 0x2039628 VA: 0x2039628
	private void RefreshValueAndWeight() { }

	// RVA: 0x2039710 Offset: 0x2039710 VA: 0x2039710
	private void OnConfirmBtnClick() { }

	// RVA: 0x2039944 Offset: 0x2039944 VA: 0x2039944
	private void UpdateBackpackDataChange(IHippoCrisisBackPackItemUIData data) { }

	// RVA: 0x2039B00 Offset: 0x2039B00 VA: 0x2039B00
	private void OnMinusBtnClick() { }

	// RVA: 0x2039BDC Offset: 0x2039BDC VA: 0x2039BDC
	private void OnNumPlusBtnClick() { }

	// RVA: 0x2039DCC Offset: 0x2039DCC VA: 0x2039DCC
	private void OnPlusBtnClick() { }

	// RVA: 0x2039C40 Offset: 0x2039C40 VA: 0x2039C40
	private void PlusNum(uint plusNum) { }

	// RVA: 0x2039E90 Offset: 0x2039E90 VA: 0x2039E90
	private void OnSliderValueChange() { }

	// RVA: 0x2039E30 Offset: 0x2039E30 VA: 0x2039E30
	private void SetModifyBtnView() { }

	// RVA: 0x203A018 Offset: 0x203A018 VA: 0x203A018
	private void SetMinBtnView() { }

	// RVA: 0x203A0C4 Offset: 0x203A0C4 VA: 0x203A0C4
	private void SetPlusBtnView() { }

	// RVA: 0x2039198 Offset: 0x2039198 VA: 0x2039198
	private void StartGuide() { }

	// RVA: 0x203A1E0 Offset: 0x203A1E0 VA: 0x203A1E0
	public void .ctor() { }

	// RVA: 0x203A1F8 Offset: 0x203A1F8 VA: 0x203A1F8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x203A200 Offset: 0x203A200 VA: 0x203A200
	public bool <>iFixBaseProxy_ClosedByEsc() { }

	// RVA: 0x203A208 Offset: 0x203A208 VA: 0x203A208
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 16978
{

	// Fields
	public EventID eventId; // 0x10

	// Methods

	// RVA: 0x203A1D8 Offset: 0x203A1D8 VA: 0x203A1D8
	public void .ctor() { }

	// RVA: 0x203A210 Offset: 0x203A210 VA: 0x203A210
	internal void <StartGuide>b__0() { }

	// RVA: 0x203A2EC Offset: 0x203A2EC VA: 0x203A2EC
	internal void <StartGuide>b__1() { }
}
