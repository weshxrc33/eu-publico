// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIActivityTokenExchangeContentController : UIActivityContentController, IUIModelDataChangeObserver // TypeDefIndex: 15432
{

	// Fields
	private UIActivityTokenExchangeContentView m_View; // 0xB0
	private UIModelActivity m_ModelActivity; // 0xB8
	private UIModelInventory m_ModelInventory; // 0xC0
	private List<ClientActivityDesc> m_Descs; // 0xC8
	private List<UIActivitySimpleExchangeItemController> m_ExchangeDescUIs; // 0xD0
	public Dictionary<ulong, uint> m_OneFromNActivityIds; // 0xD8
	private Queue<UIActivitySimpleExchangeItemController> m_UIActivityExchangeItemPool; // 0xE0
	private List<uint> m_TokenList; // 0xE8
	private List<UILabel> m_TokenNumList; // 0xF0
	private bool m_ShowModel; // 0xF8

	// Methods

	// RVA: 0x19BF87C Offset: 0x19BF87C VA: 0x19BF87C
	public static ResourceID GetResourceID() { }

	// RVA: 0x19BF920 Offset: 0x19BF920 VA: 0x19BF920 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x19BFB64 Offset: 0x19BFB64 VA: 0x19BFB64 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x19BFBD4 Offset: 0x19BFBD4 VA: 0x19BFBD4
	private UIActivitySimpleExchangeItemController GetUIActivityExchangeItemControllerFromPool(Transform parentTransform) { }

	// RVA: 0x19BFD50 Offset: 0x19BFD50 VA: 0x19BFD50
	private void ReturnUIActivityExchangeItemControllerToPool(UIActivitySimpleExchangeItemController exchangeItem) { }

	// RVA: 0x19BFE2C Offset: 0x19BFE2C VA: 0x19BFE2C
	public void ResetUI() { }

	// RVA: 0x19C0264 Offset: 0x19C0264 VA: 0x19C0264 Slot: 64
	public override void SetData(object data) { }

	// RVA: 0x19C17EC Offset: 0x19C17EC VA: 0x19C17EC
	private void CreateExchangeToken() { }

	// RVA: 0x19C1E7C Offset: 0x19C1E7C VA: 0x19C1E7C
	private void SetTokenIcon(UISprite tokenIcon, uint itemId) { }

	// RVA: 0x19C1F88 Offset: 0x19C1F88 VA: 0x19C1F88
	private static void SetTokenLabel(UILabel tokenLabel, uint itemId) { }

	// RVA: 0x19C04E4 Offset: 0x19C04E4 VA: 0x19C04E4
	private bool HaveExchangeOneFromN() { }

	// RVA: 0x19C0660 Offset: 0x19C0660 VA: 0x19C0660
	private void CreateEventDescList(bool haveExchangeOneFromN) { }

	[IDTag(0)]
	// RVA: 0x19C20A0 Offset: 0x19C20A0 VA: 0x19C20A0
	private UIActivitySimpleExchangeItemController CreateEventDesc(ClientActivityDesc desc, List<AwardDesc> awards, int index) { }

	[IDTag(1)]
	// RVA: 0x19C2168 Offset: 0x19C2168 VA: 0x19C2168
	private UIActivitySimpleExchangeItemController CreateEventDesc(ClientActivityDesc desc, int index) { }

	// RVA: 0x19C2220 Offset: 0x19C2220 VA: 0x19C2220 Slot: 65
	public override void Reload() { }

	// RVA: 0x19C2474 Offset: 0x19C2474 VA: 0x19C2474 Slot: 70
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x19C254C Offset: 0x19C254C VA: 0x19C254C Slot: 71
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x19C25D0 Offset: 0x19C25D0 VA: 0x19C25D0
	public void .ctor() { }

	// RVA: 0x19C27F0 Offset: 0x19C27F0 VA: 0x19C27F0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x19C27F8 Offset: 0x19C27F8 VA: 0x19C27F8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x19C2800 Offset: 0x19C2800 VA: 0x19C2800
	public void <>iFixBaseProxy_SetData(object P0) { }

	// RVA: 0x19C2808 Offset: 0x19C2808 VA: 0x19C2808
	public void <>iFixBaseProxy_Reload() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 15431
{

	// Fields
	public static readonly UIActivityTokenExchangeContentController.<>c <>9; // 0x0
	public static Comparison<ClientActivityDesc> <>9__21_0; // 0x8
	public static Comparison<ClientActivityDesc> <>9__21_1; // 0x10
	public static Comparison<ClientActivityDesc> <>9__21_2; // 0x18

	// Methods

	// RVA: 0x19C2810 Offset: 0x19C2810 VA: 0x19C2810
	private static void .cctor() { }

	// RVA: 0x19C2874 Offset: 0x19C2874 VA: 0x19C2874
	public void .ctor() { }

	// RVA: 0x19C287C Offset: 0x19C287C VA: 0x19C287C
	internal int <CreateEventDescList>b__21_0(ClientActivityDesc x, ClientActivityDesc y) { }

	// RVA: 0x19C28A4 Offset: 0x19C28A4 VA: 0x19C28A4
	internal int <CreateEventDescList>b__21_1(ClientActivityDesc x, ClientActivityDesc y) { }

	// RVA: 0x19C28CC Offset: 0x19C28CC VA: 0x19C28CC
	internal int <CreateEventDescList>b__21_2(ClientActivityDesc x, ClientActivityDesc y) { }
}
