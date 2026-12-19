// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIActivityListContentController : UIActivityContentController, IUIModelDataChangeObserver // TypeDefIndex: 15357
{

	// Fields
	protected UIActivityListContentView m_View; // 0xB0
	private UIModelActivity m_ModelActivity; // 0xB8
	private bool m_ShowModel; // 0xC0
	protected List<IUIActivityTask> m_ItemDescUIs; // 0xC8
	public Dictionary<uint, List<ClientActivityDesc>> m_ActivityDesDict; // 0xD0
	private List<ClientActivityDesc> m_ActivityDescList; // 0xD8
	private Dictionary<uint, List<IUIActivityTask>> m_TaskItemPool; // 0xE0

	// Methods

	// RVA: 0x195542C Offset: 0x195542C VA: 0x195542C
	public static ResourceID GetResourceID() { }

	// RVA: 0x19554D0 Offset: 0x19554D0 VA: 0x19554D0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1955754 Offset: 0x1955754 VA: 0x1955754 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x195585C Offset: 0x195585C VA: 0x195585C
	private void ReturnUIActivityExchangeItemControllerToPool(uint type, IUIActivityTask exchangeItem) { }

	// RVA: 0x1955B5C Offset: 0x1955B5C VA: 0x1955B5C
	public void ResetUI() { }

	// RVA: 0x1955E3C Offset: 0x1955E3C VA: 0x1955E3C Slot: 64
	public override void SetData(object data) { }

	// RVA: 0x19562D8 Offset: 0x19562D8 VA: 0x19562D8
	private void CreateEventDescList(List<ClientActivityDesc> activityDescs) { }

	// RVA: 0x1957190 Offset: 0x1957190 VA: 0x1957190 Slot: 72
	protected virtual void RefreshOperateState() { }

	// RVA: 0x1957454 Offset: 0x1957454 VA: 0x1957454
	private void OperationBtnClick() { }

	// RVA: 0x1957830 Offset: 0x1957830 VA: 0x1957830
	private int CompareRowKey(uint a, uint b) { }

	// RVA: 0x1956E38 Offset: 0x1956E38 VA: 0x1956E38
	private IUIActivityTask CreateEventDesc(List<ClientActivityDesc> list, int index) { }

	// RVA: 0x1957FA8 Offset: 0x1957FA8 VA: 0x1957FA8 Slot: 69
	public override void OnVisibilityChange(bool isVisible, bool needRefresh) { }

	// RVA: 0x1958030 Offset: 0x1958030 VA: 0x1958030
	private void PlayItemAnimation() { }

	// RVA: 0x1957940 Offset: 0x1957940 VA: 0x1957940
	private bool IsMulitTaskItem(List<ClientActivityDesc> list) { }

	// RVA: 0x195819C Offset: 0x195819C VA: 0x195819C
	private bool IsSameAward(List<AwardDesc> awards1, List<AwardDesc> awards2) { }

	// RVA: 0x1957A64 Offset: 0x1957A64 VA: 0x1957A64
	private bool IsMulitAwardItem(List<ClientActivityDesc> list) { }

	// RVA: 0x1957BE4 Offset: 0x1957BE4 VA: 0x1957BE4
	private IUIActivityTask GetUIActivityExchangeItemControllerFromPool(uint type, Transform parentTransform) { }

	// RVA: 0x195830C Offset: 0x195830C VA: 0x195830C Slot: 73
	protected virtual IUIActivityTask SetNormalTaskType(Transform parentTransform) { }

	// RVA: 0x19583E4 Offset: 0x19583E4 VA: 0x19583E4 Slot: 65
	public override void Reload() { }

	// RVA: 0x1958614 Offset: 0x1958614 VA: 0x1958614 Slot: 74
	public virtual void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x19586EC Offset: 0x19586EC VA: 0x19586EC Slot: 75
	public virtual uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1958770 Offset: 0x1958770 VA: 0x1958770
	public void .ctor() { }

	// RVA: 0x19588F8 Offset: 0x19588F8 VA: 0x19588F8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1958900 Offset: 0x1958900 VA: 0x1958900
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1958908 Offset: 0x1958908 VA: 0x1958908
	public void <>iFixBaseProxy_SetData(object P0) { }

	// RVA: 0x1958910 Offset: 0x1958910 VA: 0x1958910
	public void <>iFixBaseProxy_OnVisibilityChange(bool P0, bool P1) { }

	// RVA: 0x1958918 Offset: 0x1958918 VA: 0x1958918
	public void <>iFixBaseProxy_Reload() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TaskItemType // TypeDefIndex: 15356
{

	// Fields
	public int value__; // 0x0
	public const UIActivityListContentController.TaskItemType Normal = 0;
	public const UIActivityListContentController.TaskItemType MulitTask = 1;
	public const UIActivityListContentController.TaskItemType MulitAwards = 2;
}
