// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIActivityNormalTaskItemController : UIActivityOperationController, IUIActivityTask // TypeDefIndex: 15380
{

	// Fields
	protected ClientActivityDesc m_Desc; // 0xE0
	private UIActivityNormalTaskItemView m_View; // 0xE8
	protected UIModelActivity m_Model; // 0xF0
	private List<UIStandardItemMiniController> m_ItemList; // 0xF8
	protected UIModelActivity.ActivityOperateStatus m_OperateStatus; // 0x100
	private EActivity.State m_State; // 0x104
	private uint DelayCallID; // 0x108
	[CompilerGenerated]
	private bool <ShowModel>k__BackingField; // 0x10C

	// Properties
	public GameObject RootObject { get; }
	public uint ItemType { get; }
	public bool ShowModel { get; set; }

	// Methods

	// RVA: 0x1970208 Offset: 0x1970208 VA: 0x1970208 Slot: 85
	public EActivity.State GetState() { }

	// RVA: 0x1970260 Offset: 0x1970260 VA: 0x1970260 Slot: 72
	public GameObject get_RootObject() { }

	// RVA: 0x19702BC Offset: 0x19702BC VA: 0x19702BC Slot: 76
	public uint GetRewardActivityId() { }

	// RVA: 0x197032C Offset: 0x197032C VA: 0x197032C Slot: 75
	public uint get_ItemType() { }

	[CompilerGenerated]
	// RVA: 0x1970380 Offset: 0x1970380 VA: 0x1970380 Slot: 74
	public void set_ShowModel(bool value) { }

	[CompilerGenerated]
	// RVA: 0x1970388 Offset: 0x1970388 VA: 0x1970388 Slot: 73
	public bool get_ShowModel() { }

	// RVA: 0x1970390 Offset: 0x1970390 VA: 0x1970390
	public static ResourceID GetResourceID() { }

	// RVA: 0x1970434 Offset: 0x1970434 VA: 0x1970434 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1970758 Offset: 0x1970758 VA: 0x1970758 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x19708D4 Offset: 0x19708D4 VA: 0x19708D4 Slot: 80
	public void PlayShowAnimation(int index) { }

	// RVA: 0x1970A58 Offset: 0x1970A58 VA: 0x1970A58 Slot: 79
	public void SetData(List<ClientActivityDesc> list, int index) { }

	// RVA: 0x1971414 Offset: 0x1971414 VA: 0x1971414 Slot: 81
	public void Reload() { }

	// RVA: 0x1970B40 Offset: 0x1970B40 VA: 0x1970B40
	public void SetViewData(ClientActivityDesc desc) { }

	// RVA: 0x197146C Offset: 0x197146C VA: 0x197146C
	public void RefreshItemState() { }

	// RVA: 0x1971A3C Offset: 0x1971A3C VA: 0x1971A3C Slot: 86
	public virtual void GetOperateStatus() { }

	// RVA: 0x1971AA8 Offset: 0x1971AA8 VA: 0x1971AA8 Slot: 77
	public void ResetUI() { }

	// RVA: 0x1971C58 Offset: 0x1971C58 VA: 0x1971C58 Slot: 87
	protected virtual void OnOperate() { }

	// RVA: 0x1971D34 Offset: 0x1971D34 VA: 0x1971D34 Slot: 84
	public void SetScrollView(UIScrollView scrollView) { }

	// RVA: 0x1971DA8 Offset: 0x1971DA8 VA: 0x1971DA8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1971E90 Offset: 0x1971E90 VA: 0x1971E90
	private void <PlayShowAnimation>b__20_0() { }

	// RVA: 0x1971EBC Offset: 0x1971EBC VA: 0x1971EBC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1971EC4 Offset: 0x1971EC4 VA: 0x1971EC4
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_0 // TypeDefIndex: 15379
{

	// Fields
	public AwardDesc awardDesc; // 0x10

	// Methods

	// RVA: 0x1971A34 Offset: 0x1971A34 VA: 0x1971A34
	public void .ctor() { }

	// RVA: 0x1971ECC Offset: 0x1971ECC VA: 0x1971ECC
	internal void <SetViewData>b__0() { }
}
