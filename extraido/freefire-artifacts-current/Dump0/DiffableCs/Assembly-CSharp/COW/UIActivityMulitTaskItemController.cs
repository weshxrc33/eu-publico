// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIActivityMulitTaskItemController : UIActivityOperationController, IUIActivityTask // TypeDefIndex: 15370
{

	// Fields
	private List<ClientActivityDesc> m_DescList; // 0xE0
	private UIActivityMulitTaskItemView m_View; // 0xE8
	private UIModelActivity m_Model; // 0xF0
	private List<UIStandardItemMiniController> m_ItemList; // 0xF8
	private EActivity.State m_State; // 0x100
	private UIModelActivity.ActivityOperateStatus m_OperateStatus; // 0x104
	private uint DelayCallID; // 0x108
	private UIActivityOperationController.OperationGo m_OperationGo; // 0x110
	private UIActivityOperationController.OperationGo m_OperationGo1; // 0x148
	private UIActivityOperationController.OperationGo m_OperationGo2; // 0x180
	[CompilerGenerated]
	private bool <ShowModel>k__BackingField; // 0x1B8

	// Properties
	public GameObject RootObject { get; }
	public uint ItemType { get; }
	public bool ShowModel { get; set; }

	// Methods

	// RVA: 0x1966D08 Offset: 0x1966D08 VA: 0x1966D08 Slot: 85
	public EActivity.State GetState() { }

	// RVA: 0x1966D60 Offset: 0x1966D60 VA: 0x1966D60 Slot: 76
	public uint GetRewardActivityId() { }

	// RVA: 0x1966F34 Offset: 0x1966F34 VA: 0x1966F34 Slot: 72
	public GameObject get_RootObject() { }

	// RVA: 0x1966F90 Offset: 0x1966F90 VA: 0x1966F90 Slot: 75
	public uint get_ItemType() { }

	[CompilerGenerated]
	// RVA: 0x1966FE8 Offset: 0x1966FE8 VA: 0x1966FE8 Slot: 74
	public void set_ShowModel(bool value) { }

	[CompilerGenerated]
	// RVA: 0x1966FF0 Offset: 0x1966FF0 VA: 0x1966FF0 Slot: 73
	public bool get_ShowModel() { }

	// RVA: 0x1966FF8 Offset: 0x1966FF8 VA: 0x1966FF8
	public static ResourceID GetResourceID() { }

	// RVA: 0x196709C Offset: 0x196709C VA: 0x196709C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1967534 Offset: 0x1967534 VA: 0x1967534 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1967734 Offset: 0x1967734 VA: 0x1967734 Slot: 80
	public void PlayShowAnimation(int index) { }

	// RVA: 0x19678B8 Offset: 0x19678B8 VA: 0x19678B8 Slot: 79
	public void SetData(List<ClientActivityDesc> list, int index) { }

	// RVA: 0x1968CF0 Offset: 0x1968CF0 VA: 0x1968CF0 Slot: 81
	public void Reload() { }

	// RVA: 0x19680C8 Offset: 0x19680C8 VA: 0x19680C8
	public void RefreshItemState() { }

	// RVA: 0x1968D48 Offset: 0x1968D48 VA: 0x1968D48 Slot: 77
	public void ResetUI() { }

	// RVA: 0x1968EF8 Offset: 0x1968EF8 VA: 0x1968EF8
	protected void OnOperate1() { }

	// RVA: 0x1968FE4 Offset: 0x1968FE4 VA: 0x1968FE4
	protected void OnOperate2() { }

	// RVA: 0x19690D0 Offset: 0x19690D0 VA: 0x19690D0
	protected void OnOperate() { }

	// RVA: 0x19692D0 Offset: 0x19692D0 VA: 0x19692D0 Slot: 84
	public void SetScrollView(UIScrollView scrollView) { }

	// RVA: 0x1969344 Offset: 0x1969344 VA: 0x1969344
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x196942C Offset: 0x196942C VA: 0x196942C
	private void <PlayShowAnimation>b__23_0() { }

	// RVA: 0x1969458 Offset: 0x1969458 VA: 0x1969458
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1969460 Offset: 0x1969460 VA: 0x1969460
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass24_0 // TypeDefIndex: 15369
{

	// Fields
	public AwardDesc awardDesc; // 0x10

	// Methods

	// RVA: 0x19680C0 Offset: 0x19680C0 VA: 0x19680C0
	public void .ctor() { }

	// RVA: 0x1969468 Offset: 0x1969468 VA: 0x1969468
	internal void <SetData>b__0() { }
}
