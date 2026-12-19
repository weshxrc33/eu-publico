// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIActivityProgressContentTemplateController : UIActivityContentController, IUIModelDataChangeObserver // TypeDefIndex: 15400
{

	// Fields
	private const int TOTALWIDTH = 560;
	private const int FIRSTOFFSET = 55;
	private ActivityGroupDesc m_GroupDesc; // 0xB0
	private List<UIActivityProgressNodeItemTemplateController> m_ProgressItemControllers; // 0xB8
	private UIActivityProgressContentTemplateView m_View; // 0xC0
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

	// RVA: 0x197CFF4 Offset: 0x197CFF4 VA: 0x197CFF4
	public static ResourceID GetResourceID() { }

	// RVA: 0x197D0A0 Offset: 0x197D0A0 VA: 0x197D0A0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x197D338 Offset: 0x197D338 VA: 0x197D338 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x197D494 Offset: 0x197D494 VA: 0x197D494 Slot: 64
	public override void SetData(object data) { }

	// RVA: 0x197F7C8 Offset: 0x197F7C8 VA: 0x197F7C8
	private void ApplyCdnSkin() { }

	// RVA: 0x197F8A8 Offset: 0x197F8A8 VA: 0x197F8A8
	private static void SetCdnWithFallback(GameObject fallback, UINetworkTexture target, string url) { }

	// RVA: 0x197FA10 Offset: 0x197FA10 VA: 0x197FA10
	private static void SetCdn(UINetworkTexture target, string url) { }

	// RVA: 0x197FB64 Offset: 0x197FB64 VA: 0x197FB64
	private void SetDailyLabel() { }

	// RVA: 0x197FC68 Offset: 0x197FC68 VA: 0x197FC68
	private void FlyEffect(object[] param) { }

	// RVA: 0x197E748 Offset: 0x197E748 VA: 0x197E748
	private void CreateEventDescList(List<ClientActivityDesc> activityDescs) { }

	// RVA: 0x1980CC0 Offset: 0x1980CC0 VA: 0x1980CC0
	private IUIScoreActivityTask CreateEventDesc(List<ClientActivityDesc> list, int index) { }

	// RVA: 0x198119C Offset: 0x198119C VA: 0x198119C
	private int CompareRowKey(uint a, uint b) { }

	// RVA: 0x19812AC Offset: 0x19812AC VA: 0x19812AC Slot: 69
	public override void OnVisibilityChange(bool isVisible, bool needRefresh) { }

	// RVA: 0x1981334 Offset: 0x1981334 VA: 0x1981334
	private void PlayItemAnimation() { }

	// RVA: 0x1981078 Offset: 0x1981078 VA: 0x1981078
	private bool IsMulitTaskItem(List<ClientActivityDesc> list) { }

	// RVA: 0x19814A0 Offset: 0x19814A0 VA: 0x19814A0
	private bool IsSameAward(List<AwardDesc> awards1, List<AwardDesc> awards2) { }

	// RVA: 0x1980A98 Offset: 0x1980A98 VA: 0x1980A98
	private EActivity.State GetActivityInfo(List<ClientActivityDesc> list) { }

	// RVA: 0x1981610 Offset: 0x1981610 VA: 0x1981610
	private int SortByCondtionValue(ClientActivityDesc a, ClientActivityDesc b) { }

	// RVA: 0x197F230 Offset: 0x197F230 VA: 0x197F230
	public void RefreshActivityInfo() { }

	// RVA: 0x1981F38 Offset: 0x1981F38 VA: 0x1981F38
	private void RefreshOperateState() { }

	// RVA: 0x1982384 Offset: 0x1982384 VA: 0x1982384
	private void OperationBtnClick() { }

	// RVA: 0x1982788 Offset: 0x1982788 VA: 0x1982788
	private void RequestReward() { }

	// RVA: 0x19823F8 Offset: 0x19823F8 VA: 0x19823F8
	private bool RequestScoreItem() { }

	// RVA: 0x1982A1C Offset: 0x1982A1C VA: 0x1982A1C Slot: 71
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1982AA4 Offset: 0x1982AA4 VA: 0x1982AA4 Slot: 70
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1982B74 Offset: 0x1982B74 VA: 0x1982B74
	public void .ctor() { }

	// RVA: 0x1982D20 Offset: 0x1982D20 VA: 0x1982D20
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1982D28 Offset: 0x1982D28 VA: 0x1982D28
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1982D30 Offset: 0x1982D30 VA: 0x1982D30
	public void <>iFixBaseProxy_SetData(object P0) { }

	// RVA: 0x1982D38 Offset: 0x1982D38 VA: 0x1982D38
	public void <>iFixBaseProxy_OnVisibilityChange(bool P0, bool P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TaskItemType // TypeDefIndex: 15399
{

	// Fields
	public int value__; // 0x0
	public const UIActivityProgressContentTemplateController.TaskItemType Normal = 0;
	public const UIActivityProgressContentTemplateController.TaskItemType MulitTask = 1;
}
