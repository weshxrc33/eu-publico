// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIActivityNewTopUpContentController : UIActivityContentController, IUIModelDataChangeObserver // TypeDefIndex: 15378
{

	// Fields
	private UIActivityNewTopUpContentView m_View; // 0xB0
	private UIModelActivity m_ModelActivity; // 0xB8
	private bool m_ShowModel; // 0xC0
	private const uint TOTALWIDTH = 480;
	[CompilerGenerated]
	private UITopUpEventController.TopUpEventPageType <PageType>k__BackingField; // 0xC4
	private List<IUIActivityTask> m_ItemDescUIs; // 0xC8
	public Dictionary<uint, List<ClientActivityDesc>> m_ActivityDesDict; // 0xD0
	private ActivityGroupDesc m_groupDesc; // 0xD8
	private List<UITopUpEventProgressItemController> m_ProgressItemControllers; // 0xE0
	private Dictionary<uint, List<IUIActivityTask>> m_TaskItemPool; // 0xE8

	// Properties
	public UITopUpEventController.TopUpEventPageType PageType { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x196D6B0 Offset: 0x196D6B0 VA: 0x196D6B0
	public UITopUpEventController.TopUpEventPageType get_PageType() { }

	[CompilerGenerated]
	// RVA: 0x196D6B8 Offset: 0x196D6B8 VA: 0x196D6B8
	public void set_PageType(UITopUpEventController.TopUpEventPageType value) { }

	// RVA: 0x196D6C0 Offset: 0x196D6C0 VA: 0x196D6C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x196D764 Offset: 0x196D764 VA: 0x196D764 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x196D960 Offset: 0x196D960 VA: 0x196D960 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x196D9BC Offset: 0x196D9BC VA: 0x196D9BC Slot: 64
	public override void SetData(object data) { }

	// RVA: 0x196DC2C Offset: 0x196DC2C VA: 0x196DC2C
	private void CreateEventDescList(List<ClientActivityDesc> activityDescs) { }

	// RVA: 0x196EA94 Offset: 0x196EA94 VA: 0x196EA94
	private EActivity.State GetActivityInfo(List<ClientActivityDesc> list) { }

	// RVA: 0x196F038 Offset: 0x196F038 VA: 0x196F038
	public void RefreshActivityInfo() { }

	// RVA: 0x196EC8C Offset: 0x196EC8C VA: 0x196EC8C
	private IUIActivityTask CreateEventDesc(List<ClientActivityDesc> list, int index) { }

	// RVA: 0x196FAEC Offset: 0x196FAEC VA: 0x196FAEC Slot: 69
	public override void OnVisibilityChange(bool isVisible, bool needRefresh) { }

	// RVA: 0x196FB74 Offset: 0x196FB74 VA: 0x196FB74
	private void PlayItemAnimation() { }

	// RVA: 0x196F5D4 Offset: 0x196F5D4 VA: 0x196F5D4
	private bool IsMulitAwardItem(List<ClientActivityDesc> list) { }

	// RVA: 0x196F754 Offset: 0x196F754 VA: 0x196F754
	private IUIActivityTask GetUIActivityExchangeItemControllerFromPool(uint type, Transform parentTransform) { }

	// RVA: 0x196FCE0 Offset: 0x196FCE0 VA: 0x196FCE0 Slot: 65
	public override void Reload() { }

	// RVA: 0x196FEFC Offset: 0x196FEFC VA: 0x196FEFC Slot: 70
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x196FFD4 Offset: 0x196FFD4 VA: 0x196FFD4 Slot: 71
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1970058 Offset: 0x1970058 VA: 0x1970058
	public void .ctor() { }

	// RVA: 0x19701E0 Offset: 0x19701E0 VA: 0x19701E0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x19701E8 Offset: 0x19701E8 VA: 0x19701E8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x19701F0 Offset: 0x19701F0 VA: 0x19701F0
	public void <>iFixBaseProxy_SetData(object P0) { }

	// RVA: 0x19701F8 Offset: 0x19701F8 VA: 0x19701F8
	public void <>iFixBaseProxy_OnVisibilityChange(bool P0, bool P1) { }

	// RVA: 0x1970200 Offset: 0x1970200 VA: 0x1970200
	public void <>iFixBaseProxy_Reload() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TaskItemType // TypeDefIndex: 15377
{

	// Fields
	public int value__; // 0x0
	public const UIActivityNewTopUpContentController.TaskItemType Normal = 0;
	public const UIActivityNewTopUpContentController.TaskItemType MulitAwards = 1;
}
