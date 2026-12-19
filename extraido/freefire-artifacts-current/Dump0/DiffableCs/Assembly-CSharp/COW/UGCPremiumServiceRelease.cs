// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UGCPremiumServiceRelease : UGCPremiumServiceBase // TypeDefIndex: 25102
{

	// Fields
	private UIModelMall m_ModelMall; // 0x60
	private bool m_IsOpen; // 0x68
	private bool m_HasAddAssist; // 0x69
	private bool m_NeedCheckAutoBuy; // 0x6A

	// Properties
	public override bool IsOpen { get; set; }
	public override bool IsViper { get; }
	public override bool FreeUGCRoomCard { get; }
	public override List<StoreDesc> CardStoreDescList { get; }

	// Methods

	// RVA: 0x45A80D4 Offset: 0x45A80D4 VA: 0x45A80D4
	public void .ctor() { }

	// RVA: 0x45A8168 Offset: 0x45A8168 VA: 0x45A8168 Slot: 27
	public override bool get_IsOpen() { }

	// RVA: 0x45A81C8 Offset: 0x45A81C8 VA: 0x45A81C8 Slot: 28
	public override void set_IsOpen(bool value) { }

	// RVA: 0x45A8398 Offset: 0x45A8398 VA: 0x45A8398 Slot: 29
	public override bool get_IsViper() { }

	// RVA: 0x45A8434 Offset: 0x45A8434 VA: 0x45A8434 Slot: 30
	public override bool get_FreeUGCRoomCard() { }

	// RVA: 0x45A84A8 Offset: 0x45A84A8 VA: 0x45A84A8 Slot: 31
	public override List<StoreDesc> get_CardStoreDescList() { }

	// RVA: 0x45A8560 Offset: 0x45A8560 VA: 0x45A8560 Slot: 41
	public override void Clearup() { }

	// RVA: 0x45A85C8 Offset: 0x45A85C8 VA: 0x45A85C8 Slot: 32
	public override WorkshopVipInfo GetMyVipInfo() { }

	// RVA: 0x45A8628 Offset: 0x45A8628 VA: 0x45A8628 Slot: 33
	public override WorkshopVipInfo GetLastMyVipInfo() { }

	// RVA: 0x45A8244 Offset: 0x45A8244 VA: 0x45A8244
	private void RequestUGCPremiumInfoInLobby() { }

	// RVA: 0x45A88E8 Offset: 0x45A88E8 VA: 0x45A88E8 Slot: 34
	public override void RequestUnsubscribeWorkshopMember() { }

	// RVA: 0x45A8AD4 Offset: 0x45A8AD4 VA: 0x45A8AD4 Slot: 35
	public override void RequestPurchase(StoreDesc storeDesc, bool enableSubscribe, EWorkshop.VIPType subscribeType, bool systemAuto = false) { }

	// RVA: 0x45A8C84 Offset: 0x45A8C84 VA: 0x45A8C84 Slot: 36
	public override bool TryRequestRenewWorkshopMember() { }

	// RVA: 0x45A9250 Offset: 0x45A9250 VA: 0x45A9250 Slot: 37
	public override void OnBuyPremiumNotify(WorkshopVipInfo info) { }

	// RVA: 0x45A95F8 Offset: 0x45A95F8 VA: 0x45A95F8 Slot: 38
	public override int GetUserGems() { }

	// RVA: 0x45A96AC Offset: 0x45A96AC VA: 0x45A96AC Slot: 39
	public override uint GetStorePrice(StoreDesc storeDesc) { }

	// RVA: 0x45A8688 Offset: 0x45A8688 VA: 0x45A8688
	private void RequestGetWorkshopViperInfo(bool force = false, Action callback) { }

	// RVA: 0x45A9798 Offset: 0x45A9798 VA: 0x45A9798 Slot: 40
	protected override void UpdateCardStoreDescList() { }

	// RVA: 0x45A9FD4 Offset: 0x45A9FD4 VA: 0x45A9FD4
	private void AddAssist(WorkshopVipInfo vip_info) { }

	[CompilerGenerated]
	// RVA: 0x45AA1E4 Offset: 0x45AA1E4 VA: 0x45AA1E4
	private void <RequestUGCPremiumInfoInLobby>b__17_0() { }

	[CompilerGenerated]
	// RVA: 0x45AA218 Offset: 0x45AA218 VA: 0x45AA218
	private void <RequestUGCPremiumInfoInLobby>b__17_1() { }

	[CompilerGenerated]
	// RVA: 0x45AA24C Offset: 0x45AA24C VA: 0x45AA24C
	private void <RequestUnsubscribeWorkshopMember>b__18_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x45AA2D0 Offset: 0x45AA2D0 VA: 0x45AA2D0
	public void <>iFixBaseProxy_Clearup() { }

	// RVA: 0x45AA2D4 Offset: 0x45AA2D4 VA: 0x45AA2D4
	public void <>iFixBaseProxy_UpdateCardStoreDescList() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25099
{

	// Fields
	public static readonly UGCPremiumServiceRelease.<>c <>9; // 0x0
	public static Comparison<CSSharedItemData> <>9__25_0; // 0x8

	// Methods

	// RVA: 0x45AA330 Offset: 0x45AA330 VA: 0x45AA330
	private static void .cctor() { }

	// RVA: 0x45AA394 Offset: 0x45AA394 VA: 0x45AA394
	public void .ctor() { }

	// RVA: 0x45AA39C Offset: 0x45AA39C VA: 0x45AA39C
	internal int <UpdateCardStoreDescList>b__25_0(CSSharedItemData x, CSSharedItemData y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 25100
{

	// Fields
	public bool enableSubscribe; // 0x10
	public EWorkshop.VIPType subscribeType; // 0x14
	public bool systemAuto; // 0x18

	// Methods

	// RVA: 0x45A8C7C Offset: 0x45A8C7C VA: 0x45A8C7C
	public void .ctor() { }

	// RVA: 0x45AA3F8 Offset: 0x45AA3F8 VA: 0x45AA3F8
	internal void <RequestPurchase>b__0(CSPurchaseReq req) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass24_0 // TypeDefIndex: 25101
{

	// Fields
	public UGCPremiumServiceRelease <>4__this; // 0x10
	public Action callback; // 0x18

	// Methods

	// RVA: 0x45A9790 Offset: 0x45A9790 VA: 0x45A9790
	public void .ctor() { }

	// RVA: 0x45AA514 Offset: 0x45AA514 VA: 0x45AA514
	internal void <RequestGetWorkshopViperInfo>b__0(HttpErrorCode errorCode, object res) { }
}
