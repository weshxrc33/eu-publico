// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIActivityMulitTaskItemTemplateController : UIActivityOperationCdnController, IUIActivityTask // TypeDefIndex: 15373
{

	// Fields
	[CompilerGenerated]
	private uint <TemplateGroupId>k__BackingField; // 0xAC
	private List<ClientActivityDesc> m_DescList; // 0xB0
	private UIActivityMulitTaskItemTemplateView m_View; // 0xB8
	private UIModelActivity m_Model; // 0xC0
	private List<UIStandardItemMiniController> m_ItemList; // 0xC8
	private EActivity.State m_State; // 0xD0
	private UIModelActivity.ActivityOperateStatus m_OperateStatus; // 0xD4
	private uint DelayCallID; // 0xD8
	private uint m_CountdownTickId; // 0xDC
	private UIActivityOperationCdnController.OperationCdnGo m_Op; // 0xE0
	private UIActivityOperationCdnController.OperationCdnGo m_Op1; // 0x158
	private UIActivityOperationCdnController.OperationCdnGo m_Op2; // 0x1D0
	[CompilerGenerated]
	private bool <ShowModel>k__BackingField; // 0x248

	// Properties
	public uint TemplateGroupId { get; set; }
	public GameObject RootObject { get; }
	public uint ItemType { get; }
	public bool ShowModel { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1969578 Offset: 0x1969578 VA: 0x1969578
	public uint get_TemplateGroupId() { }

	[CompilerGenerated]
	// RVA: 0x1969580 Offset: 0x1969580 VA: 0x1969580
	public void set_TemplateGroupId(uint value) { }

	// RVA: 0x1969588 Offset: 0x1969588 VA: 0x1969588 Slot: 69
	public EActivity.State GetState() { }

	// RVA: 0x19695E0 Offset: 0x19695E0 VA: 0x19695E0 Slot: 60
	public uint GetRewardActivityId() { }

	// RVA: 0x19697B4 Offset: 0x19697B4 VA: 0x19697B4 Slot: 56
	public GameObject get_RootObject() { }

	// RVA: 0x1969810 Offset: 0x1969810 VA: 0x1969810 Slot: 59
	public uint get_ItemType() { }

	[CompilerGenerated]
	// RVA: 0x1969868 Offset: 0x1969868 VA: 0x1969868 Slot: 58
	public void set_ShowModel(bool value) { }

	[CompilerGenerated]
	// RVA: 0x1969870 Offset: 0x1969870 VA: 0x1969870 Slot: 57
	public bool get_ShowModel() { }

	// RVA: 0x1969878 Offset: 0x1969878 VA: 0x1969878
	public static ResourceID GetResourceID() { }

	// RVA: 0x1969924 Offset: 0x1969924 VA: 0x1969924 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1969C5C Offset: 0x1969C5C VA: 0x1969C5C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1969F14 Offset: 0x1969F14 VA: 0x1969F14 Slot: 64
	public void PlayShowAnimation(int index) { }

	// RVA: 0x196A098 Offset: 0x196A098 VA: 0x196A098 Slot: 63
	public void SetData(List<ClientActivityDesc> list, int index) { }

	// RVA: 0x196A8B8 Offset: 0x196A8B8 VA: 0x196A8B8
	private void BuildOperationCdnGos() { }

	// RVA: 0x196ABBC Offset: 0x196ABBC VA: 0x196ABBC
	private void ApplyContainerCdnSkin() { }

	// RVA: 0x196B9B8 Offset: 0x196B9B8 VA: 0x196B9B8 Slot: 65
	public void Reload() { }

	// RVA: 0x196ADF4 Offset: 0x196ADF4 VA: 0x196ADF4
	public void RefreshItemState() { }

	// RVA: 0x196BB74 Offset: 0x196BB74 VA: 0x196BB74 Slot: 61
	public void ResetUI() { }

	// RVA: 0x196BD24 Offset: 0x196BD24 VA: 0x196BD24
	protected void OnOperate1() { }

	// RVA: 0x196BE10 Offset: 0x196BE10 VA: 0x196BE10
	protected void OnOperate2() { }

	// RVA: 0x196BEFC Offset: 0x196BEFC VA: 0x196BEFC
	protected void OnOperate() { }

	// RVA: 0x196C0FC Offset: 0x196C0FC VA: 0x196C0FC Slot: 68
	public void SetScrollView(UIScrollView scrollView) { }

	// RVA: 0x196BA10 Offset: 0x196BA10 VA: 0x196BA10
	private void StartCountdownTick(ulong startTime) { }

	// RVA: 0x1969E60 Offset: 0x1969E60 VA: 0x1969E60
	private void StopCountdownTick() { }

	// RVA: 0x196C178 Offset: 0x196C178 VA: 0x196C178
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x196C260 Offset: 0x196C260 VA: 0x196C260
	private void <PlayShowAnimation>b__28_0() { }

	// RVA: 0x196C28C Offset: 0x196C28C VA: 0x196C28C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x196C294 Offset: 0x196C294 VA: 0x196C294
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass29_0 // TypeDefIndex: 15371
{

	// Fields
	public AwardDesc awardDesc; // 0x10

	// Methods

	// RVA: 0x196A8B0 Offset: 0x196A8B0 VA: 0x196A8B0
	public void .ctor() { }

	// RVA: 0x196C29C Offset: 0x196C29C VA: 0x196C29C
	internal void <SetData>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass39_0 // TypeDefIndex: 15372
{

	// Fields
	public ulong startTime; // 0x10
	public UIActivityMulitTaskItemTemplateController <>4__this; // 0x18

	// Methods

	// RVA: 0x196C170 Offset: 0x196C170 VA: 0x196C170
	public void .ctor() { }

	// RVA: 0x196C3AC Offset: 0x196C3AC VA: 0x196C3AC
	internal void <StartCountdownTick>b__0() { }
}
