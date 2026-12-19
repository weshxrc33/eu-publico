// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIActivityExchangeItemController : UIBaseController // TypeDefIndex: 15329
{

	// Fields
	private List<UIStandardItemMiniController> m_ConsumeItemUIs; // 0xB0
	private List<UIStandardItemMiniController> m_AwardItemUIs; // 0xB8
	private UIActivityExchangeItemView m_View; // 0xC0
	private string UNLIMITED_STRING; // 0xC8
	private const int tokenDragThresholdNum = 2;
	private const int rewardDragThresholdNum = 2;
	private Dictionary<ulong, uint> m_OneFromNActivityIds; // 0xD0
	private List<AwardDesc> m_OneFromNAward; // 0xD8
	private Queue<UIStandardItemMiniController> m_UIStandardItemMiniPool; // 0xE0
	private UIActivityExchangeItemController.OperateStatus m_OperateStatus; // 0xE8
	private UIModelActivity m_ModelActivity; // 0xF0
	private ClientActivityDesc m_Desc; // 0xF8

	// Methods

	// RVA: 0x1940E74 Offset: 0x1940E74 VA: 0x1940E74
	public static ResourceID GetResourceID() { }

	// RVA: 0x1940F18 Offset: 0x1940F18 VA: 0x1940F18
	public static ResourceID GetVFXResourceID() { }

	// RVA: 0x1940FC4 Offset: 0x1940FC4 VA: 0x1940FC4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x193E358 Offset: 0x193E358 VA: 0x193E358
	public void ResetUI() { }

	// RVA: 0x19412F0 Offset: 0x19412F0 VA: 0x19412F0
	private UIStandardItemMiniController GetUIStandardItemMiniControllerFromPool(Transform parentTransform) { }

	// RVA: 0x1941214 Offset: 0x1941214 VA: 0x1941214
	private void ReturnUIStandardItemMiniControllerToPool(UIStandardItemMiniController itemMini) { }

	// RVA: 0x1941460 Offset: 0x1941460 VA: 0x1941460 Slot: 56
	protected virtual object CreateView() { }

	[IDTag(1)]
	// RVA: 0x1940380 Offset: 0x1940380 VA: 0x1940380
	public void SetData(ClientActivityDesc desc, Dictionary<ulong, uint> OneFromNActivityIds, List<AwardDesc> awards) { }

	[IDTag(0)]
	// RVA: 0x19404F0 Offset: 0x19404F0 VA: 0x19404F0
	public void SetData(ClientActivityDesc desc) { }

	// RVA: 0x1941F4C Offset: 0x1941F4C VA: 0x1941F4C
	private void SetOperateButtonUI() { }

	// RVA: 0x1942D90 Offset: 0x1942D90 VA: 0x1942D90
	private void OnRedTipsOnOffClicked() { }

	// RVA: 0x1942E04 Offset: 0x1942E04 VA: 0x1942E04
	private void SetRedTipsOnOff(bool open) { }

	// RVA: 0x1941574 Offset: 0x1941574 VA: 0x1941574
	private void CreateConsumeItems() { }

	// RVA: 0x19419DC Offset: 0x19419DC VA: 0x19419DC
	private void CreateAwardItems(List<AwardDesc> awards) { }

	// RVA: 0x19432D0 Offset: 0x19432D0 VA: 0x19432D0
	private void PlayBtnAnimation() { }

	// RVA: 0x19433DC Offset: 0x19433DC VA: 0x19433DC
	private void OnOperate() { }

	// RVA: 0x19407C8 Offset: 0x19407C8 VA: 0x19407C8
	public void Reload() { }

	// RVA: 0x19430FC Offset: 0x19430FC VA: 0x19430FC
	public string CalcCount(BaseItemInfo data) { }

	// RVA: 0x1943A80 Offset: 0x1943A80 VA: 0x1943A80
	public void .ctor() { }

	// RVA: 0x1943BD4 Offset: 0x1943BD4 VA: 0x1943BD4
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum OperateStatus // TypeDefIndex: 15328
{

	// Fields
	public int value__; // 0x0
	public const UIActivityExchangeItemController.OperateStatus None = 0;
	public const UIActivityExchangeItemController.OperateStatus Exchange = 1;
	public const UIActivityExchangeItemController.OperateStatus ExchangeNo = 2;
	public const UIActivityExchangeItemController.OperateStatus ExchangeFinished = 3;
	public const UIActivityExchangeItemController.OperateStatus ExchangeNoByOwner = 4;
}
