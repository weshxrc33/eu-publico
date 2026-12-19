// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIActivitySimpleExchangeItemController : UIBaseController // TypeDefIndex: 15420
{

	// Fields
	private List<UIStandardItemMiniController> m_ConsumeItemUIs; // 0xB0
	private List<UIStandardItemMiniController> m_AwardItemUIs; // 0xB8
	private UIActivitySimpleExchangeItemView m_View; // 0xC0
	private string UNLIMITED_STRING; // 0xC8
	private const int tokenDragThresholdNum = 2;
	private const int rewardDragThresholdNum = 2;
	private Dictionary<ulong, uint> m_OneFromNActivityIds; // 0xD0
	private List<AwardDesc> m_OneFromNAward; // 0xD8
	private List<GameObject> mSymbolList; // 0xE0
	private Queue<UIStandardItemMiniController> m_UIStandardItemMiniPool; // 0xE8
	[CompilerGenerated]
	private bool <ShowModel>k__BackingField; // 0xF0
	private UIActivitySimpleExchangeItemController.OperateStatus m_OperateStatus; // 0xF4
	private UIModelActivity m_ModelActivity; // 0xF8
	private ClientActivityDesc m_Desc; // 0x100
	private uint DelayCallID; // 0x108

	// Properties
	public bool ShowModel { get; set; }

	// Methods

	// RVA: 0x199744C Offset: 0x199744C VA: 0x199744C
	public static ResourceID GetResourceID() { }

	[CompilerGenerated]
	// RVA: 0x19974F0 Offset: 0x19974F0 VA: 0x19974F0
	public bool get_ShowModel() { }

	[CompilerGenerated]
	// RVA: 0x19974F8 Offset: 0x19974F8 VA: 0x19974F8
	public void set_ShowModel(bool value) { }

	// RVA: 0x1997500 Offset: 0x1997500 VA: 0x1997500 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x199778C Offset: 0x199778C VA: 0x199778C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x199784C Offset: 0x199784C VA: 0x199784C
	private void PlayShowAnimation(int index) { }

	// RVA: 0x19979D0 Offset: 0x19979D0 VA: 0x19979D0
	public void ResetUI() { }

	// RVA: 0x1997EFC Offset: 0x1997EFC VA: 0x1997EFC
	private UIStandardItemMiniController GetUIStandardItemMiniControllerFromPool(Transform parentTransform) { }

	// RVA: 0x1997E20 Offset: 0x1997E20 VA: 0x1997E20
	private void ReturnUIStandardItemMiniControllerToPool(UIStandardItemMiniController itemMini) { }

	[IDTag(0)]
	// RVA: 0x1998088 Offset: 0x1998088 VA: 0x1998088
	public void SetData(ClientActivityDesc desc, Dictionary<ulong, uint> OneFromNActivityIds, List<AwardDesc> awards, int index) { }

	[IDTag(1)]
	// RVA: 0x1999A64 Offset: 0x1999A64 VA: 0x1999A64
	public void SetData(ClientActivityDesc desc, int index) { }

	// RVA: 0x1998D28 Offset: 0x1998D28 VA: 0x1998D28
	private void SetOperateButtonUI() { }

	// RVA: 0x1999BAC Offset: 0x1999BAC VA: 0x1999BAC
	private void OnRedTipsOnOffClicked() { }

	// RVA: 0x1999C20 Offset: 0x1999C20 VA: 0x1999C20
	private void SetRedTipsOnOff(bool open) { }

	// RVA: 0x1998208 Offset: 0x1998208 VA: 0x1998208
	private void CreateConsumeItems() { }

	// RVA: 0x1998640 Offset: 0x1998640 VA: 0x1998640
	private void CreateAwardItems(List<AwardDesc> awards) { }

	// RVA: 0x199A1FC Offset: 0x199A1FC VA: 0x199A1FC
	private void PlayBtnAnimation() { }

	// RVA: 0x199A308 Offset: 0x199A308 VA: 0x199A308
	private void OnOperate() { }

	// RVA: 0x199A9AC Offset: 0x199A9AC VA: 0x199A9AC
	public void Reload() { }

	// RVA: 0x199ABA0 Offset: 0x199ABA0 VA: 0x199ABA0
	private void RefreshAwardOwnedState() { }

	// RVA: 0x199A098 Offset: 0x199A098 VA: 0x199A098
	private bool ShouldShowAwardOwnedMarker(uint awardId) { }

	// RVA: 0x1999EFC Offset: 0x1999EFC VA: 0x1999EFC
	public string CalcCount(BaseItemInfo data) { }

	// RVA: 0x199AD80 Offset: 0x199AD80 VA: 0x199AD80
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x199AF28 Offset: 0x199AF28 VA: 0x199AF28
	private void <PlayShowAnimation>b__22_0() { }

	// RVA: 0x199AF54 Offset: 0x199AF54 VA: 0x199AF54
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x199AF5C Offset: 0x199AF5C VA: 0x199AF5C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum OperateStatus // TypeDefIndex: 15418
{

	// Fields
	public int value__; // 0x0
	public const UIActivitySimpleExchangeItemController.OperateStatus None = 0;
	public const UIActivitySimpleExchangeItemController.OperateStatus Exchange = 1;
	public const UIActivitySimpleExchangeItemController.OperateStatus ExchangeNo = 2;
	public const UIActivitySimpleExchangeItemController.OperateStatus ExchangeFinished = 3;
	public const UIActivitySimpleExchangeItemController.OperateStatus ExchangeNoByOwner = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass32_0 // TypeDefIndex: 15419
{

	// Fields
	public AwardDesc award; // 0x10

	// Methods

	// RVA: 0x199A090 Offset: 0x199A090 VA: 0x199A090
	public void .ctor() { }

	// RVA: 0x199AF64 Offset: 0x199AF64 VA: 0x199AF64
	internal void <CreateAwardItems>b__0() { }
}
