// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIActivityExchangeContentController : UIActivityContentController, IUIModelDataChangeObserver // TypeDefIndex: 15327
{

	// Fields
	private UIActivityExchangeContentView m_View; // 0xB0
	private UIModelActivity m_ModelActivity; // 0xB8
	private UIModelInventory m_ModelInventory; // 0xC0
	private List<ClientActivityDesc> m_Descs; // 0xC8
	private List<UIActivityExchangeItemController> m_ExchangeDescUIs; // 0xD0
	public Dictionary<ulong, uint> m_OneFromNActivityIds; // 0xD8
	private Queue<UIActivityExchangeItemController> m_UIActivityExchangeItemPool; // 0xE0

	// Methods

	// RVA: 0x193DE74 Offset: 0x193DE74 VA: 0x193DE74
	public static ResourceID GetResourceID() { }

	// RVA: 0x193DF18 Offset: 0x193DF18 VA: 0x193DF18 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x193E170 Offset: 0x193E170 VA: 0x193E170 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x193E1E0 Offset: 0x193E1E0 VA: 0x193E1E0
	private UIActivityExchangeItemController GetUIActivityExchangeItemControllerFromPool(Transform parentTransform) { }

	// RVA: 0x193E614 Offset: 0x193E614 VA: 0x193E614
	private void ReturnUIActivityExchangeItemControllerToPool(UIActivityExchangeItemController exchangeItem) { }

	// RVA: 0x193E6F0 Offset: 0x193E6F0 VA: 0x193E6F0
	public void ResetUI() { }

	// RVA: 0x193E904 Offset: 0x193E904 VA: 0x193E904 Slot: 64
	public override void SetData(object data) { }

	// RVA: 0x193EE9C Offset: 0x193EE9C VA: 0x193EE9C
	private bool HaveExchangeOneFromN() { }

	// RVA: 0x193F018 Offset: 0x193F018 VA: 0x193F018
	private void CreateEventDescList(bool haveExchangeOneFromN) { }

	[IDTag(0)]
	// RVA: 0x194023C Offset: 0x194023C VA: 0x194023C
	private UIActivityExchangeItemController CreateEventDesc(ClientActivityDesc desc, List<AwardDesc> awards) { }

	[IDTag(1)]
	// RVA: 0x19402EC Offset: 0x19402EC VA: 0x19402EC
	private UIActivityExchangeItemController CreateEventDesc(ClientActivityDesc desc) { }

	// RVA: 0x1940628 Offset: 0x1940628 VA: 0x1940628 Slot: 65
	public override void Reload() { }

	// RVA: 0x19409B4 Offset: 0x19409B4 VA: 0x19409B4 Slot: 70
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1940A8C Offset: 0x1940A8C VA: 0x1940A8C Slot: 71
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1940B10 Offset: 0x1940B10 VA: 0x1940B10
	public void .ctor() { }

	// RVA: 0x1940CD0 Offset: 0x1940CD0 VA: 0x1940CD0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1940CD8 Offset: 0x1940CD8 VA: 0x1940CD8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1940CE0 Offset: 0x1940CE0 VA: 0x1940CE0
	public void <>iFixBaseProxy_SetData(object P0) { }

	// RVA: 0x1940D3C Offset: 0x1940D3C VA: 0x1940D3C
	public void <>iFixBaseProxy_Reload() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 15326
{

	// Fields
	public static readonly UIActivityExchangeContentController.<>c <>9; // 0x0
	public static Comparison<ClientActivityDesc> <>9__15_0; // 0x8
	public static Comparison<ClientActivityDesc> <>9__15_1; // 0x10
	public static Comparison<ClientActivityDesc> <>9__15_2; // 0x18

	// Methods

	// RVA: 0x1940D90 Offset: 0x1940D90 VA: 0x1940D90
	private static void .cctor() { }

	// RVA: 0x1940DF4 Offset: 0x1940DF4 VA: 0x1940DF4
	public void .ctor() { }

	// RVA: 0x1940DFC Offset: 0x1940DFC VA: 0x1940DFC
	internal int <CreateEventDescList>b__15_0(ClientActivityDesc x, ClientActivityDesc y) { }

	// RVA: 0x1940E24 Offset: 0x1940E24 VA: 0x1940E24
	internal int <CreateEventDescList>b__15_1(ClientActivityDesc x, ClientActivityDesc y) { }

	// RVA: 0x1940E4C Offset: 0x1940E4C VA: 0x1940E4C
	internal int <CreateEventDescList>b__15_2(ClientActivityDesc x, ClientActivityDesc y) { }
}
