// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCShopItemRepItem // TypeDefIndex: 14107
{

	// Fields
	public const int PROP_ID_ID = -71000;
	public const int PROP_ID_PRICE = -71001;
	public const int PROP_ID_MONEYTYPE = -71002;
	public const int PROP_ID_TOTALPURCHASELIMIT = -71003;
	public const int PROP_ID_CURTOTALPURCHASELIMIT = -71004;
	public const int PROP_ID_NAME = -71005;
	public const int PROP_ID_DESC = -71006;
	public const int PROP_ID_ITEMGOODSIDLIST = -71007;
	public const int PROP_ID_ITEMGOODSCNTLIST = -71008;
	public const int PROP_ID_ICONTYPE = -71009;
	public const int PROP_ID_CANPURCHAS = -71010;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnIDChangeEvent; // 0x18
	public Action<int> OnPriceChangeEvent; // 0x20
	public Action<int> OnMoneyTypeChangeEvent; // 0x28
	public Action<int> OnTotalPurchaseLimitChangeEvent; // 0x30
	public Action<int> OnCurTotalPurchaseLimitChangeEvent; // 0x38
	public Action<string> OnNameChangeEvent; // 0x40
	public Action<string> OnDescChangeEvent; // 0x48
	public Action<List<object>> OnItemGoodsIDListChangeEvent; // 0x50
	public Action<List<object>> OnItemGoodsCntListChangeEvent; // 0x58
	public Action<string> OnIconTypeChangeEvent; // 0x60
	public Action<bool> OnCanPurchasChangeEvent; // 0x68
	[CompilerGenerated]
	private int <ID>k__BackingField; // 0x70
	[CompilerGenerated]
	private int <Price>k__BackingField; // 0x74
	[CompilerGenerated]
	private int <MoneyType>k__BackingField; // 0x78
	[CompilerGenerated]
	private int <TotalPurchaseLimit>k__BackingField; // 0x7C
	[CompilerGenerated]
	private int <CurTotalPurchaseLimit>k__BackingField; // 0x80
	[CompilerGenerated]
	private string <Name>k__BackingField; // 0x88
	[CompilerGenerated]
	private string <Desc>k__BackingField; // 0x90
	[CompilerGenerated]
	private List<object> <ItemGoodsIDList>k__BackingField; // 0x98
	[CompilerGenerated]
	private List<object> <ItemGoodsCntList>k__BackingField; // 0xA0
	[CompilerGenerated]
	private string <IconType>k__BackingField; // 0xA8
	[CompilerGenerated]
	private bool <CanPurchas>k__BackingField; // 0xB0
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0xB8

	// Properties
	public int ID { get; set; }
	public int Price { get; set; }
	public int MoneyType { get; set; }
	public int TotalPurchaseLimit { get; set; }
	public int CurTotalPurchaseLimit { get; set; }
	public string Name { get; set; }
	public string Desc { get; set; }
	public List<object> ItemGoodsIDList { get; set; }
	public List<object> ItemGoodsCntList { get; set; }
	public string IconType { get; set; }
	public bool CanPurchas { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x779BAB4 Offset: 0x779BAB4 VA: 0x779BAB4
	public int get_ID() { }

	[CompilerGenerated]
	// RVA: 0x779BABC Offset: 0x779BABC VA: 0x779BABC
	private void set_ID(int value) { }

	[CompilerGenerated]
	// RVA: 0x779BAC4 Offset: 0x779BAC4 VA: 0x779BAC4
	public int get_Price() { }

	[CompilerGenerated]
	// RVA: 0x779BACC Offset: 0x779BACC VA: 0x779BACC
	private void set_Price(int value) { }

	[CompilerGenerated]
	// RVA: 0x779BAD4 Offset: 0x779BAD4 VA: 0x779BAD4
	public int get_MoneyType() { }

	[CompilerGenerated]
	// RVA: 0x779BADC Offset: 0x779BADC VA: 0x779BADC
	private void set_MoneyType(int value) { }

	[CompilerGenerated]
	// RVA: 0x779BAE4 Offset: 0x779BAE4 VA: 0x779BAE4
	public int get_TotalPurchaseLimit() { }

	[CompilerGenerated]
	// RVA: 0x779BAEC Offset: 0x779BAEC VA: 0x779BAEC
	private void set_TotalPurchaseLimit(int value) { }

	[CompilerGenerated]
	// RVA: 0x779BAF4 Offset: 0x779BAF4 VA: 0x779BAF4
	public int get_CurTotalPurchaseLimit() { }

	[CompilerGenerated]
	// RVA: 0x779BAFC Offset: 0x779BAFC VA: 0x779BAFC
	private void set_CurTotalPurchaseLimit(int value) { }

	[CompilerGenerated]
	// RVA: 0x779BB04 Offset: 0x779BB04 VA: 0x779BB04
	public string get_Name() { }

	[CompilerGenerated]
	// RVA: 0x779BB0C Offset: 0x779BB0C VA: 0x779BB0C
	private void set_Name(string value) { }

	[CompilerGenerated]
	// RVA: 0x779BB14 Offset: 0x779BB14 VA: 0x779BB14
	public string get_Desc() { }

	[CompilerGenerated]
	// RVA: 0x779BB1C Offset: 0x779BB1C VA: 0x779BB1C
	private void set_Desc(string value) { }

	[CompilerGenerated]
	// RVA: 0x779BB24 Offset: 0x779BB24 VA: 0x779BB24
	public List<object> get_ItemGoodsIDList() { }

	[CompilerGenerated]
	// RVA: 0x779BB2C Offset: 0x779BB2C VA: 0x779BB2C
	private void set_ItemGoodsIDList(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x779BB34 Offset: 0x779BB34 VA: 0x779BB34
	public List<object> get_ItemGoodsCntList() { }

	[CompilerGenerated]
	// RVA: 0x779BB3C Offset: 0x779BB3C VA: 0x779BB3C
	private void set_ItemGoodsCntList(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x779BB44 Offset: 0x779BB44 VA: 0x779BB44
	public string get_IconType() { }

	[CompilerGenerated]
	// RVA: 0x779BB4C Offset: 0x779BB4C VA: 0x779BB4C
	private void set_IconType(string value) { }

	[CompilerGenerated]
	// RVA: 0x779BB54 Offset: 0x779BB54 VA: 0x779BB54
	public bool get_CanPurchas() { }

	[CompilerGenerated]
	// RVA: 0x779BB5C Offset: 0x779BB5C VA: 0x779BB5C
	private void set_CanPurchas(bool value) { }

	[CompilerGenerated]
	// RVA: 0x779BB64 Offset: 0x779BB64 VA: 0x779BB64
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x779BB6C Offset: 0x779BB6C VA: 0x779BB6C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x779BB74 Offset: 0x779BB74 VA: 0x779BB74
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x779BE98 Offset: 0x779BE98 VA: 0x779BE98
	public void OnDestroy() { }

	// RVA: 0x779C030 Offset: 0x779C030 VA: 0x779C030
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
