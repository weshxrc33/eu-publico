// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIActivityProgressTaskItemTemplateController : UIActivityOperationCdnController, IUIScoreActivityTask, IUIActivityTask // TypeDefIndex: 15405
{

	// Fields
	[CompilerGenerated]
	private uint <TemplateGroupId>k__BackingField; // 0xAC
	private ClientActivityDesc m_Desc; // 0xB0
	private UIActivityProgressTaskItemTemplateView m_View; // 0xB8
	private UIModelActivity m_Model; // 0xC0
	private UIModelActivity.ActivityOperateStatus m_OperateStatus; // 0xC8
	private UIStandardItemMiniController m_ScoreItem; // 0xD0
	private EActivity.State m_State; // 0xD8
	private uint DelayCallID; // 0xDC
	private uint m_CountdownTickId; // 0xE0
	private bool m_Complete; // 0xE4
	private UIActivityOperationCdnController.OperationCdnGo m_Op; // 0xE8
	[CompilerGenerated]
	private bool <ShowModel>k__BackingField; // 0x160

	// Properties
	public uint TemplateGroupId { get; set; }
	public GameObject RootObject { get; }
	public uint ItemType { get; }
	public bool ShowModel { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x19860CC Offset: 0x19860CC VA: 0x19860CC
	public uint get_TemplateGroupId() { }

	[CompilerGenerated]
	// RVA: 0x19860D4 Offset: 0x19860D4 VA: 0x19860D4
	public void set_TemplateGroupId(uint value) { }

	// RVA: 0x19860DC Offset: 0x19860DC VA: 0x19860DC Slot: 70
	public EActivity.State GetState() { }

	// RVA: 0x1986134 Offset: 0x1986134 VA: 0x1986134 Slot: 57
	public GameObject get_RootObject() { }

	// RVA: 0x1986190 Offset: 0x1986190 VA: 0x1986190 Slot: 61
	public uint GetRewardActivityId() { }

	// RVA: 0x1986200 Offset: 0x1986200 VA: 0x1986200 Slot: 60
	public uint get_ItemType() { }

	[CompilerGenerated]
	// RVA: 0x1986254 Offset: 0x1986254 VA: 0x1986254 Slot: 59
	public void set_ShowModel(bool value) { }

	[CompilerGenerated]
	// RVA: 0x198625C Offset: 0x198625C VA: 0x198625C Slot: 58
	public bool get_ShowModel() { }

	// RVA: 0x1986264 Offset: 0x1986264 VA: 0x1986264
	public static ResourceID GetResourceID() { }

	// RVA: 0x1986310 Offset: 0x1986310 VA: 0x1986310 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1986590 Offset: 0x1986590 VA: 0x1986590 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x19867C8 Offset: 0x19867C8 VA: 0x19867C8 Slot: 65
	public void PlayShowAnimation(int index) { }

	// RVA: 0x198694C Offset: 0x198694C VA: 0x198694C Slot: 64
	public void SetData(List<ClientActivityDesc> list, int index) { }

	[IDTag(0)]
	// RVA: 0x1986C9C Offset: 0x1986C9C VA: 0x1986C9C Slot: 66
	public void Reload() { }

	// RVA: 0x1980830 Offset: 0x1980830 VA: 0x1980830
	public Vector3 GetRewardPostion() { }

	// RVA: 0x19807AC Offset: 0x19807AC VA: 0x19807AC
	public bool IsRewardClaimed(List<ActivityMultiCdtValueInfo> claimedStages) { }

	// RVA: 0x1986A34 Offset: 0x1986A34 VA: 0x1986A34
	public void SetViewData(ClientActivityDesc desc) { }

	// RVA: 0x198745C Offset: 0x198745C VA: 0x198745C
	private void BuildOperationCdnGo() { }

	// RVA: 0x198762C Offset: 0x198762C VA: 0x198762C
	private void ApplyMissionBgCdn() { }

	// RVA: 0x1986CF4 Offset: 0x1986CF4 VA: 0x1986CF4
	public void RefreshItemState() { }

	// RVA: 0x19879C8 Offset: 0x19879C8 VA: 0x19879C8 Slot: 62
	public void ResetUI() { }

	// RVA: 0x1987A1C Offset: 0x1987A1C VA: 0x1987A1C Slot: 71
	protected virtual void OnOperate() { }

	// RVA: 0x1987B00 Offset: 0x1987B00 VA: 0x1987B00 Slot: 69
	public void SetScrollView(UIScrollView scrollView) { }

	[IDTag(1)]
	// RVA: 0x1987B74 Offset: 0x1987B74 VA: 0x1987B74 Slot: 56
	public void Reload(bool complete) { }

	// RVA: 0x1987864 Offset: 0x1987864 VA: 0x1987864
	private void StartCountdownTick(ulong startTime) { }

	// RVA: 0x1986714 Offset: 0x1986714 VA: 0x1986714
	private void StopCountdownTick() { }

	// RVA: 0x1987C14 Offset: 0x1987C14 VA: 0x1987C14
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1987C1C Offset: 0x1987C1C VA: 0x1987C1C
	private void <PlayShowAnimation>b__27_0() { }

	// RVA: 0x1987C48 Offset: 0x1987C48 VA: 0x1987C48
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1987C50 Offset: 0x1987C50 VA: 0x1987C50
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_0 // TypeDefIndex: 15404
{

	// Fields
	public ulong startTime; // 0x10
	public UIActivityProgressTaskItemTemplateController <>4__this; // 0x18

	// Methods

	// RVA: 0x1987C0C Offset: 0x1987C0C VA: 0x1987C0C
	public void .ctor() { }

	// RVA: 0x1987C58 Offset: 0x1987C58 VA: 0x1987C58
	internal void <StartCountdownTick>b__0() { }
}
