// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPetItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 22967
{

	// Fields
	private UIPetCommonItemView m_View; // 0xC8
	private uint m_DelayCallID; // 0xD0
	private PetInfo pet_info; // 0xD8
	private UIModelEvoPass m_ModelEvoPass; // 0xE0
	private bool isSelected; // 0xE8

	// Methods

	// RVA: 0x3D52390 Offset: 0x3D52390 VA: 0x3D52390 Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x3D523EC Offset: 0x3D523EC VA: 0x3D523EC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D52498 Offset: 0x3D52498 VA: 0x3D52498 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D52820 Offset: 0x3D52820 VA: 0x3D52820 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x3D52D4C Offset: 0x3D52D4C VA: 0x3D52D4C Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x3D52B2C Offset: 0x3D52B2C VA: 0x3D52B2C
	public void SetHighLightBGState(bool show) { }

	// RVA: 0x3D52DBC Offset: 0x3D52DBC VA: 0x3D52DBC Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3D52ED4 Offset: 0x3D52ED4 VA: 0x3D52ED4
	public void RefreshData() { }

	// RVA: 0x3D52BAC Offset: 0x3D52BAC VA: 0x3D52BAC
	public void CheckNewTag(int id) { }

	// RVA: 0x3D532D4 Offset: 0x3D532D4 VA: 0x3D532D4
	private void LoveInfoChanged(object[] param) { }

	// RVA: 0x3D5320C Offset: 0x3D5320C VA: 0x3D5320C
	public void SetCarryShow(PetInfo info) { }

	// RVA: 0x3D53554 Offset: 0x3D53554 VA: 0x3D53554 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3D535E4 Offset: 0x3D535E4 VA: 0x3D535E4 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3D5384C Offset: 0x3D5384C VA: 0x3D5384C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3D539B8 Offset: 0x3D539B8 VA: 0x3D539B8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3D539C0 Offset: 0x3D539C0 VA: 0x3D539C0
	private void <LoveInfoChanged>b__14_0() { }

	// RVA: 0x3D539EC Offset: 0x3D539EC VA: 0x3D539EC
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x3D53A68 Offset: 0x3D53A68 VA: 0x3D53A68
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D53A70 Offset: 0x3D53A70 VA: 0x3D53A70
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x3D53A78 Offset: 0x3D53A78 VA: 0x3D53A78
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }

	// RVA: 0x3D53A80 Offset: 0x3D53A80 VA: 0x3D53A80
	public void <>iFixBaseProxy_OnUIDestory() { }
}
