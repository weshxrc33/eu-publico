// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelEvoPass : UIBaseModel // TypeDefIndex: 25859
{

	// Fields
	public const uint PropID_EvoPassPurchaseSuccess = 2;
	public const uint PropID_EvoPassSubscriptionBonusUpdate = 4;
	public const uint PropID_EvoPassSubscriptionDone = 8;
	public const uint PropID_EvoPassModelStateChange = 16;
	public const uint PropID_EvoPassOnProductUpdate = 32;
	public const uint PropID_EvoPassGetDesc = 64;
	public const uint PropID_EvoPassGetInfo = 128;
	public const uint PropID_EvoPassGetInfoLate = 256;
	public ulong EvoPassExpireTime; // 0x20
	public List<uint> PrivilegePetList; // 0x28
	public List<uint> PrivilegeAvatarList; // 0x30
	public List<uint> PrivilegeWeaponSkinList; // 0x38
	public bool HasFirstSubscribeBonus; // 0x40
	public bool HasRequestEvoInfo; // 0x41
	public int EnumPrivilegeIDCount; // 0x44
	public const uint EVO_ACESS_ITEM_ID = 281105776;
	public Dictionary<uint, MembershipDesc> EvoPassDescDic; // 0x48
	public Dictionary<uint, ClientEvoPassData> EvoPassType2DataDic; // 0x50
	private Dictionary<uint, string> PrivilegeID2TitleKey; // 0x58
	private Dictionary<uint, int> PrivilegeID2DataIndex; // 0x60
	private WaitingResponseHandler m_WaitingHandlerResponse; // 0x68
	private Empty m_EmptyReq; // 0x70
	private CSGetMembershipDescRes m_EvoPassDesc; // 0x78
	public MembershipBigAwardDesc CurBigAward; // 0x80
	public MembershipBigAwardDesc NextBigAward; // 0x88
	public List<MembershipAwardDesc> PrivilegeList; // 0x90
	[CompilerGenerated]
	private EMemberShipModelState <CurrentModelState>k__BackingField; // 0x98
	[CompilerGenerated]
	private EMemberShipBackEndNotifyState <CurrentPurchaseState>k__BackingField; // 0x9C
	private bool m_ShouldDelayEvoPassReward; // 0xA0
	private bool m_HasPendingEvoPassReward; // 0xA1
	private List<MembershipBigAwardDesc> BigReward; // 0xA8
	private string EvoPassBigAwardPlayerPrefKey; // 0xB0
	private string EvoPassExpirePlayerPrefKey; // 0xB8
	private string EvoPassNewPlayerPrefKey; // 0xC0
	public bool RenewEvoPass; // 0xC8

	// Properties
	public CSGetMembershipDescRes EvoPassDesc { get; }
	public EMemberShipModelState CurrentModelState { get; set; }
	public EMemberShipBackEndNotifyState CurrentPurchaseState { get; set; }
	public bool EvoGunVip { get; }
	public bool ShouldDelayEvoPassReward { get; set; }
	public bool HasPendingEvoPassReward { get; set; }
	private int SubscriptionEvoPassSwitch { get; }

	// Methods

	// RVA: 0x47F94B0 Offset: 0x47F94B0 VA: 0x47F94B0
	public bool GetEvoPassIsOpen() { }

	// RVA: 0x47F953C Offset: 0x47F953C VA: 0x47F953C
	public bool IsMembershipSwitchOn() { }

	// RVA: 0x47F95C0 Offset: 0x47F95C0 VA: 0x47F95C0
	public bool IsMembershipPurchaseSwitchOn() { }

	// RVA: 0x47F9644 Offset: 0x47F9644 VA: 0x47F9644
	public bool ShouldShowEvoPassEntry() { }

	// RVA: 0x47F981C Offset: 0x47F981C VA: 0x47F981C
	public CSGetMembershipDescRes get_EvoPassDesc() { }

	[CompilerGenerated]
	// RVA: 0x47F987C Offset: 0x47F987C VA: 0x47F987C
	public EMemberShipModelState get_CurrentModelState() { }

	[CompilerGenerated]
	// RVA: 0x47F9884 Offset: 0x47F9884 VA: 0x47F9884
	private void set_CurrentModelState(EMemberShipModelState value) { }

	[CompilerGenerated]
	// RVA: 0x47F988C Offset: 0x47F988C VA: 0x47F988C
	public EMemberShipBackEndNotifyState get_CurrentPurchaseState() { }

	[CompilerGenerated]
	// RVA: 0x47F9894 Offset: 0x47F9894 VA: 0x47F9894
	private void set_CurrentPurchaseState(EMemberShipBackEndNotifyState value) { }

	// RVA: 0x47F9708 Offset: 0x47F9708 VA: 0x47F9708
	public bool get_EvoGunVip() { }

	// RVA: 0x47F989C Offset: 0x47F989C VA: 0x47F989C Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x47F98FC Offset: 0x47F98FC VA: 0x47F98FC
	public bool get_ShouldDelayEvoPassReward() { }

	// RVA: 0x47F9954 Offset: 0x47F9954 VA: 0x47F9954
	public void set_ShouldDelayEvoPassReward(bool value) { }

	// RVA: 0x47F99B4 Offset: 0x47F99B4 VA: 0x47F99B4
	public bool get_HasPendingEvoPassReward() { }

	// RVA: 0x47F9A0C Offset: 0x47F9A0C VA: 0x47F9A0C
	public void set_HasPendingEvoPassReward(bool value) { }

	// RVA: 0x47F9A6C Offset: 0x47F9A6C VA: 0x47F9A6C
	public void ClearEvoPassCache() { }

	// RVA: 0x47F9B40 Offset: 0x47F9B40 VA: 0x47F9B40 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x47FA088 Offset: 0x47FA088 VA: 0x47FA088
	public void InitAfterLogin() { }

	// RVA: 0x47FA200 Offset: 0x47FA200 VA: 0x47FA200
	public ClientEvoPassData GetEvoPassDataByType(EVipCard.MembershipRebateType evoPassType) { }

	// RVA: 0x47FA2C4 Offset: 0x47FA2C4 VA: 0x47FA2C4
	public string GetPrivilegeKey(uint id) { }

	// RVA: 0x47FA388 Offset: 0x47FA388 VA: 0x47FA388
	public void PurchaseEvoPass(EVipCard.MembershipRebateType evoPassType, bool subscribe) { }

	// RVA: 0x47FB468 Offset: 0x47FB468 VA: 0x47FB468
	public bool CanDisplaySubscription(EVipCard.MembershipRebateType evoPassType) { }

	// RVA: 0x47FB8B4 Offset: 0x47FB8B4 VA: 0x47FB8B4
	public bool IsEvoPassActive() { }

	// RVA: 0x47FB924 Offset: 0x47FB924 VA: 0x47FB924
	public bool ContainsAvatar(uint id) { }

	// RVA: 0x47FB9CC Offset: 0x47FB9CC VA: 0x47FB9CC
	public bool ContainsPet(uint id) { }

	// RVA: 0x47FBA74 Offset: 0x47FBA74 VA: 0x47FBA74
	public void RequestEvoPassDesc(LoadingType loadingType = 0, HttpManager.Priority priority = 0, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x47FBE00 Offset: 0x47FBE00 VA: 0x47FBE00
	public void RequestEvoPassInfo(uint httpOption = 0, bool isBackEndNotify = false, bool getSlotsInfo = false, HttpManager.Priority priority = 0, HttpManager.EHttpChannel channel = 0, bool sendImmediately = false) { }

	// RVA: 0x47FC120 Offset: 0x47FC120 VA: 0x47FC120
	public void RequestPurchaseEvoPass(uint rebateId, uint gemsPrice) { }

	// RVA: 0x47FC55C Offset: 0x47FC55C VA: 0x47FC55C
	private void InitEvoWeaponDataToAssist(CSGetMembershipInfoRes info) { }

	// RVA: 0x47FC7A0 Offset: 0x47FC7A0 VA: 0x47FC7A0
	private void ProcessEvoPassDescRes(CSGetMembershipDescRes res) { }

	// RVA: 0x47FD7E8 Offset: 0x47FD7E8 VA: 0x47FD7E8
	public void RefreshBigReward() { }

	// RVA: 0x47FDB6C Offset: 0x47FDB6C VA: 0x47FDB6C
	private void SyncLocalMembershipStateToProfile() { }

	// RVA: 0x47FDC30 Offset: 0x47FDC30 VA: 0x47FDC30
	private void ProcessEvoPassInfoRes(CSGetMembershipInfoRes res) { }

	// RVA: 0x47FDFCC Offset: 0x47FDFCC VA: 0x47FDFCC
	public void OnBackEndNotifyPurchased() { }

	// RVA: 0x47FB78C Offset: 0x47FB78C VA: 0x47FB78C
	private int get_SubscriptionEvoPassSwitch() { }

	// RVA: 0x47FB290 Offset: 0x47FB290 VA: 0x47FB290
	private bool SupportSubscription(EVipCard.MembershipRebateType evoPassType) { }

	// RVA: 0x47FE31C Offset: 0x47FE31C VA: 0x47FE31C
	private void OnGOPNotifyPurchased(string productIdentifier, int rebateId) { }

	// RVA: 0x47FE450 Offset: 0x47FE450 VA: 0x47FE450
	private void OnSubscribed(string productIdentifier) { }

	// RVA: 0x47F9EF4 Offset: 0x47F9EF4 VA: 0x47F9EF4
	private void ChangeBackEndNotifyState(EMemberShipBackEndNotifyState nextState) { }

	// RVA: 0x47F9CFC Offset: 0x47F9CFC VA: 0x47F9CFC
	private void ChangeModelState(EMemberShipModelState nextState, object[] data) { }

	// RVA: 0x47FEB40 Offset: 0x47FEB40 VA: 0x47FEB40
	private void OnProductAndRebateOptionsUpdate() { }

	// RVA: 0x47FCF3C Offset: 0x47FCF3C VA: 0x47FCF3C
	private void RegisterProductAndRebateIDs() { }

	// RVA: 0x47FEC3C Offset: 0x47FEC3C VA: 0x47FEC3C
	public void UpdateEvoPassProducts() { }

	// RVA: 0x47FEE5C Offset: 0x47FEE5C VA: 0x47FEE5C
	public bool CheckIsEvoPassItem(uint id) { }

	// RVA: 0x47FEF3C Offset: 0x47FEF3C VA: 0x47FEF3C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x47FF3D8 Offset: 0x47FF3D8 VA: 0x47FF3D8
	private void <OnSubscribed>b__79_0(string product_identifier) { }

	// RVA: 0x47FF49C Offset: 0x47FF49C VA: 0x47FF49C
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class EvoPassDelegate : PayUtility.PaymentDelegate // TypeDefIndex: 25855
{

	// Fields
	private static UIModelEvoPass.EvoPassDelegate _I; // 0x0
	private string LastSubscribedProductIdentifier; // 0x38

	// Properties
	public static UIModelEvoPass.EvoPassDelegate I { get; }
	public override string Name { get; }

	// Methods

	// RVA: 0x47FA138 Offset: 0x47FA138 VA: 0x47FA138
	public static UIModelEvoPass.EvoPassDelegate get_I() { }

	// RVA: 0x47FF4AC Offset: 0x47FF4AC VA: 0x47FF4AC Slot: 4
	public override string get_Name() { }

	// RVA: 0x47FF534 Offset: 0x47FF534 VA: 0x47FF534 Slot: 22
	public override PayUtility.PaymentDelegate.ProductPurchasedReaction OnProductPurchased(string reason, PayUtility.PaymentDelegate.ProductPurchasedResult result, string productIdentifier, long rebateId, int quantity) { }

	// RVA: 0x47FF844 Offset: 0x47FF844 VA: 0x47FF844 Slot: 25
	public override void OnPurchasing(string reason, bool willPurchase, string productIdentifier, long rebateId, bool isEvent, long eventId) { }

	// RVA: 0x47FFB08 Offset: 0x47FFB08 VA: 0x47FFB08 Slot: 19
	public override void OnProductsUpdated(string task, bool result, string[] productIdentifiers) { }

	// RVA: 0x47FFD84 Offset: 0x47FFD84 VA: 0x47FFD84 Slot: 21
	public override void OnRebateOptionsUpdated(string reason, bool result, long[] rebateIds) { }

	// RVA: 0x47FF4A4 Offset: 0x47FF4A4 VA: 0x47FF4A4
	public void .ctor() { }

	// RVA: 0x47FFFA8 Offset: 0x47FFFA8 VA: 0x47FFFA8
	public PayUtility.PaymentDelegate.ProductPurchasedReaction <>iFixBaseProxy_OnProductPurchased(string P0, PayUtility.PaymentDelegate.ProductPurchasedResult P1, string P2, long P3, int P4) { }

	// RVA: 0x47FFFB0 Offset: 0x47FFFB0 VA: 0x47FFFB0
	public void <>iFixBaseProxy_OnPurchasing(string P0, bool P1, string P2, long P3, bool P4, long P5) { }

	// RVA: 0x47FFFB8 Offset: 0x47FFFB8 VA: 0x47FFFB8
	public void <>iFixBaseProxy_OnProductsUpdated(string P0, bool P1, string[] P2) { }

	// RVA: 0x47FFFC0 Offset: 0x47FFFC0 VA: 0x47FFFC0
	public void <>iFixBaseProxy_OnRebateOptionsUpdated(string P0, bool P1, long[] P2) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25856
{

	// Fields
	public static readonly UIModelEvoPass.<>c <>9; // 0x0
	public static Action<HttpErrorCode, object> <>9__63_0; // 0x8

	// Methods

	// RVA: 0x47FFFC8 Offset: 0x47FFFC8 VA: 0x47FFFC8
	private static void .cctor() { }

	// RVA: 0x480002C Offset: 0x480002C VA: 0x480002C
	public void .ctor() { }

	// RVA: 0x4800034 Offset: 0x4800034 VA: 0x4800034
	internal void <RequestPurchaseEvoPass>b__63_0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass61_0 // TypeDefIndex: 25857
{

	// Fields
	public UIModelEvoPass <>4__this; // 0x10
	public HttpManager.EHttpChannel channel; // 0x18
	public string cmd; // 0x20

	// Methods

	// RVA: 0x47FBDF8 Offset: 0x47FBDF8 VA: 0x47FBDF8
	public void .ctor() { }

	// RVA: 0x48000B4 Offset: 0x48000B4 VA: 0x48000B4
	internal void <RequestEvoPassDesc>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass62_0 // TypeDefIndex: 25858
{

	// Fields
	public UIModelEvoPass <>4__this; // 0x10
	public bool isBackEndNotify; // 0x18
	public bool isExpired; // 0x19
	public string cmd; // 0x20

	// Methods

	// RVA: 0x47FC118 Offset: 0x47FC118 VA: 0x47FC118
	public void .ctor() { }

	// RVA: 0x48001F0 Offset: 0x48001F0 VA: 0x48001F0
	internal void <RequestEvoPassInfo>b__0(HttpErrorCode errorCode, object res) { }
}
