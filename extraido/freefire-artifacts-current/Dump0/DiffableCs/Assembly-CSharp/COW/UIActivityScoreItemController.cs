// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIActivityScoreItemController : UIActivityOperationController, IUIScoreActivityTask, IUIActivityTask // TypeDefIndex: 15409
{

	// Fields
	private ClientActivityDesc m_Desc; // 0xE0
	private UIActivityScoreItemView m_View; // 0xE8
	private UIModelActivity m_Model; // 0xF0
	private UIModelActivity.ActivityOperateStatus m_OperateStatus; // 0xF8
	private UIStandardItemMiniController m_ScoreItem; // 0x100
	private EActivity.State m_State; // 0x108
	private uint DelayCallID; // 0x10C
	private bool m_Complete; // 0x110
	[CompilerGenerated]
	private bool <ShowModel>k__BackingField; // 0x111

	// Properties
	public GameObject RootObject { get; }
	public uint ItemType { get; }
	public bool ShowModel { get; set; }

	// Methods

	// RVA: 0x198C9E4 Offset: 0x198C9E4 VA: 0x198C9E4 Slot: 86
	public EActivity.State GetState() { }

	// RVA: 0x198CA3C Offset: 0x198CA3C VA: 0x198CA3C Slot: 73
	public GameObject get_RootObject() { }

	// RVA: 0x198CA98 Offset: 0x198CA98 VA: 0x198CA98 Slot: 77
	public uint GetRewardActivityId() { }

	// RVA: 0x198CB08 Offset: 0x198CB08 VA: 0x198CB08 Slot: 76
	public uint get_ItemType() { }

	[CompilerGenerated]
	// RVA: 0x198CB5C Offset: 0x198CB5C VA: 0x198CB5C Slot: 75
	public void set_ShowModel(bool value) { }

	[CompilerGenerated]
	// RVA: 0x198CB64 Offset: 0x198CB64 VA: 0x198CB64 Slot: 74
	public bool get_ShowModel() { }

	// RVA: 0x198CB6C Offset: 0x198CB6C VA: 0x198CB6C
	public static ResourceID GetResourceID() { }

	// RVA: 0x198CC10 Offset: 0x198CC10 VA: 0x198CC10 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x198CF34 Offset: 0x198CF34 VA: 0x198CF34 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x198D0B0 Offset: 0x198D0B0 VA: 0x198D0B0 Slot: 81
	public void PlayShowAnimation(int index) { }

	// RVA: 0x198D234 Offset: 0x198D234 VA: 0x198D234 Slot: 80
	public void SetData(List<ClientActivityDesc> list, int index) { }

	[IDTag(0)]
	// RVA: 0x198D570 Offset: 0x198D570 VA: 0x198D570 Slot: 82
	public void Reload() { }

	// RVA: 0x198DACC Offset: 0x198DACC VA: 0x198DACC
	public Vector3 GetRewardPostion() { }

	// RVA: 0x198DBE0 Offset: 0x198DBE0 VA: 0x198DBE0
	public bool IsRewardClaimed(List<ActivityMultiCdtValueInfo> claimedStages) { }

	// RVA: 0x198D31C Offset: 0x198D31C VA: 0x198D31C
	public void SetViewData(ClientActivityDesc desc) { }

	// RVA: 0x198D5C8 Offset: 0x198D5C8 VA: 0x198D5C8
	public void RefreshItemState() { }

	// RVA: 0x198DC64 Offset: 0x198DC64 VA: 0x198DC64 Slot: 78
	public void ResetUI() { }

	// RVA: 0x198DCB8 Offset: 0x198DCB8 VA: 0x198DCB8 Slot: 87
	protected virtual void OnOperate() { }

	// RVA: 0x198DD9C Offset: 0x198DD9C VA: 0x198DD9C Slot: 85
	public void SetScrollView(UIScrollView scrollView) { }

	[IDTag(1)]
	// RVA: 0x198DE10 Offset: 0x198DE10 VA: 0x198DE10 Slot: 72
	public void Reload(bool complete) { }

	// RVA: 0x198DEA8 Offset: 0x198DEA8 VA: 0x198DEA8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x198DEB0 Offset: 0x198DEB0 VA: 0x198DEB0
	private void <PlayShowAnimation>b__21_0() { }

	// RVA: 0x198DEDC Offset: 0x198DEDC VA: 0x198DEDC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x198DEE4 Offset: 0x198DEE4 VA: 0x198DEE4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
