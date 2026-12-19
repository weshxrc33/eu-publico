// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UGCPremiumServiceDebug : UGCPremiumServiceBase // TypeDefIndex: 25098
{

	// Fields
	private bool m_IsOpen; // 0x5E
	private const long ONE_DAY_SECONDS = 86400;
	private int m_GemsCount; // 0x60
	private List<StoreDesc> m_StoreDescList; // 0x68

	// Properties
	public override bool IsOpen { get; set; }
	public override bool IsViper { get; }
	public override bool FreeUGCRoomCard { get; }
	public override List<StoreDesc> CardStoreDescList { get; }

	// Methods

	// RVA: 0x45A70BC Offset: 0x45A70BC VA: 0x45A70BC
	public void .ctor() { }

	// RVA: 0x45A714C Offset: 0x45A714C VA: 0x45A714C
	public void InitDebugData(bool isViper, int gemsCount) { }

	// RVA: 0x45A75E0 Offset: 0x45A75E0 VA: 0x45A75E0 Slot: 27
	public override bool get_IsOpen() { }

	// RVA: 0x45A7640 Offset: 0x45A7640 VA: 0x45A7640 Slot: 28
	public override void set_IsOpen(bool value) { }

	// RVA: 0x45A76AC Offset: 0x45A76AC VA: 0x45A76AC Slot: 29
	public override bool get_IsViper() { }

	// RVA: 0x45A770C Offset: 0x45A770C VA: 0x45A770C Slot: 30
	public override bool get_FreeUGCRoomCard() { }

	// RVA: 0x45A7780 Offset: 0x45A7780 VA: 0x45A7780 Slot: 31
	public override List<StoreDesc> get_CardStoreDescList() { }

	// RVA: 0x45A7834 Offset: 0x45A7834 VA: 0x45A7834 Slot: 32
	public override WorkshopVipInfo GetMyVipInfo() { }

	// RVA: 0x45A7894 Offset: 0x45A7894 VA: 0x45A7894 Slot: 33
	public override WorkshopVipInfo GetLastMyVipInfo() { }

	// RVA: 0x45A78F4 Offset: 0x45A78F4 VA: 0x45A78F4 Slot: 34
	public override void RequestUnsubscribeWorkshopMember() { }

	// RVA: 0x45A79A4 Offset: 0x45A79A4 VA: 0x45A79A4 Slot: 35
	public override void RequestPurchase(StoreDesc storeDesc, bool enableSubscribe, EWorkshop.VIPType subscribeType, bool systemAuto = false) { }

	// RVA: 0x45A7CB8 Offset: 0x45A7CB8 VA: 0x45A7CB8 Slot: 36
	public override bool TryRequestRenewWorkshopMember() { }

	// RVA: 0x45A7D14 Offset: 0x45A7D14 VA: 0x45A7D14 Slot: 37
	public override void OnBuyPremiumNotify(WorkshopVipInfo info) { }

	// RVA: 0x45A7FF8 Offset: 0x45A7FF8 VA: 0x45A7FF8 Slot: 38
	public override int GetUserGems() { }

	// RVA: 0x45A8058 Offset: 0x45A8058 VA: 0x45A8058 Slot: 39
	public override uint GetStorePrice(StoreDesc storeDesc) { }
}
