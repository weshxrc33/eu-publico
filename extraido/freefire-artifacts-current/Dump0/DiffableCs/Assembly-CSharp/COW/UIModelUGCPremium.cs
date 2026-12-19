// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelUGCPremium : UIBaseModel, IUIModelDataChangeObserver // TypeDefIndex: 25104
{

	// Fields
	public const uint PropID_MyVipInfoChanged = 2;
	public const uint PropID_VIPControlDesc = 4;
	private static readonly string Key_First_Viper_Format; // 0x0
	private IUGCPremiumService m_ReleaseService; // 0x20
	private IUGCPremiumService m_DebugService; // 0x28
	private IUGCPremiumService m_CurrentService; // 0x30
	private UIModelMall m_ModelMall; // 0x38
	private bool m_HasRequestWorkshopSwitch; // 0x40
	[CompilerGenerated]
	private bool <EnableCraftlandBlock>k__BackingField; // 0x41

	// Properties
	public string FirstViperPrefsKey { get; }
	public bool InGame { get; }
	public bool IsDebugging { get; }
	public bool EnableCraftlandBlock { get; set; }
	public bool IsOpen { get; }
	public bool IsViper { get; }
	public bool FreeUGCRoomCard { get; }
	public AGMMMICMOLK MyVipChangeState { get; }
	public List<StoreDesc> CardStoreDescList { get; }
	public WorkshopVIPControlDesc VipControlDesc { get; }
	public bool InGameHudPremiumCenterState { get; set; }
	internal IUGCPremiumService DebugService { get; }
	internal IUGCPremiumService CurrentService { get; }

	// Methods

	// RVA: 0x45AA648 Offset: 0x45AA648 VA: 0x45AA648 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x45AA6A8 Offset: 0x45AA6A8 VA: 0x45AA6A8 Slot: 4
	public override void Init() { }

	// RVA: 0x45AA870 Offset: 0x45AA870 VA: 0x45AA870 Slot: 11
	protected override void OnCleanup() { }

	// RVA: 0x45AA8E8 Offset: 0x45AA8E8 VA: 0x45AA8E8 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x45AAA8C Offset: 0x45AAA8C VA: 0x45AAA8C
	public string get_FirstViperPrefsKey() { }

	// RVA: 0x45AABA4 Offset: 0x45AABA4 VA: 0x45AABA4
	public bool get_InGame() { }

	// RVA: 0x45AAC4C Offset: 0x45AAC4C VA: 0x45AAC4C
	public bool get_IsDebugging() { }

	[CompilerGenerated]
	// RVA: 0x45AACEC Offset: 0x45AACEC VA: 0x45AACEC
	public bool get_EnableCraftlandBlock() { }

	[CompilerGenerated]
	// RVA: 0x45AACF4 Offset: 0x45AACF4 VA: 0x45AACF4
	internal void set_EnableCraftlandBlock(bool value) { }

	// RVA: 0x45AACFC Offset: 0x45AACFC VA: 0x45AACFC
	public bool get_IsOpen() { }

	// RVA: 0x45AAEF4 Offset: 0x45AAEF4 VA: 0x45AAEF4
	public bool get_IsViper() { }

	// RVA: 0x45AB004 Offset: 0x45AB004 VA: 0x45AB004
	public bool get_FreeUGCRoomCard() { }

	// RVA: 0x45AB11C Offset: 0x45AB11C VA: 0x45AB11C
	public AGMMMICMOLK get_MyVipChangeState() { }

	// RVA: 0x45AB234 Offset: 0x45AB234 VA: 0x45AB234
	public List<StoreDesc> get_CardStoreDescList() { }

	// RVA: 0x45AB34C Offset: 0x45AB34C VA: 0x45AB34C
	public WorkshopVIPControlDesc get_VipControlDesc() { }

	// RVA: 0x45AB464 Offset: 0x45AB464 VA: 0x45AB464
	public bool get_InGameHudPremiumCenterState() { }

	// RVA: 0x45AB57C Offset: 0x45AB57C VA: 0x45AB57C
	public void set_InGameHudPremiumCenterState(bool value) { }

	// RVA: 0x45AB68C Offset: 0x45AB68C VA: 0x45AB68C
	public WorkshopVipInfo GetMyVipInfo() { }

	// RVA: 0x45AB79C Offset: 0x45AB79C VA: 0x45AB79C
	public WorkshopVipInfo GetLastMyVipInfo() { }

	// RVA: 0x45AB8B4 Offset: 0x45AB8B4 VA: 0x45AB8B4
	public void RequestUnsubscribeWorkshopMember() { }

	// RVA: 0x45AB9CC Offset: 0x45AB9CC VA: 0x45AB9CC
	public void RequestPurchase(StoreDesc storeDesc, bool enableSubscribe, EWorkshop.VIPType subscribeType, bool systemAuto = false) { }

	// RVA: 0x45ABB18 Offset: 0x45ABB18 VA: 0x45ABB18
	public void OnBuyPremiumNotify(WorkshopVipInfo info) { }

	// RVA: 0x45ABC20 Offset: 0x45ABC20 VA: 0x45ABC20
	public int GetUserGems() { }

	// RVA: 0x45ABD30 Offset: 0x45ABD30 VA: 0x45ABD30
	public uint GetStorePrice(StoreDesc storeDesc) { }

	// RVA: 0x45ABE40 Offset: 0x45ABE40 VA: 0x45ABE40
	public CSSharedItemData GetItemData(uint itemId) { }

	// RVA: 0x45ABF50 Offset: 0x45ABF50 VA: 0x45ABF50
	public string GetCDN(string key) { }

	// RVA: 0x45AC060 Offset: 0x45AC060 VA: 0x45AC060
	public CSSharedItemDataManager.ItemSubType ConvertToItemSubType(EWorkshop.VIPType vipType) { }

	// RVA: 0x45AC170 Offset: 0x45AC170 VA: 0x45AC170
	public EWorkshop.VIPType ConvertToVIPType(CSSharedItemDataManager.ItemSubType itemSubType) { }

	// RVA: 0x45AC280 Offset: 0x45AC280 VA: 0x45AC280
	public bool IsOpenSubscribe(CSSharedItemDataManager.ItemSubType cardType) { }

	// RVA: 0x45AC390 Offset: 0x45AC390 VA: 0x45AC390
	public void RequestWorkshopSwitch() { }

	// RVA: 0x45AC5DC Offset: 0x45AC5DC VA: 0x45AC5DC
	public void DebugInit(bool isViper, int gemsCount) { }

	// RVA: 0x45AC6C8 Offset: 0x45AC6C8 VA: 0x45AC6C8
	internal IUGCPremiumService get_DebugService() { }

	// RVA: 0x45AC728 Offset: 0x45AC728 VA: 0x45AC728 Slot: 14
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x45AC89C Offset: 0x45AC89C VA: 0x45AC89C Slot: 15
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x45AAE10 Offset: 0x45AAE10 VA: 0x45AAE10
	internal IUGCPremiumService get_CurrentService() { }

	// RVA: 0x45AC928 Offset: 0x45AC928 VA: 0x45AC928
	public void .ctor() { }

	// RVA: 0x45AC930 Offset: 0x45AC930 VA: 0x45AC930
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x45AC99C Offset: 0x45AC99C VA: 0x45AC99C
	private void <RequestWorkshopSwitch>b__50_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x45ACC10 Offset: 0x45ACC10 VA: 0x45ACC10
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x45ACC18 Offset: 0x45ACC18 VA: 0x45ACC18
	public void <>iFixBaseProxy_OnCleanup() { }

	// RVA: 0x45ACC20 Offset: 0x45ACC20 VA: 0x45ACC20
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
internal enum EUGCPremiumEnvironment // TypeDefIndex: 25103
{

	// Fields
	public int value__; // 0x0
	public const UIModelUGCPremium.EUGCPremiumEnvironment Release = 0;
	public const UIModelUGCPremium.EUGCPremiumEnvironment Debug = 1;
}
