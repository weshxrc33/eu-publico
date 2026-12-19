// Dll : Assembly-CSharp.dll
// Namespace: COW
internal abstract class UGCPremiumServiceBase : IUGCPremiumService // TypeDefIndex: 25097
{

	// Fields
	protected const string Key_First_Viper_Format = "ugc_premium_first_viper_{0}";
	protected CSSharedItemDataManager.ItemSubType[] m_VipCardTypes; // 0x10
	protected Dictionary<int, int> m_VIPTypeToItemType; // 0x18
	private bool m_HasRequestVipControlDesc; // 0x20
	protected List<StoreDesc> m_CardStoreDescList; // 0x28
	protected List<CSSharedItemData> m_CardItemDataList; // 0x30
	protected List<WorkshopVIPCDN> m_CDNList; // 0x38
	protected WorkshopVipInfo m_MyVipInfo; // 0x40
	protected WorkshopVipInfo m_LastMyVipInfo; // 0x48
	protected WorkshopVIPControlDesc m_VipControlDesc; // 0x50
	protected AGMMMICMOLK m_MyVipChangeState; // 0x58
	protected bool m_IsViper; // 0x5C
	protected bool m_InGameHudPremiumCenterState; // 0x5D

	// Properties
	public abstract bool IsOpen { get; set; }
	public abstract bool IsViper { get; }
	public abstract bool FreeUGCRoomCard { get; }
	public abstract List<StoreDesc> CardStoreDescList { get; }
	public AGMMMICMOLK MyVipChangeState { get; set; }
	public WorkshopVIPControlDesc VipControlDesc { get; }
	public bool InGameHudPremiumCenterState { get; set; }

	// Methods

	//  Slot: 27
	public abstract bool get_IsOpen();

	//  Slot: 28
	public abstract void set_IsOpen(bool value);

	//  Slot: 29
	public abstract bool get_IsViper();

	//  Slot: 30
	public abstract bool get_FreeUGCRoomCard();

	//  Slot: 31
	public abstract List<StoreDesc> get_CardStoreDescList();

	//  Slot: 32
	public abstract WorkshopVipInfo GetMyVipInfo();

	//  Slot: 33
	public abstract WorkshopVipInfo GetLastMyVipInfo();

	//  Slot: 34
	public abstract void RequestUnsubscribeWorkshopMember();

	//  Slot: 35
	public abstract void RequestPurchase(StoreDesc storeDesc, bool enableSubscribe, EWorkshop.VIPType subscribeType, bool systemAuto = false);

	//  Slot: 36
	public abstract bool TryRequestRenewWorkshopMember();

	//  Slot: 37
	public abstract void OnBuyPremiumNotify(WorkshopVipInfo info);

	//  Slot: 38
	public abstract int GetUserGems();

	//  Slot: 39
	public abstract uint GetStorePrice(StoreDesc storeDesc);

	// RVA: 0x45A5888 Offset: 0x45A5888 VA: 0x45A5888 Slot: 40
	protected virtual void UpdateCardStoreDescList() { }

	// RVA: 0x45A58E4 Offset: 0x45A58E4 VA: 0x45A58E4 Slot: 41
	public virtual void Clearup() { }

	// RVA: 0x45A59F8 Offset: 0x45A59F8 VA: 0x45A59F8 Slot: 8
	public AGMMMICMOLK get_MyVipChangeState() { }

	// RVA: 0x45A5B40 Offset: 0x45A5B40 VA: 0x45A5B40
	protected void set_MyVipChangeState(AGMMMICMOLK value) { }

	// RVA: 0x45A5D60 Offset: 0x45A5D60 VA: 0x45A5D60 Slot: 10
	public WorkshopVIPControlDesc get_VipControlDesc() { }

	// RVA: 0x45A604C Offset: 0x45A604C VA: 0x45A604C Slot: 11
	public bool get_InGameHudPremiumCenterState() { }

	// RVA: 0x45A60AC Offset: 0x45A60AC VA: 0x45A60AC Slot: 12
	public void set_InGameHudPremiumCenterState(bool value) { }

	// RVA: 0x45A6248 Offset: 0x45A6248 VA: 0x45A6248 Slot: 21
	public CSSharedItemData GetItemData(uint itemId) { }

	// RVA: 0x45A6400 Offset: 0x45A6400 VA: 0x45A6400 Slot: 22
	public string GetCDN(string key) { }

	// RVA: 0x45A6850 Offset: 0x45A6850 VA: 0x45A6850 Slot: 23
	public CSSharedItemDataManager.ItemSubType ConvertToItemSubType(EWorkshop.VIPType vipType) { }

	// RVA: 0x45A68F8 Offset: 0x45A68F8 VA: 0x45A68F8 Slot: 24
	public EWorkshop.VIPType ConvertToVIPType(CSSharedItemDataManager.ItemSubType itemSubType) { }

	// RVA: 0x45A6AB8 Offset: 0x45A6AB8 VA: 0x45A6AB8 Slot: 25
	public bool IsOpenSubscribe(CSSharedItemDataManager.ItemSubType cardType) { }

	// RVA: 0x45A5AC4 Offset: 0x45A5AC4 VA: 0x45A5AC4
	protected bool CheckMyVipExpireTime() { }

	// RVA: 0x45A6BD4 Offset: 0x45A6BD4 VA: 0x45A6BD4
	protected bool CheckVipExpireTime(long startTime, long endTime) { }

	// RVA: 0x45A5DF8 Offset: 0x45A5DF8 VA: 0x45A5DF8
	protected void RequestWorkshopMemberDesc(Action callback) { }

	// RVA: 0x45A6CA0 Offset: 0x45A6CA0 VA: 0x45A6CA0
	protected void NotifyDataChanged(uint propID, object[] param) { }

	// RVA: 0x45A6D90 Offset: 0x45A6D90 VA: 0x45A6D90
	protected void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass41_0 // TypeDefIndex: 25095
{

	// Fields
	public string key; // 0x10

	// Methods

	// RVA: 0x45A6848 Offset: 0x45A6848 VA: 0x45A6848
	public void .ctor() { }

	// RVA: 0x45A6F74 Offset: 0x45A6F74 VA: 0x45A6F74
	internal bool <GetCDN>b__0(WorkshopVIPCDN x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass47_0 // TypeDefIndex: 25096
{

	// Fields
	public UGCPremiumServiceBase <>4__this; // 0x10
	public Action callback; // 0x18

	// Methods

	// RVA: 0x45A6C98 Offset: 0x45A6C98 VA: 0x45A6C98
	public void .ctor() { }

	// RVA: 0x45A6F98 Offset: 0x45A6F98 VA: 0x45A6F98
	internal void <RequestWorkshopMemberDesc>b__0(HttpErrorCode errorCode, object res) { }
}
