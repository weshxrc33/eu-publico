// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelShoppingMall : UIBaseModel // TypeDefIndex: 27160
{

	// Fields
	public const uint PropID_ShoppingMallItemRefresh = 1;
	public const uint PropID_ShoppingMallItemReady = 2;
	private bool m_IsReadyToShow; // 0x1C
	private float m_LastUpdateShoppingMallResTime; // 0x20
	private float m_GetShoppingMallResCoolDown; // 0x24
	private uint m_VeteranDiscountSortId; // 0x28
	private bool m_IsTopShow; // 0x2C
	private readonly List<ShoppingMallScreenDesc> m_ShoppingMallShowItemList; // 0x30
	private List<ShoppingMallScreenDesc> m_ShoppingMallAllItemList; // 0x38
	private ShoppingMallScreenDesc m_ShoppingMallMainPageItem; // 0x40
	private WaitingResponseHandler m_WaitingHandlerResponse; // 0x48
	public Dictionary<uint, OtherChannelInfo> m_DicOtherChannelInfo; // 0x50

	// Properties
	public uint VeteranDiscountSortId { get; }
	public bool IsTopShow { get; }

	// Methods

	// RVA: 0x4D11AA8 Offset: 0x4D11AA8 VA: 0x4D11AA8
	public uint get_VeteranDiscountSortId() { }

	// RVA: 0x4D11B00 Offset: 0x4D11B00 VA: 0x4D11B00
	public bool get_IsTopShow() { }

	// RVA: 0x4D11BF4 Offset: 0x4D11BF4 VA: 0x4D11BF4 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4D11C54 Offset: 0x4D11C54 VA: 0x4D11C54 Slot: 4
	public override void Init() { }

	// RVA: 0x4D11CB8 Offset: 0x4D11CB8 VA: 0x4D11CB8 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4D11DB4 Offset: 0x4D11DB4 VA: 0x4D11DB4
	private void FilterShoppingMallItemInfo() { }

	// RVA: 0x4D12294 Offset: 0x4D12294 VA: 0x4D12294
	private int SortShoppingMallList(ShoppingMallScreenDesc x, ShoppingMallScreenDesc y) { }

	// RVA: 0x4D123C8 Offset: 0x4D123C8 VA: 0x4D123C8
	public bool IsVeteranSortId(uint sortid) { }

	// RVA: 0x4D121CC Offset: 0x4D121CC VA: 0x4D121CC
	private bool IsShoppingMallItemInOpenTime(ShoppingMallScreenDesc ItemData, ulong time) { }

	// RVA: 0x4D12478 Offset: 0x4D12478 VA: 0x4D12478
	private void ResetRefreshShoppingMallItemColdData() { }

	// RVA: 0x4D12524 Offset: 0x4D12524 VA: 0x4D12524
	public bool GetShoppingMallIsReady() { }

	// RVA: 0x4D12584 Offset: 0x4D12584 VA: 0x4D12584
	public ShoppingMallScreenDesc GetShoppingMallItemInfoByIndexID(uint Index) { }

	// RVA: 0x4D12750 Offset: 0x4D12750 VA: 0x4D12750
	public string RequestShoppingMallItemChannelInfo(uint ChannelType) { }

	// RVA: 0x4D1287C Offset: 0x4D1287C VA: 0x4D1287C
	public List<ShoppingMallScreenDesc> GetShoppingMallShowItemList() { }

	// RVA: 0x4D12BE4 Offset: 0x4D12BE4 VA: 0x4D12BE4
	public ShoppingMallScreenDesc GetShoppingMallMainPageItem() { }

	// RVA: 0x4D12C44 Offset: 0x4D12C44 VA: 0x4D12C44
	public void ProcessShoppingMall(CSGetShoppingMallScreenRes ItemRes, bool notify = true) { }

	// RVA: 0x4D12D9C Offset: 0x4D12D9C VA: 0x4D12D9C
	public void RequestShoppingMallInfo(bool sendImmediately = false) { }

	// RVA: 0x4D13130 Offset: 0x4D13130 VA: 0x4D13130
	public void .ctor() { }

	// RVA: 0x4D13600 Offset: 0x4D13600 VA: 0x4D13600
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4D13608 Offset: 0x4D13608 VA: 0x4D13608
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass30_0 // TypeDefIndex: 27159
{

	// Fields
	public UIModelShoppingMall <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x4D13128 Offset: 0x4D13128 VA: 0x4D13128
	public void .ctor() { }

	// RVA: 0x4D13610 Offset: 0x4D13610 VA: 0x4D13610
	internal void <RequestShoppingMallInfo>b__0(HttpErrorCode errorCode, object res) { }
}
