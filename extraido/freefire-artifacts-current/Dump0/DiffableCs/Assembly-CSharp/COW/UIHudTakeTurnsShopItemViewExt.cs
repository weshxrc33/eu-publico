// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudTakeTurnsShopItemViewExt : UIHudTakeTurnsShopItemBaseView // TypeDefIndex: 31958
{

	// Fields
	private BitArrayBoolean m_ShowGraySprite; // 0x1F0
	public const uint ISUNLOCK = 1;
	public const uint TOKEN_LACK = 2;
	public const uint CAPACITY_LACK = 4;
	public const uint LIMIT_LACK = 8;
	public const uint PLIERS_NOTOK = 16;
	public const uint IN_CD = 32;
	public const uint NOT_MY_TURN = 64;
	private Color limitColor; // 0x1F8
	private Camera m_Camera; // 0x208
	private UICamera m_UICamera; // 0x210
	private float dist; // 0x218

	// Methods

	// RVA: 0x54913F8 Offset: 0x54913F8 VA: 0x54913F8
	public void OnInit() { }

	// RVA: 0x54916AC Offset: 0x54916AC VA: 0x54916AC
	public void SetUIData(CHJDJHMPOJG itemData1, uint count1, bool showSkin = false, CHJDJHMPOJG itemData2, uint price = 0, uint quality = 0, bool hasBonus = false, bool isLimited = false, bool showNewTag = false, bool showCoin = true, UIHudTakeTurnsShopItemViewExt.CoinIconType coinType = 1) { }

	// RVA: 0x5491D9C Offset: 0x5491D9C VA: 0x5491D9C
	private void SetImageInOtherAtlas(bool hasBonus, bool showNewTag) { }

	// RVA: 0x5491F0C Offset: 0x5491F0C VA: 0x5491F0C
	public void UpdateGrayCondition(uint condType, bool condValue, bool playFadeOut = false) { }

	// RVA: 0x5492250 Offset: 0x5492250 VA: 0x5492250
	public bool IsAvailable() { }

	// RVA: 0x5492108 Offset: 0x5492108 VA: 0x5492108
	public void RefreshShortCoinStatus(bool shortCoin) { }

	// RVA: 0x54921BC Offset: 0x54921BC VA: 0x54921BC
	public void RefreshLimiteStatus(bool isLimited) { }

	// RVA: 0x5491CE4 Offset: 0x5491CE4 VA: 0x5491CE4
	public static string GetCoinIconByType(UIHudTakeTurnsShopItemViewExt.CoinIconType iconType) { }

	// RVA: 0x54922C0 Offset: 0x54922C0 VA: 0x54922C0
	private bool CheckPos(Vector2 pos) { }

	// RVA: 0x549256C Offset: 0x549256C VA: 0x549256C
	private bool CheckPCTouch(Vector3 pos) { }

	// RVA: 0x5492604 Offset: 0x5492604 VA: 0x5492604
	private bool CheckMobileTouch() { }

	// RVA: 0x549270C Offset: 0x549270C VA: 0x549270C
	private void TryGetCameraComponent() { }

	// RVA: 0x5492864 Offset: 0x5492864 VA: 0x5492864
	public void Update() { }

	// RVA: 0x5492A5C Offset: 0x5492A5C VA: 0x5492A5C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x5492AEC Offset: 0x5492AEC VA: 0x5492AEC
	private void <UpdateGrayCondition>b__16_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum CoinIconType // TypeDefIndex: 31957
{

	// Fields
	public int value__; // 0x0
	public const UIHudTakeTurnsShopItemViewExt.CoinIconType ExchangeToken = 0;
	public const UIHudTakeTurnsShopItemViewExt.CoinIconType ShopCoin = 1;
	public const UIHudTakeTurnsShopItemViewExt.CoinIconType TrainingToken = 2;
}
