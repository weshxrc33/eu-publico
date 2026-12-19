// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIActivityMulitAwardTaskItemController : UIActivityOperationController, IUIActivityTask // TypeDefIndex: 15365
{

	// Fields
	private List<ClientActivityDesc> m_DescList; // 0xE0
	private UIActivityMulitAwardTaskItemView m_View; // 0xE8
	private UIModelActivity m_Model; // 0xF0
	private List<UIStandardItemMiniController> m_ItemList; // 0xF8
	private List<GameObject> mSymbolList; // 0x100
	private List<AwardDesc> m_Rewards; // 0x108
	private EActivity.State m_State; // 0x110
	private UIModelActivity.ActivityOperateStatus m_OperateStatus; // 0x114
	[CompilerGenerated]
	private bool <ShowModel>k__BackingField; // 0x118
	private uint DelayCallID; // 0x11C

	// Properties
	public GameObject RootObject { get; }
	public uint ItemType { get; }
	public bool ShowModel { get; set; }

	// Methods

	// RVA: 0x195FB50 Offset: 0x195FB50 VA: 0x195FB50 Slot: 85
	public EActivity.State GetState() { }

	// RVA: 0x195FBA8 Offset: 0x195FBA8 VA: 0x195FBA8 Slot: 76
	public uint GetRewardActivityId() { }

	// RVA: 0x195FC68 Offset: 0x195FC68 VA: 0x195FC68 Slot: 72
	public GameObject get_RootObject() { }

	// RVA: 0x195FCC4 Offset: 0x195FCC4 VA: 0x195FCC4 Slot: 75
	public uint get_ItemType() { }

	[CompilerGenerated]
	// RVA: 0x195FD1C Offset: 0x195FD1C VA: 0x195FD1C Slot: 74
	public void set_ShowModel(bool value) { }

	[CompilerGenerated]
	// RVA: 0x195FD24 Offset: 0x195FD24 VA: 0x195FD24 Slot: 73
	public bool get_ShowModel() { }

	// RVA: 0x195FD2C Offset: 0x195FD2C VA: 0x195FD2C
	public static ResourceID GetResourceID() { }

	// RVA: 0x195FDD0 Offset: 0x195FDD0 VA: 0x195FDD0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x19600F4 Offset: 0x19600F4 VA: 0x19600F4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1960270 Offset: 0x1960270 VA: 0x1960270 Slot: 80
	public void PlayShowAnimation(int index) { }

	// RVA: 0x19603F4 Offset: 0x19603F4 VA: 0x19603F4 Slot: 79
	public void SetData(List<ClientActivityDesc> list, int index) { }

	// RVA: 0x1961910 Offset: 0x1961910 VA: 0x1961910 Slot: 81
	public void Reload() { }

	// RVA: 0x1961168 Offset: 0x1961168 VA: 0x1961168
	public void RefreshItemState() { }

	// RVA: 0x1960C88 Offset: 0x1960C88 VA: 0x1960C88
	private void CreateAwardItems(List<AwardDesc> awards) { }

	// RVA: 0x1961970 Offset: 0x1961970 VA: 0x1961970 Slot: 77
	public void ResetUI() { }

	// RVA: 0x1961CD0 Offset: 0x1961CD0 VA: 0x1961CD0 Slot: 86
	protected virtual void OnOperate() { }

	// RVA: 0x19622C0 Offset: 0x19622C0 VA: 0x19622C0 Slot: 84
	public void SetScrollView(UIScrollView scrollView) { }

	// RVA: 0x1962334 Offset: 0x1962334 VA: 0x1962334
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x196252C Offset: 0x196252C VA: 0x196252C
	private void <PlayShowAnimation>b__22_0() { }

	// RVA: 0x1962558 Offset: 0x1962558 VA: 0x1962558
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1962560 Offset: 0x1962560 VA: 0x1962560
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 15364
{

	// Fields
	public AwardDesc award; // 0x10

	// Methods

	// RVA: 0x1961968 Offset: 0x1961968 VA: 0x1961968
	public void .ctor() { }

	// RVA: 0x1962568 Offset: 0x1962568 VA: 0x1962568
	internal void <CreateAwardItems>b__0() { }
}
