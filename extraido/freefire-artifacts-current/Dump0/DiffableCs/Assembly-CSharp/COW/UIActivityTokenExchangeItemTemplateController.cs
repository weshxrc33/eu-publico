// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIActivityTokenExchangeItemTemplateController : UIActivityExchangeOperationCdnController // TypeDefIndex: 15437
{

	// Fields
	private List<UIStandardItemMiniController> m_ConsumeItemUIs; // 0xB0
	private List<UIStandardItemMiniController> m_AwardItemUIs; // 0xB8
	private UIActivityTokenExchangeItemTemplateView m_View; // 0xC0
	private string UNLIMITED_STRING; // 0xC8
	private const int tokenDragThresholdNum = 2;
	private const int rewardDragThresholdNum = 2;
	private const float NormalAwardTableScale = 0.8;
	private const float BigPrizeAwardTableScale = 0.9;
	[CompilerGenerated]
	private uint <TemplateGroupId>k__BackingField; // 0xD0
	private Dictionary<ulong, uint> m_OneFromNActivityIds; // 0xD8
	private List<AwardDesc> m_OneFromNAward; // 0xE0
	private List<GameObject> mSymbolList; // 0xE8
	private Queue<UIStandardItemMiniController> m_UIStandardItemMiniPool; // 0xF0
	private UIActivityOperationCdnController.OperationCdnGo m_Op; // 0xF8
	[CompilerGenerated]
	private bool <ShowModel>k__BackingField; // 0x170
	private UIActivityTokenExchangeItemTemplateController.OperateStatus m_OperateStatus; // 0x174
	private UIModelActivity m_ModelActivity; // 0x178
	private ClientActivityDesc m_Desc; // 0x180
	private uint DelayCallID; // 0x188
	private uint m_CountdownTickId; // 0x18C

	// Properties
	public uint TemplateGroupId { get; set; }
	public bool ShowModel { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x19C68E8 Offset: 0x19C68E8 VA: 0x19C68E8
	public uint get_TemplateGroupId() { }

	[CompilerGenerated]
	// RVA: 0x19C68F0 Offset: 0x19C68F0 VA: 0x19C68F0
	public void set_TemplateGroupId(uint value) { }

	// RVA: 0x19C68F8 Offset: 0x19C68F8 VA: 0x19C68F8
	public static ResourceID GetResourceID() { }

	[CompilerGenerated]
	// RVA: 0x19C69A4 Offset: 0x19C69A4 VA: 0x19C69A4
	public bool get_ShowModel() { }

	[CompilerGenerated]
	// RVA: 0x19C69AC Offset: 0x19C69AC VA: 0x19C69AC
	public void set_ShowModel(bool value) { }

	// RVA: 0x19C69B4 Offset: 0x19C69B4 VA: 0x19C69B4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x19C6C40 Offset: 0x19C6C40 VA: 0x19C6C40 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x19C6DB8 Offset: 0x19C6DB8 VA: 0x19C6DB8
	private void StartCountdownTick(ulong startTime) { }

	// RVA: 0x19C6D04 Offset: 0x19C6D04 VA: 0x19C6D04
	private void StopCountdownTick() { }

	// RVA: 0x19C6F24 Offset: 0x19C6F24 VA: 0x19C6F24
	private void PlayShowAnimation(int index) { }

	// RVA: 0x19C2DCC Offset: 0x19C2DCC VA: 0x19C2DCC
	public void ResetUI() { }

	// RVA: 0x19C7184 Offset: 0x19C7184 VA: 0x19C7184
	private UIStandardItemMiniController GetUIStandardItemMiniControllerFromPool(Transform parentTransform) { }

	// RVA: 0x19C70A8 Offset: 0x19C70A8 VA: 0x19C70A8
	private void ReturnUIStandardItemMiniControllerToPool(UIStandardItemMiniController itemMini) { }

	[IDTag(0)]
	// RVA: 0x19C5DB4 Offset: 0x19C5DB4 VA: 0x19C5DB4
	public void SetData(ClientActivityDesc desc, Dictionary<ulong, uint> OneFromNActivityIds, List<AwardDesc> awards, int index) { }

	[IDTag(1)]
	// RVA: 0x19C5F40 Offset: 0x19C5F40 VA: 0x19C5F40
	public void SetData(ClientActivityDesc desc, int index) { }

	// RVA: 0x19C8108 Offset: 0x19C8108 VA: 0x19C8108
	private void BuildOperationCdnGo() { }

	// RVA: 0x19C82A4 Offset: 0x19C82A4 VA: 0x19C82A4
	private void ApplyMissionBgCdn() { }

	// RVA: 0x19C84DC Offset: 0x19C84DC VA: 0x19C84DC
	private void SetOperateButtonUI() { }

	// RVA: 0x19C8DDC Offset: 0x19C8DDC VA: 0x19C8DDC
	private void OnRedTipsOnOffClicked() { }

	// RVA: 0x19C8E50 Offset: 0x19C8E50 VA: 0x19C8E50
	private void SetRedTipsOnOff(bool open) { }

	// RVA: 0x19C7310 Offset: 0x19C7310 VA: 0x19C7310
	private void CreateConsumeItems() { }

	// RVA: 0x19C7748 Offset: 0x19C7748 VA: 0x19C7748
	private void CreateAwardItems(List<AwardDesc> awards) { }

	// RVA: 0x19C942C Offset: 0x19C942C VA: 0x19C942C
	private void PlayBtnAnimation() { }

	// RVA: 0x19C9538 Offset: 0x19C9538 VA: 0x19C9538
	private void OnOperate() { }

	// RVA: 0x19C6358 Offset: 0x19C6358 VA: 0x19C6358
	public void Reload() { }

	// RVA: 0x19C9B88 Offset: 0x19C9B88 VA: 0x19C9B88
	private void RefreshAwardOwnedState() { }

	// RVA: 0x19C92C8 Offset: 0x19C92C8 VA: 0x19C92C8
	private bool ShouldShowAwardOwnedMarker(uint awardId) { }

	// RVA: 0x19C912C Offset: 0x19C912C VA: 0x19C912C
	public string CalcCount(BaseItemInfo data) { }

	// RVA: 0x19C9D68 Offset: 0x19C9D68 VA: 0x19C9D68
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x19C9EEC Offset: 0x19C9EEC VA: 0x19C9EEC
	private void <PlayShowAnimation>b__32_0() { }

	// RVA: 0x19C9F18 Offset: 0x19C9F18 VA: 0x19C9F18
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x19C9F20 Offset: 0x19C9F20 VA: 0x19C9F20
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum OperateStatus // TypeDefIndex: 15434
{

	// Fields
	public int value__; // 0x0
	public const UIActivityTokenExchangeItemTemplateController.OperateStatus None = 0;
	public const UIActivityTokenExchangeItemTemplateController.OperateStatus Exchange = 1;
	public const UIActivityTokenExchangeItemTemplateController.OperateStatus ExchangeNo = 2;
	public const UIActivityTokenExchangeItemTemplateController.OperateStatus ExchangeFinished = 3;
	public const UIActivityTokenExchangeItemTemplateController.OperateStatus ExchangeNoByOwner = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass30_0 // TypeDefIndex: 15435
{

	// Fields
	public ulong startTime; // 0x10
	public UIActivityTokenExchangeItemTemplateController <>4__this; // 0x18

	// Methods

	// RVA: 0x19C6F1C Offset: 0x19C6F1C VA: 0x19C6F1C
	public void .ctor() { }

	// RVA: 0x19C9F28 Offset: 0x19C9F28 VA: 0x19C9F28
	internal void <StartCountdownTick>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass44_0 // TypeDefIndex: 15436
{

	// Fields
	public AwardDesc award; // 0x10

	// Methods

	// RVA: 0x19C92C0 Offset: 0x19C92C0 VA: 0x19C92C0
	public void .ctor() { }

	// RVA: 0x19CA020 Offset: 0x19CA020 VA: 0x19CA020
	internal void <CreateAwardItems>b__0() { }
}
