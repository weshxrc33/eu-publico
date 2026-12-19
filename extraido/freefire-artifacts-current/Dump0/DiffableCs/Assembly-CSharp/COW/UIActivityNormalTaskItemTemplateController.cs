// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIActivityNormalTaskItemTemplateController : UIActivityOperationCdnController, IUIActivityTask // TypeDefIndex: 15383
{

	// Fields
	[CompilerGenerated]
	private uint <TemplateGroupId>k__BackingField; // 0xAC
	protected ClientActivityDesc m_Desc; // 0xB0
	private UIActivityNormalTaskItemTemplateView m_View; // 0xB8
	protected UIModelActivity m_Model; // 0xC0
	private List<UIStandardItemMiniController> m_ItemList; // 0xC8
	protected UIModelActivity.ActivityOperateStatus m_OperateStatus; // 0xD0
	private EActivity.State m_State; // 0xD4
	private uint DelayCallID; // 0xD8
	private uint m_CountdownTickId; // 0xDC
	private UIActivityOperationCdnController.OperationCdnGo m_Op; // 0xE0
	[CompilerGenerated]
	private bool <ShowModel>k__BackingField; // 0x158

	// Properties
	public uint TemplateGroupId { get; set; }
	public GameObject RootObject { get; }
	public uint ItemType { get; }
	public bool ShowModel { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1971FDC Offset: 0x1971FDC VA: 0x1971FDC
	public uint get_TemplateGroupId() { }

	[CompilerGenerated]
	// RVA: 0x1971FE4 Offset: 0x1971FE4 VA: 0x1971FE4
	public void set_TemplateGroupId(uint value) { }

	// RVA: 0x1971FEC Offset: 0x1971FEC VA: 0x1971FEC Slot: 69
	public EActivity.State GetState() { }

	// RVA: 0x1972044 Offset: 0x1972044 VA: 0x1972044 Slot: 56
	public GameObject get_RootObject() { }

	// RVA: 0x19720A0 Offset: 0x19720A0 VA: 0x19720A0 Slot: 60
	public uint GetRewardActivityId() { }

	// RVA: 0x1972110 Offset: 0x1972110 VA: 0x1972110 Slot: 59
	public uint get_ItemType() { }

	[CompilerGenerated]
	// RVA: 0x1972164 Offset: 0x1972164 VA: 0x1972164 Slot: 58
	public void set_ShowModel(bool value) { }

	[CompilerGenerated]
	// RVA: 0x197216C Offset: 0x197216C VA: 0x197216C Slot: 57
	public bool get_ShowModel() { }

	// RVA: 0x1972174 Offset: 0x1972174 VA: 0x1972174
	public static ResourceID GetResourceID() { }

	// RVA: 0x1972220 Offset: 0x1972220 VA: 0x1972220 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x19724A0 Offset: 0x19724A0 VA: 0x19724A0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x19726D8 Offset: 0x19726D8 VA: 0x19726D8 Slot: 64
	public void PlayShowAnimation(int index) { }

	// RVA: 0x197285C Offset: 0x197285C VA: 0x197285C Slot: 63
	public void SetData(List<ClientActivityDesc> list, int index) { }

	// RVA: 0x1973228 Offset: 0x1973228 VA: 0x1973228 Slot: 65
	public void Reload() { }

	// RVA: 0x1972944 Offset: 0x1972944 VA: 0x1972944
	public void SetViewData(ClientActivityDesc desc) { }

	// RVA: 0x1973C18 Offset: 0x1973C18 VA: 0x1973C18
	private void ApplyMissionBgCdn() { }

	// RVA: 0x1973A54 Offset: 0x1973A54 VA: 0x1973A54
	private void BuildOperationCdnGo() { }

	// RVA: 0x1973280 Offset: 0x1973280 VA: 0x1973280
	public void RefreshItemState() { }

	// RVA: 0x1973FB4 Offset: 0x1973FB4 VA: 0x1973FB4 Slot: 70
	public virtual void GetOperateStatus() { }

	// RVA: 0x1974020 Offset: 0x1974020 VA: 0x1974020 Slot: 61
	public void ResetUI() { }

	// RVA: 0x19741D0 Offset: 0x19741D0 VA: 0x19741D0 Slot: 71
	protected virtual void OnOperate() { }

	// RVA: 0x19742AC Offset: 0x19742AC VA: 0x19742AC Slot: 68
	public void SetScrollView(UIScrollView scrollView) { }

	// RVA: 0x1973E50 Offset: 0x1973E50 VA: 0x1973E50
	private void StartCountdownTick(ulong startTime) { }

	// RVA: 0x1972624 Offset: 0x1972624 VA: 0x1972624
	private void StopCountdownTick() { }

	// RVA: 0x1974328 Offset: 0x1974328 VA: 0x1974328
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1974410 Offset: 0x1974410 VA: 0x1974410
	private void <PlayShowAnimation>b__26_0() { }

	// RVA: 0x197443C Offset: 0x197443C VA: 0x197443C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1974444 Offset: 0x1974444 VA: 0x1974444
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass29_0 // TypeDefIndex: 15381
{

	// Fields
	public AwardDesc awardDesc; // 0x10

	// Methods

	// RVA: 0x1973A4C Offset: 0x1973A4C VA: 0x1973A4C
	public void .ctor() { }

	// RVA: 0x197444C Offset: 0x197444C VA: 0x197444C
	internal void <SetViewData>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass37_0 // TypeDefIndex: 15382
{

	// Fields
	public ulong startTime; // 0x10
	public UIActivityNormalTaskItemTemplateController <>4__this; // 0x18

	// Methods

	// RVA: 0x1974320 Offset: 0x1974320 VA: 0x1974320
	public void .ctor() { }

	// RVA: 0x197455C Offset: 0x197455C VA: 0x197455C
	internal void <StartCountdownTick>b__0() { }
}
