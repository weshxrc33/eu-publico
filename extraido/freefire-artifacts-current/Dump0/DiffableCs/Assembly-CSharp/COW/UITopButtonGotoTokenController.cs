// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UITopButtonGotoTokenController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 23591
{

	// Fields
	public const string YELLOW_COLOR_STR = "#F5B902";
	public const string WHITE_COLOR_STR = "#FFFFFF";
	private const int m_StandardCommonTokenWidth = 28;
	private const int m_StandardCommonTokenHeight = 28;
	private const int m_StamdardMixedDiamondArrowWidth = 16;
	private const int m_StandardMixedDiamondArrowHeight = 11;
	private EInventory.AwardType m_TokenType; // 0xAC
	private uint m_TokenID; // 0xB0
	private string m_TokenDescKey; // 0xB8
	private bool m_HideAmount; // 0xC0
	private bool m_HideAmountIfZero; // 0xC1
	private UITopButtonGotoTokenController.GotoIconStyle m_GotoIconStyle; // 0xC4
	private UITopButtonGotoTokenView m_View; // 0xC8
	private UINavigationTopbarViewData.GotoTokenDetailData m_DetailData; // 0xD0
	private UIModelPrime m_ModelPrime; // 0xD8

	// Properties
	private bool IsReady { get; }

	// Methods

	// RVA: 0x403FBE4 Offset: 0x403FBE4 VA: 0x403FBE4
	private bool get_IsReady() { }

	// RVA: 0x403FC44 Offset: 0x403FC44 VA: 0x403FC44
	public static ResourceID GetResourceID() { }

	// RVA: 0x403FCF0 Offset: 0x403FCF0 VA: 0x403FCF0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4040258 Offset: 0x4040258 VA: 0x4040258 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4040D98 Offset: 0x4040D98 VA: 0x4040D98 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4040E44 Offset: 0x4040E44 VA: 0x4040E44
	private void OnCoinsUpdate() { }

	// RVA: 0x403FFC4 Offset: 0x403FFC4 VA: 0x403FFC4
	private void SetupDefaultState() { }

	// RVA: 0x4040EB8 Offset: 0x4040EB8 VA: 0x4040EB8
	private void AdjustStandardTokenSize() { }

	// RVA: 0x4041000 Offset: 0x4041000 VA: 0x4041000
	private void SetupTokenIcon(string customizedSprite, UIUtils.SpriteScaleType scaleType, bool makePixelPerfect, bool hideTokenSprite) { }

	// RVA: 0x4041264 Offset: 0x4041264 VA: 0x4041264
	private void SetupGotoIconStyle() { }

	// RVA: 0x40413A4 Offset: 0x40413A4 VA: 0x40413A4
	private void SetupTokenDesc() { }

	// RVA: 0x4041594 Offset: 0x4041594 VA: 0x4041594
	private void SetupTokenAmountColorInternal(Color color) { }

	// RVA: 0x4041644 Offset: 0x4041644 VA: 0x4041644
	private void SetupTokenDescColorInternal(Color color) { }

	// RVA: 0x404171C Offset: 0x404171C VA: 0x404171C
	private void SetupGotoIconColorInternal(Color color) { }

	// RVA: 0x4040360 Offset: 0x4040360 VA: 0x4040360
	private bool GachaNeedUpdateToken() { }

	// RVA: 0x4040508 Offset: 0x4040508 VA: 0x4040508
	private bool RefreshTokenAmount() { }

	// RVA: 0x4041934 Offset: 0x4041934 VA: 0x4041934
	private static bool IsSupportedTokenType(EInventory.AwardType tokenType) { }

	// RVA: 0x4040FA0 Offset: 0x4040FA0 VA: 0x4040FA0
	private static bool IsStandardSizeTokenType(EInventory.AwardType tokenType) { }

	// RVA: 0x40417F4 Offset: 0x40417F4 VA: 0x40417F4
	private bool IsPrimeGemsMixedActive() { }

	// RVA: 0x4041888 Offset: 0x4041888 VA: 0x4041888
	private int GetUsablePrimeGems() { }

	// RVA: 0x4040B0C Offset: 0x4040B0C VA: 0x4040B0C
	private void RefreshGemTokenPrimeIcon() { }

	// RVA: 0x4041994 Offset: 0x4041994 VA: 0x4041994
	private void BindOnGotoBtnClick(EventDelegate.Callback onGotoBtnClick) { }

	// RVA: 0x4041B90 Offset: 0x4041B90 VA: 0x4041B90
	private void OnClickGotoBtn() { }

	// RVA: 0x4041C7C Offset: 0x4041C7C VA: 0x4041C7C
	private void OpenPrimeDiamondTips() { }

	// RVA: 0x4041E78 Offset: 0x4041E78 VA: 0x4041E78
	private void BindOnConvertBtnClick(EventDelegate.Callback onConvertBtnClick) { }

	// RVA: 0x40409B4 Offset: 0x40409B4 VA: 0x40409B4
	private void OnGotoTokenLayoutChanged() { }

	// RVA: 0x404210C Offset: 0x404210C VA: 0x404210C
	internal void SetViewData(UINavigationTopbarViewData.GotoTokenDetailData detailData) { }

	// RVA: 0x404231C Offset: 0x404231C VA: 0x404231C
	public void SetupTokenDescColor(string colorStr) { }

	// RVA: 0x4042444 Offset: 0x4042444 VA: 0x4042444
	public void SetupGotoIconColor(string colorStr) { }

	// RVA: 0x404256C Offset: 0x404256C VA: 0x404256C
	public Vector3 GetTokenAmountLabelCenterPos() { }

	// RVA: 0x4042658 Offset: 0x4042658 VA: 0x4042658
	public void .ctor() { }

	// RVA: 0x40426E0 Offset: 0x40426E0 VA: 0x40426E0
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum GotoIconStyle // TypeDefIndex: 23590
{

	// Fields
	public int value__; // 0x0
	public const UITopButtonGotoTokenController.GotoIconStyle None = 0;
	public const UITopButtonGotoTokenController.GotoIconStyle Plus = 1;
	public const UITopButtonGotoTokenController.GotoIconStyle Arrow = 2;
}
