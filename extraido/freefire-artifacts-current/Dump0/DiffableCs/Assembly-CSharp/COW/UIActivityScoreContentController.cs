// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIActivityScoreContentController : UIActivityContentController, IUIModelDataChangeObserver // TypeDefIndex: 15408
{

	// Fields
	private const int TOTALWIDTH = 560;
	private const int FIRSTOFFSET = 55;
	private ActivityGroupDesc m_GroupDesc; // 0xB0
	private List<UIActivityAccumulateItemController> m_ProgressItemControllers; // 0xB8
	private UIActivityScoreContentView m_View; // 0xC0
	private UIModelActivity m_Model; // 0xC8
	private uint m_MaxAccumulate; // 0xD0
	private List<ClientActivityDesc> m_ScoreList; // 0xD8
	private List<ClientActivityDesc> m_NormalList; // 0xE0
	private List<IUIScoreActivityTask> m_ItemDescUIs; // 0xE8
	public Dictionary<uint, List<ClientActivityDesc>> m_ActivityDesDict; // 0xF0
	private bool m_ShowModel; // 0xF8
	private bool m_OnRequestScore; // 0xF9
	private bool m_HasComplete; // 0xFA
	private uint m_ReqestCD; // 0xFC

	// Methods

	// RVA: 0x1988400 Offset: 0x1988400 VA: 0x1988400
	public static ResourceID GetResourceID() { }

	// RVA: 0x19884A4 Offset: 0x19884A4 VA: 0x19884A4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x198873C Offset: 0x198873C VA: 0x198873C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1988898 Offset: 0x1988898 VA: 0x1988898 Slot: 64
	public override void SetData(object data) { }

	// RVA: 0x198A438 Offset: 0x198A438 VA: 0x198A438
	private void SetDailyLabel() { }

	// RVA: 0x198A53C Offset: 0x198A53C VA: 0x198A53C
	private void FlyEffect(object[] param) { }

	// RVA: 0x19893E0 Offset: 0x19893E0 VA: 0x19893E0
	private void CreateEventDescList(List<ClientActivityDesc> activityDescs) { }

	// RVA: 0x198B264 Offset: 0x198B264 VA: 0x198B264
	private IUIScoreActivityTask CreateEventDesc(List<ClientActivityDesc> list, int index) { }

	// RVA: 0x198B730 Offset: 0x198B730 VA: 0x198B730
	private int CompareRowKey(uint a, uint b) { }

	// RVA: 0x198B840 Offset: 0x198B840 VA: 0x198B840 Slot: 69
	public override void OnVisibilityChange(bool isVisible, bool needRefresh) { }

	// RVA: 0x198B8C8 Offset: 0x198B8C8 VA: 0x198B8C8
	private void PlayItemAnimation() { }

	// RVA: 0x198B60C Offset: 0x198B60C VA: 0x198B60C
	private bool IsMulitTaskItem(List<ClientActivityDesc> list) { }

	// RVA: 0x198BA34 Offset: 0x198BA34 VA: 0x198BA34
	private bool IsSameAward(List<AwardDesc> awards1, List<AwardDesc> awards2) { }

	// RVA: 0x198B03C Offset: 0x198B03C VA: 0x198B03C
	private EActivity.State GetActivityInfo(List<ClientActivityDesc> list) { }

	// RVA: 0x198BBA4 Offset: 0x198BBA4 VA: 0x198BBA4
	private int SortByCondtionValue(ClientActivityDesc a, ClientActivityDesc b) { }

	// RVA: 0x1989EC8 Offset: 0x1989EC8 VA: 0x1989EC8
	public void RefreshActivityInfo() { }

	// RVA: 0x198BC28 Offset: 0x198BC28 VA: 0x198BC28
	private void RefreshOperateState() { }

	// RVA: 0x198C018 Offset: 0x198C018 VA: 0x198C018
	private void OperationBtnClick() { }

	// RVA: 0x198C41C Offset: 0x198C41C VA: 0x198C41C
	private void RequestReward() { }

	// RVA: 0x198C08C Offset: 0x198C08C VA: 0x198C08C
	private bool RequestScoreItem() { }

	// RVA: 0x198C6C0 Offset: 0x198C6C0 VA: 0x198C6C0 Slot: 71
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x198C748 Offset: 0x198C748 VA: 0x198C748 Slot: 70
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x198C818 Offset: 0x198C818 VA: 0x198C818
	public void .ctor() { }

	// RVA: 0x198C9C4 Offset: 0x198C9C4 VA: 0x198C9C4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x198C9CC Offset: 0x198C9CC VA: 0x198C9CC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x198C9D4 Offset: 0x198C9D4 VA: 0x198C9D4
	public void <>iFixBaseProxy_SetData(object P0) { }

	// RVA: 0x198C9DC Offset: 0x198C9DC VA: 0x198C9DC
	public void <>iFixBaseProxy_OnVisibilityChange(bool P0, bool P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TaskItemType // TypeDefIndex: 15407
{

	// Fields
	public int value__; // 0x0
	public const UIActivityScoreContentController.TaskItemType Normal = 0;
	public const UIActivityScoreContentController.TaskItemType MulitTask = 1;
}
