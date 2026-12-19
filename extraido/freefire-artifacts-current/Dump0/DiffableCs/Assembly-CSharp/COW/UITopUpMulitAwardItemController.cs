// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UITopUpMulitAwardItemController : UIBaseController, IUIActivityTask // TypeDefIndex: 15483
{

	// Fields
	private List<ClientActivityDesc> m_DescList; // 0xB0
	private UITopUpMulitAwardItemView m_View; // 0xB8
	private UIModelActivity m_Model; // 0xC0
	private List<UIStandardItemMiniController> m_ItemList; // 0xC8
	private List<GameObject> mSymbolList; // 0xD0
	private List<AwardDesc> m_Rewards; // 0xD8
	private EActivity.State m_State; // 0xE0
	private uint DelayCallID; // 0xE4
	private UITopUpEventController.TopUpEventPageType m_TopUpEventPageType; // 0xE8
	[CompilerGenerated]
	private bool <ShowModel>k__BackingField; // 0xEC

	// Properties
	public GameObject RootObject { get; }
	public uint ItemType { get; }
	public bool ShowModel { get; set; }

	// Methods

	// RVA: 0x19E99A8 Offset: 0x19E99A8 VA: 0x19E99A8 Slot: 69
	public EActivity.State GetState() { }

	// RVA: 0x19E9A00 Offset: 0x19E9A00 VA: 0x19E9A00 Slot: 60
	public uint GetRewardActivityId() { }

	// RVA: 0x19E9AC0 Offset: 0x19E9AC0 VA: 0x19E9AC0 Slot: 56
	public GameObject get_RootObject() { }

	// RVA: 0x19E9B1C Offset: 0x19E9B1C VA: 0x19E9B1C Slot: 59
	public uint get_ItemType() { }

	[CompilerGenerated]
	// RVA: 0x19E9B74 Offset: 0x19E9B74 VA: 0x19E9B74 Slot: 58
	public void set_ShowModel(bool value) { }

	[CompilerGenerated]
	// RVA: 0x19E9B7C Offset: 0x19E9B7C VA: 0x19E9B7C Slot: 57
	public bool get_ShowModel() { }

	// RVA: 0x19E9B84 Offset: 0x19E9B84 VA: 0x19E9B84
	public static ResourceID GetResourceID() { }

	// RVA: 0x19E9C28 Offset: 0x19E9C28 VA: 0x19E9C28 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x19E9F0C Offset: 0x19E9F0C VA: 0x19E9F0C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x19E9FCC Offset: 0x19E9FCC VA: 0x19E9FCC Slot: 64
	public void PlayShowAnimation(int index) { }

	// RVA: 0x19EA150 Offset: 0x19EA150 VA: 0x19EA150 Slot: 63
	public void SetData(List<ClientActivityDesc> list, int index) { }

	// RVA: 0x19EB67C Offset: 0x19EB67C VA: 0x19EB67C Slot: 65
	public void Reload() { }

	// RVA: 0x19EAF74 Offset: 0x19EAF74 VA: 0x19EAF74
	public void RefreshItemState() { }

	// RVA: 0x19EAA94 Offset: 0x19EAA94 VA: 0x19EAA94
	private void CreateAwardItems(List<AwardDesc> awards) { }

	// RVA: 0x19EB6DC Offset: 0x19EB6DC VA: 0x19EB6DC Slot: 61
	public void ResetUI() { }

	// RVA: 0x19EBA3C Offset: 0x19EBA3C VA: 0x19EBA3C
	private void OnTopUpClick() { }

	// RVA: 0x19EBDCC Offset: 0x19EBDCC VA: 0x19EBDCC
	private void OnCliamClick() { }

	// RVA: 0x19EC3E0 Offset: 0x19EC3E0 VA: 0x19EC3E0 Slot: 68
	public void SetScrollView(UIScrollView scrollView) { }

	// RVA: 0x19EC454 Offset: 0x19EC454 VA: 0x19EC454
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x19EC5C0 Offset: 0x19EC5C0 VA: 0x19EC5C0
	private void <PlayShowAnimation>b__22_0() { }

	[CompilerGenerated]
	// RVA: 0x19EC5EC Offset: 0x19EC5EC VA: 0x19EC5EC
	private void <OnCliamClick>b__29_0(uint activityId) { }

	// RVA: 0x19EC7B4 Offset: 0x19EC7B4 VA: 0x19EC7B4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x19EC7BC Offset: 0x19EC7BC VA: 0x19EC7BC
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 15482
{

	// Fields
	public AwardDesc award; // 0x10

	// Methods

	// RVA: 0x19EB6D4 Offset: 0x19EB6D4 VA: 0x19EB6D4
	public void .ctor() { }

	// RVA: 0x19EC7C4 Offset: 0x19EC7C4 VA: 0x19EC7C4
	internal void <CreateAwardItems>b__0() { }
}
