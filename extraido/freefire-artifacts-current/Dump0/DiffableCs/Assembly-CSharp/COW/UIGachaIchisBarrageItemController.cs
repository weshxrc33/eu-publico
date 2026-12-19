// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaIchisBarrageItemController : UIBarrageItemBaseController // TypeDefIndex: 17097
{

	// Fields
	private const string BIG_PRIZE_VFX_RES_ID = "UIFX_Ichis_Normal_BigPrize";
	private const string NORMAL_PRIZE_VFX_RES_ID = "UIFX_Ichis_Normal_Prize";
	private UIGachaIchisBarrageItemView m_View; // 0xB0
	private UIModelIchis m_ModelIchis; // 0xB8
	private UIModelFriends m_ModelFriends; // 0xC0
	private ulong m_AccountId; // 0xC8
	private uint m_ChestId; // 0xD0
	private ResourceID m_BigPrizeVFXResourceID; // 0xD4
	private ResourceID m_NormalPrizeVFXResourceID; // 0xD8

	// Methods

	// RVA: 0x209B94C Offset: 0x209B94C VA: 0x209B94C
	public static ResourceID GetResourceID() { }

	// RVA: 0x209BA00 Offset: 0x209BA00 VA: 0x209BA00 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x209BEB0 Offset: 0x209BEB0 VA: 0x209BEB0 Slot: 56
	public override bool SetBarrageData(BarrageData data) { }

	// RVA: 0x209C2B8 Offset: 0x209C2B8 VA: 0x209C2B8
	private void OnBarrageBtnClick() { }

	// RVA: 0x209C4BC Offset: 0x209C4BC VA: 0x209C4BC Slot: 57
	public override void OnReachDestination() { }

	// RVA: 0x209C60C Offset: 0x209C60C VA: 0x209C60C Slot: 40
	public override void Hide() { }

	// RVA: 0x209C048 Offset: 0x209C048 VA: 0x209C048
	private void FetchAndSetAccountInfo(ulong accountId, ESharedGacha.RareType tier) { }

	// RVA: 0x209CA90 Offset: 0x209CA90 VA: 0x209CA90
	private void SetDefaultHeadIcon(ulong accountId) { }

	// RVA: 0x209CB4C Offset: 0x209CB4C VA: 0x209CB4C
	private void SetHeadIcon(ulong accountId, AccountInfoBasic accountInfo) { }

	// RVA: 0x209C680 Offset: 0x209C680 VA: 0x209C680
	private void ApplyHeadPic(ulong currentAccountId, uint headPicId, ulong dataAccountId, string externalIcon, EAccount.ExternalIconStatus iconStatus, EAccount.ExternalIconShowType iconShowType) { }

	// RVA: 0x209CF1C Offset: 0x209CF1C VA: 0x209CF1C
	private void OnAvatarAsyncReady(ulong accountId, bool success) { }

	// RVA: 0x209CC60 Offset: 0x209CC60 VA: 0x209CC60
	private void MirrorAvatarToCircle() { }

	// RVA: 0x209C8E0 Offset: 0x209C8E0 VA: 0x209C8E0
	private void SetPlayerName(string displayName, ESharedGacha.RareType tier) { }

	// RVA: 0x209CFB8 Offset: 0x209CFB8 VA: 0x209CFB8
	private static string GetTierSymbolToken(ESharedGacha.RareType tier) { }

	// RVA: 0x209BF78 Offset: 0x209BF78 VA: 0x209BF78
	private void SetItemInfo(uint chestId, uint chestSubId, uint uniqueId, ESharedGacha.RareType tier) { }

	// RVA: 0x209D0B4 Offset: 0x209D0B4 VA: 0x209D0B4
	private void SetTierStyle(ESharedGacha.RareType tier) { }

	// RVA: 0x209D1FC Offset: 0x209D1FC VA: 0x209D1FC
	private void PlayPrizeVFX(bool isBigPrize) { }

	// RVA: 0x209C520 Offset: 0x209C520 VA: 0x209C520
	private void StopPrizeVFX() { }

	// RVA: 0x209D3A8 Offset: 0x209D3A8 VA: 0x209D3A8
	private ResourceID GetPrizeVFXResourceID(bool isBigPrize) { }

	// RVA: 0x209D620 Offset: 0x209D620 VA: 0x209D620
	public void .ctor() { }

	// RVA: 0x209D694 Offset: 0x209D694 VA: 0x209D694
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x209D69C Offset: 0x209D69C VA: 0x209D69C
	public void <>iFixBaseProxy_OnReachDestination() { }

	// RVA: 0x209D6A4 Offset: 0x209D6A4 VA: 0x209D6A4
	public void <>iFixBaseProxy_Hide() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 17095
{

	// Fields
	public UIGachaIchisBarrageItemController <>4__this; // 0x10
	public ulong accountId; // 0x18
	public ESharedGacha.RareType tier; // 0x20

	// Methods

	// RVA: 0x209C678 Offset: 0x209C678 VA: 0x209C678
	public void .ctor() { }

	// RVA: 0x209D6AC Offset: 0x209D6AC VA: 0x209D6AC
	internal void <FetchAndSetAccountInfo>b__0(List<AccountInfoBasic> accountInfos) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_0 // TypeDefIndex: 17096
{

	// Fields
	public UIGachaIchisBarrageItemController <>4__this; // 0x10
	public ulong currentAccountId; // 0x18

	// Methods

	// RVA: 0x209CC58 Offset: 0x209CC58 VA: 0x209CC58
	public void .ctor() { }

	// RVA: 0x209D890 Offset: 0x209D890 VA: 0x209D890
	internal void <ApplyHeadPic>b__0(bool success) { }
}
