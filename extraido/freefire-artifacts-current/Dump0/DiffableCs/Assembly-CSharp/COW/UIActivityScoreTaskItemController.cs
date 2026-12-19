// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIActivityScoreTaskItemController : UIBaseController, IUIScoreActivityTask, IUIActivityTask // TypeDefIndex: 15410
{

	// Fields
	private List<ClientActivityDesc> m_DescList; // 0xB0
	private UIActivityScoreTaskItemView m_View; // 0xB8
	private UIModelActivity m_Model; // 0xC0
	private UIStandardItemMiniController m_ScoreItem; // 0xC8
	private EActivity.State m_State; // 0xD0
	private uint DelayCallID; // 0xD4
	private bool m_Complete; // 0xD8
	[CompilerGenerated]
	private bool <ShowModel>k__BackingField; // 0xD9

	// Properties
	public GameObject RootObject { get; }
	public uint ItemType { get; }
	public bool ShowModel { get; set; }

	// Methods

	// RVA: 0x198DEEC Offset: 0x198DEEC VA: 0x198DEEC Slot: 70
	public EActivity.State GetState() { }

	// RVA: 0x198DF44 Offset: 0x198DF44 VA: 0x198DF44 Slot: 61
	public uint GetRewardActivityId() { }

	// RVA: 0x198E118 Offset: 0x198E118 VA: 0x198E118
	public Vector3 GetRewardPostion() { }

	// RVA: 0x198E22C Offset: 0x198E22C VA: 0x198E22C Slot: 57
	public GameObject get_RootObject() { }

	// RVA: 0x198E288 Offset: 0x198E288 VA: 0x198E288 Slot: 60
	public uint get_ItemType() { }

	[CompilerGenerated]
	// RVA: 0x198E2E0 Offset: 0x198E2E0 VA: 0x198E2E0 Slot: 59
	public void set_ShowModel(bool value) { }

	[CompilerGenerated]
	// RVA: 0x198E2E8 Offset: 0x198E2E8 VA: 0x198E2E8 Slot: 58
	public bool get_ShowModel() { }

	// RVA: 0x198E2F0 Offset: 0x198E2F0 VA: 0x198E2F0
	public static ResourceID GetResourceID() { }

	// RVA: 0x198E394 Offset: 0x198E394 VA: 0x198E394 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x198E6CC Offset: 0x198E6CC VA: 0x198E6CC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x198E78C Offset: 0x198E78C VA: 0x198E78C Slot: 65
	public void PlayShowAnimation(int index) { }

	// RVA: 0x198E910 Offset: 0x198E910 VA: 0x198E910 Slot: 64
	public void SetData(List<ClientActivityDesc> list, int index) { }

	// RVA: 0x198EC44 Offset: 0x198EC44 VA: 0x198EC44
	private void SetNoClaimBtn(UISprite btnSprite, UILabel btnLabel, bool hasGoPos) { }

	[IDTag(0)]
	// RVA: 0x198F4B0 Offset: 0x198F4B0 VA: 0x198F4B0 Slot: 66
	public void Reload() { }

	// RVA: 0x198EDF0 Offset: 0x198EDF0 VA: 0x198EDF0
	public void RefreshItemState() { }

	// RVA: 0x198F508 Offset: 0x198F508 VA: 0x198F508 Slot: 62
	public void ResetUI() { }

	// RVA: 0x198F55C Offset: 0x198F55C VA: 0x198F55C
	private void OnTopUpClick() { }

	// RVA: 0x198F650 Offset: 0x198F650 VA: 0x198F650
	private void OnTopUpClick1() { }

	// RVA: 0x198F744 Offset: 0x198F744 VA: 0x198F744
	private void OnCliamClick() { }

	// RVA: 0x198F968 Offset: 0x198F968 VA: 0x198F968 Slot: 69
	public void SetScrollView(UIScrollView scrollView) { }

	[IDTag(1)]
	// RVA: 0x198F9DC Offset: 0x198F9DC VA: 0x198F9DC Slot: 56
	public void Reload(bool complete) { }

	// RVA: 0x198FA74 Offset: 0x198FA74 VA: 0x198FA74
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x198FAFC Offset: 0x198FAFC VA: 0x198FAFC
	private void <PlayShowAnimation>b__21_0() { }

	// RVA: 0x198FB28 Offset: 0x198FB28 VA: 0x198FB28
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x198FB30 Offset: 0x198FB30 VA: 0x198FB30
	public void <>iFixBaseProxy_OnUIDestory() { }
}
