// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMallV2IntimacyProfileInfoController : UIBaseController // TypeDefIndex: 17712
{

	// Fields
	private UIMallV2IntimacyProfileInfoView m_View; // 0xB0
	private Action m_InfoBtnClickCallback; // 0xB8
	private FriendInfo m_SelectFriendInfo; // 0xC0

	// Methods

	// RVA: 0x23F4138 Offset: 0x23F4138 VA: 0x23F4138
	public static ResourceID GetResourceID() { }

	// RVA: 0x23F41EC Offset: 0x23F41EC VA: 0x23F41EC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x23EBF64 Offset: 0x23EBF64 VA: 0x23EBF64
	public void SetInfoBtnClickCallback(Action callback) { }

	// RVA: 0x23F4478 Offset: 0x23F4478 VA: 0x23F4478
	public void OnInfoBtnClick() { }

	// RVA: 0x23EC238 Offset: 0x23EC238 VA: 0x23EC238
	public void SetPlayerInfo(FriendInfo friendInfo, bool force = false) { }

	// RVA: 0x23F44F4 Offset: 0x23F44F4 VA: 0x23F44F4
	public void RefreshPlayerInfoView() { }

	[IDTag(1)]
	// RVA: 0x23F4B5C Offset: 0x23F4B5C VA: 0x23F4B5C
	private void UpdateBanner(uint bannerId) { }

	[IDTag(0)]
	// RVA: 0x23F4C68 Offset: 0x23F4C68 VA: 0x23F4C68
	private void UpdateBanner(BannerData bannerData) { }

	[IDTag(1)]
	// RVA: 0x23F4A00 Offset: 0x23F4A00 VA: 0x23F4A00
	private void UpdateHeadPic(uint iid, ulong accountId, string externalIcon, EAccount.ExternalIconStatus externalIconStatus, EAccount.ExternalIconShowType externalIconShowType) { }

	[IDTag(0)]
	// RVA: 0x23F4E10 Offset: 0x23F4E10 VA: 0x23F4E10
	private void UpdateHeadPic(HeadPicData data) { }

	[IDTag(2)]
	// RVA: 0x23F4F38 Offset: 0x23F4F38 VA: 0x23F4F38
	public void RefreshPlayerIntimacyValue(uint giftCommodityID, bool isPrimeGift, uint count = 1) { }

	[IDTag(1)]
	// RVA: 0x23F50B0 Offset: 0x23F50B0 VA: 0x23F50B0
	public void RefreshPlayerIntimacyValue(GiftItem giftItem, bool isPrimeGift, uint count = 1) { }

	[IDTag(3)]
	// RVA: 0x23F5358 Offset: 0x23F5358 VA: 0x23F5358
	public void RefreshPlayerIntimacyValue(uint addValue) { }

	[IDTag(0)]
	// RVA: 0x23F489C Offset: 0x23F489C VA: 0x23F489C
	public void RefreshPlayerIntimacyValue(bool forceUpdate = false) { }

	// RVA: 0x23F5544 Offset: 0x23F5544 VA: 0x23F5544
	public void .ctor() { }

	// RVA: 0x23F55CC Offset: 0x23F55CC VA: 0x23F55CC
	public void <>iFixBaseProxy_OnUIInit() { }
}
