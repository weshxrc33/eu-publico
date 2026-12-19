// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIActivityTokenExchangeContentTemplateController : UIActivityContentController, IUIModelDataChangeObserver // TypeDefIndex: 15433
{

	// Fields
	private UIActivityTokenExchangeContentTemplateView m_View; // 0xB0
	private UIModelActivity m_ModelActivity; // 0xB8
	private UIModelInventory m_ModelInventory; // 0xC0
	private List<ClientActivityDesc> m_Descs; // 0xC8
	private List<UIActivityTokenExchangeItemTemplateController> m_ExchangeDescUIs; // 0xD0
	private Queue<UIActivityTokenExchangeItemTemplateController> m_UIActivityExchangeItemPool; // 0xD8
	private List<uint> m_TokenList; // 0xE0
	private List<UILabel> m_TokenNumList; // 0xE8
	public Dictionary<ulong, uint> m_OneFromNActivityIds; // 0xF0
	private uint m_GroupId; // 0xF8
	private bool m_ShowModel; // 0xFC

	// Methods

	// RVA: 0x19C28F4 Offset: 0x19C28F4 VA: 0x19C28F4
	public static ResourceID GetResourceID() { }

	// RVA: 0x19C29A0 Offset: 0x19C29A0 VA: 0x19C29A0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x19C2BE4 Offset: 0x19C2BE4 VA: 0x19C2BE4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x19C2C54 Offset: 0x19C2C54 VA: 0x19C2C54
	private UIActivityTokenExchangeItemTemplateController GetUIActivityExchangeItemControllerFromPool(Transform parentTransform) { }

	// RVA: 0x19C33C0 Offset: 0x19C33C0 VA: 0x19C33C0
	private void ReturnUIActivityExchangeItemControllerToPool(UIActivityTokenExchangeItemTemplateController exchangeItem) { }

	// RVA: 0x19C349C Offset: 0x19C349C VA: 0x19C349C
	public void ResetUI() { }

	// RVA: 0x19C390C Offset: 0x19C390C VA: 0x19C390C Slot: 64
	public override void SetData(object data) { }

	// RVA: 0x19C4E50 Offset: 0x19C4E50 VA: 0x19C4E50
	private void CreateExchangeToken() { }

	// RVA: 0x19C557C Offset: 0x19C557C VA: 0x19C557C
	private void ApplyCdnSkin() { }

	// RVA: 0x19C58E0 Offset: 0x19C58E0 VA: 0x19C58E0
	private static void SetCdnWithFallback(GameObject fallback, UINetworkTexture target, string url) { }

	// RVA: 0x19C5A48 Offset: 0x19C5A48 VA: 0x19C5A48
	private static void SetCdn(UINetworkTexture target, string url) { }

	// RVA: 0x19C36D4 Offset: 0x19C36D4 VA: 0x19C36D4
	private void ResetExchangeToken() { }

	// RVA: 0x19C560C Offset: 0x19C560C VA: 0x19C560C
	private void SetTokenIcon(UISprite tokenIcon, uint itemId) { }

	// RVA: 0x19C5768 Offset: 0x19C5768 VA: 0x19C5768
	private static void SetTokenLabel(UILabel tokenLabel, uint itemId) { }

	// RVA: 0x19C3CD0 Offset: 0x19C3CD0 VA: 0x19C3CD0
	private bool HaveExchangeOneFromN() { }

	// RVA: 0x19C5B9C Offset: 0x19C5B9C VA: 0x19C5B9C
	private static int CompareExchangeDescByActivityId(ClientActivityDesc x, ClientActivityDesc y) { }

	// RVA: 0x19C3E4C Offset: 0x19C3E4C VA: 0x19C3E4C
	private void CreateEventDescList(bool haveExchangeOneFromN) { }

	[IDTag(0)]
	// RVA: 0x19C5C2C Offset: 0x19C5C2C VA: 0x19C5C2C
	private UIActivityTokenExchangeItemTemplateController CreateEventDesc(ClientActivityDesc desc, List<AwardDesc> awards, int index) { }

	[IDTag(1)]
	// RVA: 0x19C5CF8 Offset: 0x19C5CF8 VA: 0x19C5CF8
	private UIActivityTokenExchangeItemTemplateController CreateEventDesc(ClientActivityDesc desc, int index) { }

	// RVA: 0x19C6094 Offset: 0x19C6094 VA: 0x19C6094 Slot: 65
	public override void Reload() { }

	// RVA: 0x19C654C Offset: 0x19C654C VA: 0x19C654C Slot: 70
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x19C6624 Offset: 0x19C6624 VA: 0x19C6624 Slot: 71
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x19C66A8 Offset: 0x19C66A8 VA: 0x19C66A8
	public void .ctor() { }

	// RVA: 0x19C68C8 Offset: 0x19C68C8 VA: 0x19C68C8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x19C68D0 Offset: 0x19C68D0 VA: 0x19C68D0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x19C68D8 Offset: 0x19C68D8 VA: 0x19C68D8
	public void <>iFixBaseProxy_SetData(object P0) { }

	// RVA: 0x19C68E0 Offset: 0x19C68E0 VA: 0x19C68E0
	public void <>iFixBaseProxy_Reload() { }
}
