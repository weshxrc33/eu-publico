// Dll : Assembly-CSharp.dll
// Namespace: COW
internal interface IUGCPremiumService // TypeDefIndex: 25094
{

	// Properties
	public abstract bool IsOpen { get; set; }
	public abstract bool IsViper { get; }
	public abstract bool FreeUGCRoomCard { get; }
	public abstract AGMMMICMOLK MyVipChangeState { get; }
	public abstract List<StoreDesc> CardStoreDescList { get; }
	public abstract WorkshopVIPControlDesc VipControlDesc { get; }
	public abstract bool InGameHudPremiumCenterState { get; set; }

	// Methods

	//  Slot: 0
	public abstract bool get_IsOpen();

	//  Slot: 1
	public abstract void set_IsOpen(bool value);

	//  Slot: 2
	public abstract bool get_IsViper();

	//  Slot: 3
	public abstract bool get_FreeUGCRoomCard();

	//  Slot: 4
	public abstract AGMMMICMOLK get_MyVipChangeState();

	//  Slot: 5
	public abstract List<StoreDesc> get_CardStoreDescList();

	//  Slot: 6
	public abstract WorkshopVIPControlDesc get_VipControlDesc();

	//  Slot: 7
	public abstract bool get_InGameHudPremiumCenterState();

	//  Slot: 8
	public abstract void set_InGameHudPremiumCenterState(bool value);

	//  Slot: 9
	public abstract WorkshopVipInfo GetMyVipInfo();

	//  Slot: 10
	public abstract WorkshopVipInfo GetLastMyVipInfo();

	//  Slot: 11
	public abstract void RequestUnsubscribeWorkshopMember();

	//  Slot: 12
	public abstract void RequestPurchase(StoreDesc storeDesc, bool enableSubscribe, EWorkshop.VIPType subscribeType, bool systemAuto = false);

	//  Slot: 13
	public abstract bool TryRequestRenewWorkshopMember();

	//  Slot: 14
	public abstract void OnBuyPremiumNotify(WorkshopVipInfo info);

	//  Slot: 15
	public abstract int GetUserGems();

	//  Slot: 16
	public abstract uint GetStorePrice(StoreDesc storeDesc);

	//  Slot: 17
	public abstract CSSharedItemData GetItemData(uint itemId);

	//  Slot: 18
	public abstract string GetCDN(string key);

	//  Slot: 19
	public abstract CSSharedItemDataManager.ItemSubType ConvertToItemSubType(EWorkshop.VIPType vipType);

	//  Slot: 20
	public abstract EWorkshop.VIPType ConvertToVIPType(CSSharedItemDataManager.ItemSubType itemSubType);

	//  Slot: 21
	public abstract bool IsOpenSubscribe(CSSharedItemDataManager.ItemSubType cardType);

	//  Slot: 22
	public abstract void Clearup();
}
