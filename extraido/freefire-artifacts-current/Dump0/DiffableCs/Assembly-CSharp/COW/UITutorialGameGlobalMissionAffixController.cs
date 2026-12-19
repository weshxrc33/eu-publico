// Dll : Assembly-CSharp.dll
// Namespace: COW
[RequireComponent]
[AddComponentMenu("")]
public class UITutorialGameGlobalMissionAffixController : UIBaseController // TypeDefIndex: 23641
{

	// Fields
	private const int STEP_START_DICE_ANIMATION = 0;
	private const int STEP_SHOW_FINAL_AFFIX = 1;
	private const int STEP_AUTO_CLOSE = 2;
	private const float SCROLL_INTERVAL = 0.1;
	private const int TUTORIAL_TYPE_RARE = 1;
	private const string ANIMATION_RARE = "UIFX_UITutorialGameGlobalMissionAffix_In02";
	private const string ANIMATION_RARE_NO_ROLL = "UIFX_UITutorialGameGlobalMissionAffix_In02_Noroll";
	private const string AFFIX_ICON_BG_NORMAL = "RandomAffix_Icon_BG";
	private const string AFFIX_ICON_BG_RARE = "RandomAffix_Icon_Special_BG";
	public const float SCROLL_DURATION = 2;
	private UITutorialGameGlobalMissionAffixView m_View; // 0xB0
	private UITutorialGameGlobalMissionAffixAnimationConfig m_AnimationConfig; // 0xB8
	private uint[] m_PickSourceAffixIDs; // 0xC0
	private uint m_GlobalMissionAffixID; // 0xC8
	private GameplayAffixConfigData m_GlobalMissionAffixData; // 0xD0
	private DelayCallSequencer m_DelayCallSequencer; // 0xD8
	private uint m_TitleScrollDelayID; // 0xE0
	private int m_CurrentTitleIndex; // 0xE4
	private List<string> m_TitleKeys; // 0xE8
	private List<uint> m_TitleAffixIDs; // 0xF0
	private bool m_SkipRolling; // 0xF8
	private float m_TitleScrollTotalDuration; // 0xFC
	private float m_AutoCloseDelayTime; // 0x100
	private static ResourceID m_ResourceID; // 0x0

	// Methods

	// RVA: 0x406BEF0 Offset: 0x406BEF0 VA: 0x406BEF0
	public static ResourceID GetResourceID() { }

	// RVA: 0x406C074 Offset: 0x406C074 VA: 0x406C074
	public static ResourceID ResolvePrefabResourceID(GameplayAffixConfigData affixData, ResourceID fallbackResourceID) { }

	// RVA: 0x406C264 Offset: 0x406C264 VA: 0x406C264 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x406C424 Offset: 0x406C424 VA: 0x406C424
	private void ResetSeasonalTagView() { }

	// RVA: 0x406C658 Offset: 0x406C658 VA: 0x406C658
	private void UpdateSeasonalTagView(GameplayAffixConfigData affixData) { }

	// RVA: 0x406C924 Offset: 0x406C924 VA: 0x406C924 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x406C9E8 Offset: 0x406C9E8 VA: 0x406C9E8
	private void CancelAllDelayCall() { }

	// RVA: 0x406CA58 Offset: 0x406CA58 VA: 0x406CA58
	private void StopTitleScrollingLoop() { }

	// RVA: 0x406CB0C Offset: 0x406CB0C VA: 0x406CB0C
	public void SetRandomAffixContentWithData(uint globalMissionAffixID, uint[] pickSourceAffixIDs) { }

	// RVA: 0x406D218 Offset: 0x406D218 VA: 0x406D218
	public void StartDelayCallSequencer(float scrollTime, float autoCloseDelayTime) { }

	// RVA: 0x406D458 Offset: 0x406D458 VA: 0x406D458
	private float GetStepDuration(int step) { }

	// RVA: 0x406D4E0 Offset: 0x406D4E0 VA: 0x406D4E0
	private void ExecuteAnimationStep(int step) { }

	// RVA: 0x406CF30 Offset: 0x406CF30 VA: 0x406CF30
	private void PrepareScrollingTitles() { }

	// RVA: 0x406D588 Offset: 0x406D588 VA: 0x406D588
	private void StartDiceAnimation() { }

	// RVA: 0x406DAC0 Offset: 0x406DAC0 VA: 0x406DAC0
	private string GetOpeningAnimationName() { }

	// RVA: 0x406DBC0 Offset: 0x406DBC0 VA: 0x406DBC0
	private void TitleScrollingLoop() { }

	// RVA: 0x406DD28 Offset: 0x406DD28 VA: 0x406DD28
	private void UpdateScrollingTitle() { }

	// RVA: 0x406D6EC Offset: 0x406D6EC VA: 0x406D6EC
	private void ShowFinalAffixContent() { }

	// RVA: 0x406CE6C Offset: 0x406CE6C VA: 0x406CE6C
	private void AutoCloseUI() { }

	// RVA: 0x406DF08 Offset: 0x406DF08 VA: 0x406DF08
	public void .ctor() { }

	// RVA: 0x406E024 Offset: 0x406E024 VA: 0x406E024
	private static void .cctor() { }

	// RVA: 0x406E0A0 Offset: 0x406E0A0 VA: 0x406E0A0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x406E0A8 Offset: 0x406E0A8 VA: 0x406E0A8
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class InstantiationContext : IDisposable // TypeDefIndex: 23640
{

	// Fields
	private readonly ResourceID m_PreviousResourceID; // 0x10

	// Methods

	// RVA: 0x406E0B0 Offset: 0x406E0B0 VA: 0x406E0B0
	public void .ctor(ResourceID resourceID) { }

	// RVA: 0x406E130 Offset: 0x406E130 VA: 0x406E130 Slot: 4
	public void Dispose() { }
}
