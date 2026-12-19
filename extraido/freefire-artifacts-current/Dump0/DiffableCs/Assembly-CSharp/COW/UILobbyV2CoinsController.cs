// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UILobbyV2CoinsController : UIBaseController, IUIModelDataChangeObserver, ITipsDelegate // TypeDefIndex: 17484
{

	// Fields
	private UITipsNormalController m_DiamondTipsCtrl; // 0xB0
	private UITipsNormalController m_RebateCardTipsCtrl; // 0xB8
	private UITipsNormalController m_PrimeTipsCtrl; // 0xC0
	private UILobbyV2CoinsView m_View; // 0xC8
	private UIModelPayment m_Payment; // 0xD0
	private UIModelMemberShip m_ModelMembership; // 0xD8
	private UIModelEvoPass m_ModelEvoPass; // 0xE0
	private UIModelPrime m_ModelPrime; // 0xE8
	private UIModelInventory m_ModelInventory; // 0xF0
	private int m_CurCount; // 0xF8
	private Coroutine m_ScrollCoinCountCoroutine; // 0x100
	private bool m_OnlyShowCoins; // 0x108
	private static readonly Vector3 DIAMOND_BTN_COLLIDER_CENTER_MIXED; // 0x0
	private static readonly Vector3 DIAMOND_BTN_COLLIDER_SIZE_MIXED; // 0xC
	private BoxCollider m_DiamondBtnCollider; // 0x110
	private Vector3 m_DiamondBtnColliderCenterNormal; // 0x118
	private Vector3 m_DiamondBtnColliderSizeNormal; // 0x124
	private bool m_DiamondBtnColliderCached; // 0x130
	private UICommonGuideController m_CommonGuideCtrl; // 0x138
	private uint m_PrimeActivityTipsDelayCall; // 0x140
	private GameObject m_PrimeLevelUpVFXObj; // 0x148
	private UILobbyV2CoinsController.EPiggyBubble m_CurrentPiggyBubble; // 0x150
	private uint m_PiggyBankTipsDelayCall; // 0x154
	private const float PIGGY_BANK_TIPS_DURATION = 10;
	private float m_PiggyBubbleHoldUntil; // 0x158
	private const float PRIME_LEVEL_TIPS_POS_X_DEFAULT = 35;
	private const float PRIME_LEVEL_TIPS_POS_X_GEM_EXPIRE = -140;

	// Methods

	// RVA: 0x22CA260 Offset: 0x22CA260 VA: 0x22CA260
	public static ResourceID GetResourceID() { }

	// RVA: 0x22CA30C Offset: 0x22CA30C VA: 0x22CA30C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x22CB978 Offset: 0x22CB978 VA: 0x22CB978 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x22CBED4 Offset: 0x22CBED4 VA: 0x22CBED4
	private void OnBtnMonthCardClick() { }

	// RVA: 0x22CC290 Offset: 0x22CC290 VA: 0x22CC290
	public void OnClickPayDiamondButton() { }

	// RVA: 0x22CC6DC Offset: 0x22CC6DC VA: 0x22CC6DC
	private void OnClickMixedDiamondButton() { }

	// RVA: 0x22CC90C Offset: 0x22CC90C VA: 0x22CC90C
	private void OpenPrimeDiamondTips() { }

	// RVA: 0x22CCB10 Offset: 0x22CCB10 VA: 0x22CCB10
	public void OnClickCoinButton() { }

	// RVA: 0x22CCE18 Offset: 0x22CCE18 VA: 0x22CCE18
	public void UpdateCoinsData() { }

	// RVA: 0x22CCF2C Offset: 0x22CCF2C VA: 0x22CCF2C
	private void RefreshCoinsAndDiamonds(bool bOpenUI) { }

	// RVA: 0x22CD310 Offset: 0x22CD310 VA: 0x22CD310
	private void RefreshDiamondIcons(bool mixed) { }

	// RVA: 0x22CD54C Offset: 0x22CD54C VA: 0x22CD54C
	private void ApplyDiamondBtnCollider(bool mixed) { }

	[IteratorStateMachine]
	// RVA: 0x22CD49C Offset: 0x22CD49C VA: 0x22CD49C
	private IEnumerator ScrollCoinCount() { }

	// RVA: 0x22CADFC Offset: 0x22CADFC VA: 0x22CADFC
	private void RefreshRebateCards() { }

	// RVA: 0x22CD8A4 Offset: 0x22CD8A4 VA: 0x22CD8A4
	private void UpdateRebateCardTips() { }

	// RVA: 0x22CD900 Offset: 0x22CD900 VA: 0x22CD900 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x22CE48C Offset: 0x22CE48C VA: 0x22CE48C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x22CE5C8 Offset: 0x22CE5C8 VA: 0x22CE5C8
	public void OnCoinsUpdate() { }

	// RVA: 0x22CB744 Offset: 0x22CB744 VA: 0x22CB744
	private void TryInitTips() { }

	// RVA: 0x22CE62C Offset: 0x22CE62C VA: 0x22CE62C Slot: 58
	public void OnTipsDataChange(ETipsType type, int num) { }

	// RVA: 0x22CB140 Offset: 0x22CB140 VA: 0x22CB140
	private void UpdatePaymentRedDot() { }

	// RVA: 0x22CB380 Offset: 0x22CB380 VA: 0x22CB380
	private void UpdateMemberShipTips() { }

	// RVA: 0x22CB5FC Offset: 0x22CB5FC VA: 0x22CB5FC
	private void OnRefreshGroupModeUI() { }

	// RVA: 0x22CD740 Offset: 0x22CD740 VA: 0x22CD740
	public void SetRebateCardVFXState(bool state) { }

	// RVA: 0x22CB808 Offset: 0x22CB808 VA: 0x22CB808
	private void InitPrimeEntrance() { }

	// RVA: 0x22CE1EC Offset: 0x22CE1EC VA: 0x22CE1EC
	private void RefreshPrimeEntrance() { }

	// RVA: 0x22CE944 Offset: 0x22CE944 VA: 0x22CE944
	private void RefreshPrimeLevelUpVFX(bool Show) { }

	// RVA: 0x22CEBA8 Offset: 0x22CEBA8 VA: 0x22CEBA8
	private void OnPrimeBtnClick() { }

	// RVA: 0x22CEFBC Offset: 0x22CEFBC VA: 0x22CEFBC
	private bool HasPiggyBankRedDot() { }

	// RVA: 0x22CDB48 Offset: 0x22CDB48 VA: 0x22CDB48
	public void UpdatePrimeLevelTips(bool show) { }

	// RVA: 0x22CF110 Offset: 0x22CF110 VA: 0x22CF110
	private bool IsPrimeTipsPageActive() { }

	// RVA: 0x22CF674 Offset: 0x22CF674 VA: 0x22CF674
	private bool IsPiggyBubbleHoldingTipsNode() { }

	// RVA: 0x22CF24C Offset: 0x22CF24C VA: 0x22CF24C
	private bool TryShowPiggyBankTips() { }

	// RVA: 0x22CF6F8 Offset: 0x22CF6F8 VA: 0x22CF6F8
	private void SetPrimeLevelTipsPosX(float x) { }

	// RVA: 0x22CF848 Offset: 0x22CF848 VA: 0x22CF848
	private void SetPrimeTipsLabel(string text, List<ResourceID> icons) { }

	// RVA: 0x22CFAFC Offset: 0x22CFAFC VA: 0x22CFAFC
	private bool IsCurrentPiggyBubbleDataValid() { }

	// RVA: 0x22CEEF8 Offset: 0x22CEEF8 VA: 0x22CEEF8
	private void OnPiggyBankTipsFinished() { }

	// RVA: 0x22CFB98 Offset: 0x22CFB98 VA: 0x22CFB98
	private void HidePiggyBankTips() { }

	// RVA: 0x22CBE30 Offset: 0x22CBE30 VA: 0x22CBE30
	private void CancelPiggyBankTipsDelayCall() { }

	// RVA: 0x22CF984 Offset: 0x22CF984 VA: 0x22CF984
	public bool CheckDoublePointsActivityTipsOpen() { }

	// RVA: 0x22CF090 Offset: 0x22CF090 VA: 0x22CF090
	public bool IsPrimeActivityTipsOpen() { }

	// RVA: 0x22CFC8C Offset: 0x22CFC8C VA: 0x22CFC8C
	private void HidePrimeActivityTips() { }

	// RVA: 0x22CFDBC Offset: 0x22CFDBC VA: 0x22CFDBC
	public void UpdateCommonGuide(bool show) { }

	// RVA: 0x22CE6F8 Offset: 0x22CE6F8 VA: 0x22CE6F8
	public void UpdatePrimeRedTips() { }

	// RVA: 0x22CFEE4 Offset: 0x22CFEE4 VA: 0x22CFEE4
	private void OnShowPrimeGuide(string text) { }

	// RVA: 0x22CFA1C Offset: 0x22CFA1C VA: 0x22CFA1C
	private bool PrimeGuideShowing() { }

	// RVA: 0x22D02B4 Offset: 0x22D02B4 VA: 0x22D02B4
	private void OnShowTakePhoto() { }

	// RVA: 0x22D033C Offset: 0x22D033C VA: 0x22D033C
	private void OnCloseTakePhoto() { }

	// RVA: 0x22D03C4 Offset: 0x22D03C4 VA: 0x22D03C4
	public void .ctor() { }

	// RVA: 0x22D044C Offset: 0x22D044C VA: 0x22D044C
	private static void .cctor() { }

	// RVA: 0x22D04AC Offset: 0x22D04AC VA: 0x22D04AC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x22D04B4 Offset: 0x22D04B4 VA: 0x22D04B4
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EPiggyBubble // TypeDefIndex: 17482
{

	// Fields
	public int value__; // 0x0
	public const UILobbyV2CoinsController.EPiggyBubble None = 0;
	public const UILobbyV2CoinsController.EPiggyBubble GemExpire = 1;
	public const UILobbyV2CoinsController.EPiggyBubble Unlock = 2;
	public const UILobbyV2CoinsController.EPiggyBubble JarOpen = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ScrollCoinCount>d__40 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17483
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UILobbyV2CoinsController <>4__this; // 0x20
	private int <FinalCount>5__2; // 0x28
	private int <deltaCount>5__3; // 0x2C
	private int <NowCount>5__4; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x22CD714 Offset: 0x22CD714 VA: 0x22CD714
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x22D04BC Offset: 0x22D04BC VA: 0x22D04BC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x22D04C0 Offset: 0x22D04C0 VA: 0x22D04C0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x22D0800 Offset: 0x22D0800 VA: 0x22D0800 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x22D0808 Offset: 0x22D0808 VA: 0x22D0808 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x22D0848 Offset: 0x22D0848 VA: 0x22D0848 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
