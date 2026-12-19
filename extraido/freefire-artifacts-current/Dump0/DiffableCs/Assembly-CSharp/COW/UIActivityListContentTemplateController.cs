// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIActivityListContentTemplateController : UIActivityContentController, IUIModelDataChangeObserver // TypeDefIndex: 15359
{

	// Fields
	protected UIActivityListContentTemplateView m_View; // 0xB0
	private UIModelActivity m_ModelActivity; // 0xB8
	private bool m_ShowModel; // 0xC0
	private uint m_GroupID; // 0xC4
	protected List<IUIActivityTask> m_ItemDescUIs; // 0xC8
	public Dictionary<uint, List<ClientActivityDesc>> m_ActivityDesDict; // 0xD0
	private List<ClientActivityDesc> m_ActivityDescList; // 0xD8
	private Dictionary<uint, List<IUIActivityTask>> m_TaskItemPool; // 0xE0
	private ActivityGroupDesc m_Descs; // 0xE8

	// Methods

	// RVA: 0x1958920 Offset: 0x1958920 VA: 0x1958920
	public static ResourceID GetResourceID() { }

	// RVA: 0x19589CC Offset: 0x19589CC VA: 0x19589CC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1958C64 Offset: 0x1958C64 VA: 0x1958C64 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1958D80 Offset: 0x1958D80 VA: 0x1958D80
	private void ReturnUIActivityExchangeItemControllerToPool(uint type, IUIActivityTask exchangeItem) { }

	// RVA: 0x1959068 Offset: 0x1959068 VA: 0x1959068
	public void ResetUI() { }

	// RVA: 0x1959348 Offset: 0x1959348 VA: 0x1959348 Slot: 64
	public override void SetData(object data) { }

	// RVA: 0x1959954 Offset: 0x1959954 VA: 0x1959954
	private void ApplyCdnSkin() { }

	// RVA: 0x195A5D0 Offset: 0x195A5D0 VA: 0x195A5D0
	private static void SetCdnWithFallback(GameObject fallback, UINetworkTexture target, string url) { }

	// RVA: 0x195A738 Offset: 0x195A738 VA: 0x195A738
	private static void SetCdn(UINetworkTexture target, string url) { }

	// RVA: 0x19599E4 Offset: 0x19599E4 VA: 0x19599E4
	private void CreateEventDescList(List<ClientActivityDesc> activityDescs) { }

	// RVA: 0x195AC0C Offset: 0x195AC0C VA: 0x195AC0C Slot: 72
	protected virtual void RefreshOperateState() { }

	// RVA: 0x195AED0 Offset: 0x195AED0 VA: 0x195AED0
	private void OperationBtnClick() { }

	// RVA: 0x195B2AC Offset: 0x195B2AC VA: 0x195B2AC
	private int CompareRowKey(uint a, uint b) { }

	// RVA: 0x195A88C Offset: 0x195A88C VA: 0x195A88C
	private IUIActivityTask CreateEventDesc(List<ClientActivityDesc> list, int index) { }

	// RVA: 0x195BC90 Offset: 0x195BC90 VA: 0x195BC90 Slot: 69
	public override void OnVisibilityChange(bool isVisible, bool needRefresh) { }

	// RVA: 0x195BD18 Offset: 0x195BD18 VA: 0x195BD18
	private void PlayItemAnimation() { }

	// RVA: 0x195B3BC Offset: 0x195B3BC VA: 0x195B3BC
	private bool IsMulitTaskItem(List<ClientActivityDesc> list) { }

	// RVA: 0x195BE84 Offset: 0x195BE84 VA: 0x195BE84
	private bool IsSameAward(List<AwardDesc> awards1, List<AwardDesc> awards2) { }

	// RVA: 0x195B4E0 Offset: 0x195B4E0 VA: 0x195B4E0
	private bool IsMulitAwardItem(List<ClientActivityDesc> list) { }

	// RVA: 0x195B660 Offset: 0x195B660 VA: 0x195B660
	private IUIActivityTask GetUIActivityExchangeItemControllerFromPool(uint type, Transform parentTransform) { }

	// RVA: 0x195BFF4 Offset: 0x195BFF4 VA: 0x195BFF4 Slot: 73
	protected virtual IUIActivityTask SetNormalTaskType(Transform parentTransform) { }

	// RVA: 0x195BA0C Offset: 0x195BA0C VA: 0x195BA0C
	private void SetTemplateGroupId(IUIActivityTask item, uint groupId) { }

	// RVA: 0x195C0CC Offset: 0x195C0CC VA: 0x195C0CC Slot: 65
	public override void Reload() { }

	// RVA: 0x195C2FC Offset: 0x195C2FC VA: 0x195C2FC Slot: 74
	public virtual void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x195C3F4 Offset: 0x195C3F4 VA: 0x195C3F4 Slot: 75
	public virtual uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x195C4A8 Offset: 0x195C4A8 VA: 0x195C4A8
	public void .ctor() { }

	// RVA: 0x195C630 Offset: 0x195C630 VA: 0x195C630
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x195C638 Offset: 0x195C638 VA: 0x195C638
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x195C640 Offset: 0x195C640 VA: 0x195C640
	public void <>iFixBaseProxy_SetData(object P0) { }

	// RVA: 0x195C648 Offset: 0x195C648 VA: 0x195C648
	public void <>iFixBaseProxy_OnVisibilityChange(bool P0, bool P1) { }

	// RVA: 0x195C650 Offset: 0x195C650 VA: 0x195C650
	public void <>iFixBaseProxy_Reload() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TaskItemType // TypeDefIndex: 15358
{

	// Fields
	public int value__; // 0x0
	public const UIActivityListContentTemplateController.TaskItemType Normal = 0;
	public const UIActivityListContentTemplateController.TaskItemType MulitTask = 1;
	public const UIActivityListContentTemplateController.TaskItemType MulitAwards = 2;
}
