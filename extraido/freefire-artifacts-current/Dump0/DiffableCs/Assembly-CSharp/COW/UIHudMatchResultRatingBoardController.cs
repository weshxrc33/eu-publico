// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudMatchResultRatingBoardController : UIBaseController // TypeDefIndex: 21670
{

	// Fields
	private UIHudMatchResultRatingBoardView m_View; // 0xB0
	private UIModelMatch m_ModelMatch; // 0xB8
	private ERatingLevel m_RatingBoardType; // 0xC0
	private const string COMMON_LABEL_GOLD = "T_52_TSY_GOLD_MEDAL_FIRST";
	private const string COMMON_LABEL_SILVER = "T_52_TSY_SILVER_MEDAL_FIRST";
	private const string STREAK_LABEL_GOLD = "T_52_TSY_GOLD_MEDAL_STREAK";
	private const string STREAK_LABEL_SILVER = "T_52_TSY_SILVER_MEDAL_STREAK";
	private const string STEAK_TIMES_LABEL = "T_52_TSY_MEDAL_STREAK_COUNT";
	private const string STREAK_BOARD_BG_GOLD = "FF_UI_Rating_Settlement_BG_01";
	private const string STREAK_BOARD_BG_SILVER = "FF_UI_Rating_Settlement_BG_02";
	private const string STREAK_BOARD_MADEL_BG_GOLD = "FF_UI_Rating_Icon_01_Big";
	private const string STREAK_BOARD_MADEL_BG_SILVER = "FF_UI_Rating_Icon_02_Big";
	private const string GOLD_ANIM_Name = "UIFX_UIHudMatchResultRatingBoard_Gold";
	private const string SILVER_ANIM_Name = "UIFX_UIHudMatchResultRatingBoard_Silvery";
	private string m_AnimName; // 0xC8

	// Methods

	// RVA: 0x36FA444 Offset: 0x36FA444 VA: 0x36FA444
	public static ResourceID GetResourceID() { }

	// RVA: 0x36FA4F8 Offset: 0x36FA4F8 VA: 0x36FA4F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36FA784 Offset: 0x36FA784 VA: 0x36FA784
	public void SetViewData(MatchIncome income, MatchStats stats) { }

	// RVA: 0x36FB198 Offset: 0x36FB198 VA: 0x36FB198
	public void RefreshVisibleWholeContainer(bool show) { }

	// RVA: 0x36FB270 Offset: 0x36FB270 VA: 0x36FB270
	public void RefreshVisibleUIFX(bool show) { }

	// RVA: 0x36FB350 Offset: 0x36FB350 VA: 0x36FB350
	public float PlayAnimationAndGetLength() { }

	// RVA: 0x36FB560 Offset: 0x36FB560 VA: 0x36FB560
	private void OnClickWholeContainerBtn() { }

	// RVA: 0x36FB840 Offset: 0x36FB840 VA: 0x36FB840
	public void .ctor() { }

	// RVA: 0x36FB8E0 Offset: 0x36FB8E0 VA: 0x36FB8E0
	public void <>iFixBaseProxy_OnUIInit() { }
}
