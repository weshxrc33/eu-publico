// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UITopUpEventNewItemController : UIBaseController, IUIActivityTask // TypeDefIndex: 15481
{

	// Fields
	private ClientActivityDesc m_Desc; // 0xB0
	private UITopUpEventNewItemView m_View; // 0xB8
	private UIModelActivity m_Model; // 0xC0
	private List<UIStandardItemMiniController> m_ItemList; // 0xC8
	private EActivity.State m_State; // 0xD0
	private uint DelayCallID; // 0xD4
	private UITopUpEventController.TopUpEventPageType m_TopUpEventPageType; // 0xD8
	[CompilerGenerated]
	private bool <ShowModel>k__BackingField; // 0xDC

	// Properties
	public GameObject RootObject { get; }
	public uint ItemType { get; }
	public bool ShowModel { get; set; }

	// Methods

	// RVA: 0x19E7958 Offset: 0x19E7958 VA: 0x19E7958 Slot: 69
	public EActivity.State GetState() { }

	// RVA: 0x19E79B0 Offset: 0x19E79B0 VA: 0x19E79B0 Slot: 60
	public uint GetRewardActivityId() { }

	// RVA: 0x19E7A20 Offset: 0x19E7A20 VA: 0x19E7A20 Slot: 56
	public GameObject get_RootObject() { }

	// RVA: 0x19E7A7C Offset: 0x19E7A7C VA: 0x19E7A7C Slot: 59
	public uint get_ItemType() { }

	[CompilerGenerated]
	// RVA: 0x19E7AD0 Offset: 0x19E7AD0 VA: 0x19E7AD0 Slot: 58
	public void set_ShowModel(bool value) { }

	[CompilerGenerated]
	// RVA: 0x19E7AD8 Offset: 0x19E7AD8 VA: 0x19E7AD8 Slot: 57
	public bool get_ShowModel() { }

	// RVA: 0x19E7AE0 Offset: 0x19E7AE0 VA: 0x19E7AE0
	public static ResourceID GetResourceID() { }

	// RVA: 0x19E7B84 Offset: 0x19E7B84 VA: 0x19E7B84 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x19E7E68 Offset: 0x19E7E68 VA: 0x19E7E68 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x19E7F28 Offset: 0x19E7F28 VA: 0x19E7F28 Slot: 64
	public void PlayShowAnimation(int index) { }

	// RVA: 0x19E80AC Offset: 0x19E80AC VA: 0x19E80AC Slot: 63
	public void SetData(List<ClientActivityDesc> list, int index) { }

	// RVA: 0x19E8AA0 Offset: 0x19E8AA0 VA: 0x19E8AA0 Slot: 65
	public void Reload() { }

	// RVA: 0x19E824C Offset: 0x19E824C VA: 0x19E824C
	public void SetViewData(ClientActivityDesc desc) { }

	// RVA: 0x19E8AF8 Offset: 0x19E8AF8 VA: 0x19E8AF8
	public void RefreshItemState() { }

	// RVA: 0x19E8FF0 Offset: 0x19E8FF0 VA: 0x19E8FF0 Slot: 61
	public void ResetUI() { }

	// RVA: 0x19E91A0 Offset: 0x19E91A0 VA: 0x19E91A0
	private void OnTopUpClick() { }

	// RVA: 0x19E94EC Offset: 0x19E94EC VA: 0x19E94EC
	private void OnCliamClick() { }

	// RVA: 0x19E971C Offset: 0x19E971C VA: 0x19E971C Slot: 68
	public void SetScrollView(UIScrollView scrollView) { }

	// RVA: 0x19E9790 Offset: 0x19E9790 VA: 0x19E9790
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x19E9854 Offset: 0x19E9854 VA: 0x19E9854
	private void <PlayShowAnimation>b__20_0() { }

	// RVA: 0x19E9880 Offset: 0x19E9880 VA: 0x19E9880
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x19E9888 Offset: 0x19E9888 VA: 0x19E9888
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_0 // TypeDefIndex: 15480
{

	// Fields
	public AwardDesc awardDesc; // 0x10

	// Methods

	// RVA: 0x19E9890 Offset: 0x19E9890 VA: 0x19E9890
	public void .ctor() { }

	// RVA: 0x19E9898 Offset: 0x19E9898 VA: 0x19E9898
	internal void <SetViewData>b__0() { }
}
