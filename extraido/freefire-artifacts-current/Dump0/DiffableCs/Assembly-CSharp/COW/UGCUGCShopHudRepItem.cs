// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCUGCShopHudRepItem // TypeDefIndex: 14156
{

	// Fields
	public const int PROP_ID_OPENSTATE = -80000;
	public const int PROP_ID_CLOSEFORBIDEN = -80001;
	public const int PROP_ID_BINDSHOPENTITY = -80002;
	public const int PROP_ID_BINDMONEYENTITY = -80003;
	public const int PROP_ID_BINDMONEYENTITYLIST = -80004;
	public const int PROP_ID_BINDWALLETENTITYID = -80005;
	public const int PROP_ID_REQUESTTYPE = -80006;
	public const int PROP_ID_ASKEDLIST = -80007;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<bool> OnCloseForbidenChangeEvent; // 0x20
	public Action<string> OnBindShopEntityChangeEvent; // 0x28
	public Action<string> OnBindMoneyEntityChangeEvent; // 0x30
	public Action<List<object>> OnBindMoneyEntityListChangeEvent; // 0x38
	public Action<string> OnBindWalletEntityIDChangeEvent; // 0x40
	public Action<int> OnRequestTypeChangeEvent; // 0x48
	public Action<List<object>> OnAskedListChangeEvent; // 0x50
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x58
	[CompilerGenerated]
	private bool <CloseForbiden>k__BackingField; // 0x59
	[CompilerGenerated]
	private string <BindShopEntity>k__BackingField; // 0x60
	[CompilerGenerated]
	private string <BindMoneyEntity>k__BackingField; // 0x68
	[CompilerGenerated]
	private List<object> <BindMoneyEntityList>k__BackingField; // 0x70
	[CompilerGenerated]
	private string <BindWalletEntityID>k__BackingField; // 0x78
	[CompilerGenerated]
	private int <RequestType>k__BackingField; // 0x80
	[CompilerGenerated]
	private List<object> <AskedList>k__BackingField; // 0x88
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x90

	// Properties
	public bool OpenState { get; set; }
	public bool CloseForbiden { get; set; }
	public string BindShopEntity { get; set; }
	public string BindMoneyEntity { get; set; }
	public List<object> BindMoneyEntityList { get; set; }
	public string BindWalletEntityID { get; set; }
	public int RequestType { get; set; }
	public List<object> AskedList { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77AFCC8 Offset: 0x77AFCC8 VA: 0x77AFCC8
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x77AFCD0 Offset: 0x77AFCD0 VA: 0x77AFCD0
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77AFCD8 Offset: 0x77AFCD8 VA: 0x77AFCD8
	public bool get_CloseForbiden() { }

	[CompilerGenerated]
	// RVA: 0x77AFCE0 Offset: 0x77AFCE0 VA: 0x77AFCE0
	private void set_CloseForbiden(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77AFCE8 Offset: 0x77AFCE8 VA: 0x77AFCE8
	public string get_BindShopEntity() { }

	[CompilerGenerated]
	// RVA: 0x77AFCF0 Offset: 0x77AFCF0 VA: 0x77AFCF0
	private void set_BindShopEntity(string value) { }

	[CompilerGenerated]
	// RVA: 0x77AFCF8 Offset: 0x77AFCF8 VA: 0x77AFCF8
	public string get_BindMoneyEntity() { }

	[CompilerGenerated]
	// RVA: 0x77AFD00 Offset: 0x77AFD00 VA: 0x77AFD00
	private void set_BindMoneyEntity(string value) { }

	[CompilerGenerated]
	// RVA: 0x77AFD08 Offset: 0x77AFD08 VA: 0x77AFD08
	public List<object> get_BindMoneyEntityList() { }

	[CompilerGenerated]
	// RVA: 0x77AFD10 Offset: 0x77AFD10 VA: 0x77AFD10
	private void set_BindMoneyEntityList(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77AFD18 Offset: 0x77AFD18 VA: 0x77AFD18
	public string get_BindWalletEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77AFD20 Offset: 0x77AFD20 VA: 0x77AFD20
	private void set_BindWalletEntityID(string value) { }

	[CompilerGenerated]
	// RVA: 0x77AFD28 Offset: 0x77AFD28 VA: 0x77AFD28
	public int get_RequestType() { }

	[CompilerGenerated]
	// RVA: 0x77AFD30 Offset: 0x77AFD30 VA: 0x77AFD30
	private void set_RequestType(int value) { }

	[CompilerGenerated]
	// RVA: 0x77AFD38 Offset: 0x77AFD38 VA: 0x77AFD38
	public List<object> get_AskedList() { }

	[CompilerGenerated]
	// RVA: 0x77AFD40 Offset: 0x77AFD40 VA: 0x77AFD40
	private void set_AskedList(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x77AFD48 Offset: 0x77AFD48 VA: 0x77AFD48
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77AFD50 Offset: 0x77AFD50 VA: 0x77AFD50
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77AFD58 Offset: 0x77AFD58 VA: 0x77AFD58
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77B001C Offset: 0x77B001C VA: 0x77B001C
	public void OnDestroy() { }

	// RVA: 0x77B0184 Offset: 0x77B0184 VA: 0x77B0184
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
