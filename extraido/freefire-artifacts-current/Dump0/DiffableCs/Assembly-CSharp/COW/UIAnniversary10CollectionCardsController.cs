// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIAnniversary10CollectionCardsController : UIBaseController // TypeDefIndex: 15860
{

	// Fields
	public const int ACTIVITY_STATE_ACTIVE = 0;
	public const int ACTIVITY_STATE_COMING = 1;
	public const int ACTIVITY_STATE_FINISHED = 2;
	private const int MAIN_EFFECT_DELAY_FRAMES = 2;
	private const int UNLOCK_LOOP_EFFECT_DELAY_FRAMES = 2;
	private const string UNLOCK_ANIMATION = "UIFX_UIAnniversary10CollectionCards_jiesuo";
	private const float SELECT_EFFECT_DURATION = 1.6;
	private UIAnniversary10CollectionCardsView m_View; // 0xB0
	private Anniversary10CollectionCardData m_Data; // 0xB8
	private UICountDownView m_NormalCountDown; // 0xC0
	private UICountDownView m_ComingCountDown; // 0xC8
	private UICountDownView m_FinishedCountDown; // 0xD0
	private TenthActivitySysConfigDesc m_ActivityDesc; // 0xD8
	private UIModelAnniversary10Collection m_Model; // 0xE0
	private bool m_IsDetailSelected; // 0xE8
	private UIAnniversary10CollectionActivityInfoController m_ActivityInfo; // 0xF0
	private UIAnniversary10CollectionCardsController.CardEffect m_UnlockEffect; // 0xF8
	private UIAnniversary10CollectionCardsController.CardEffect m_LoopEffect; // 0x100
	private UIAnniversary10CollectionCardsController.CardEffect m_SelectEffect; // 0x108
	private UIAnniversary10CollectionCardsController.CardEffect m_DetailLoopEffect; // 0x110
	private UIAnniversary10CollectionCardsController.CardEffect m_FinishedDetailEffect; // 0x118
	private UIAnniversary10CollectionCardsController.CardEffectStage m_CardEffectStage; // 0x120
	private bool m_EffectsAllowed; // 0x124
	private bool m_PendingUnlockEffect; // 0x125
	private bool m_PendingFinishedEffect; // 0x126
	private bool m_DetailEffectsActive; // 0x127
	private int m_MainEffectFrame; // 0x128
	private int m_UnlockEffectFrame; // 0x12C
	private float m_SelectEffectTime; // 0x130

	// Methods

	// RVA: 0x1B1C370 Offset: 0x1B1C370 VA: 0x1B1C370
	public static ResourceID GetResourceID() { }

	// RVA: 0x1B1C41C Offset: 0x1B1C41C VA: 0x1B1C41C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1B1CBAC Offset: 0x1B1CBAC VA: 0x1B1CBAC
	private UIAnniversary10CollectionCardsController.CardEffect CreateCardEffect(ResourceID resourceId) { }

	// RVA: 0x1B1CF58 Offset: 0x1B1CF58 VA: 0x1B1CF58
	private void ShowCardEffect(ref UIAnniversary10CollectionCardsController.CardEffect effect, ResourceID resourceId) { }

	// RVA: 0x1B1D100 Offset: 0x1B1D100 VA: 0x1B1D100
	public void SetEffectsAllowed(bool allowed) { }

	// RVA: 0x1B1D340 Offset: 0x1B1D340 VA: 0x1B1D340
	private void OnEnable() { }

	// RVA: 0x1B1D398 Offset: 0x1B1D398 VA: 0x1B1D398
	private void OnDisable() { }

	// RVA: 0x1B1D4B4 Offset: 0x1B1D4B4 VA: 0x1B1D4B4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1B1D51C Offset: 0x1B1D51C VA: 0x1B1D51C
	private void Update() { }

	// RVA: 0x1B1C878 Offset: 0x1B1C878 VA: 0x1B1C878
	private void HideUnlockAnimation() { }

	// RVA: 0x1B1DAC0 Offset: 0x1B1DAC0 VA: 0x1B1DAC0
	private void ConsumeUnlockEffect() { }

	// RVA: 0x1B1DB4C Offset: 0x1B1DB4C VA: 0x1B1DB4C
	private void StopUnlockEffect() { }

	// RVA: 0x1B1D3F0 Offset: 0x1B1D3F0 VA: 0x1B1D3F0
	private void HideCardEffects() { }

	// RVA: 0x1B1DBE4 Offset: 0x1B1DBE4 VA: 0x1B1DBE4
	private void HideDetailEffects() { }

	// RVA: 0x1B1D17C Offset: 0x1B1D17C VA: 0x1B1D17C
	private void RefreshCardEffects() { }

	// RVA: 0x1B1DC64 Offset: 0x1B1DC64 VA: 0x1B1DC64
	private void ScheduleMainEffects() { }

	// RVA: 0x1B1DD14 Offset: 0x1B1DD14 VA: 0x1B1DD14
	public void SetData(object data) { }

	// RVA: 0x1B1DFE0 Offset: 0x1B1DFE0 VA: 0x1B1DFE0
	public void SetActivity(TenthActivitySysConfigDesc desc, Action onDetail) { }

	// RVA: 0x1B1D854 Offset: 0x1B1D854 VA: 0x1B1D854
	private void RefreshActivity() { }

	// RVA: 0x1B1E13C Offset: 0x1B1E13C VA: 0x1B1E13C
	public void SetSelected(bool selected, bool isDetailState) { }

	// RVA: 0x1B1DEC8 Offset: 0x1B1DEC8 VA: 0x1B1DEC8
	private void SetDetailSelected(bool selected) { }

	// RVA: 0x1B1E504 Offset: 0x1B1E504 VA: 0x1B1E504
	public UIAnniversary10CollectionActivityInfoController ShowActivityInfo(TenthActivitySysConfigDesc desc) { }

	// RVA: 0x1B1E74C Offset: 0x1B1E74C VA: 0x1B1E74C
	private void InitializeActivityInfoScale() { }

	// RVA: 0x1B1E1C8 Offset: 0x1B1E1C8 VA: 0x1B1E1C8
	private void CloseActivityInfo() { }

	// RVA: 0x1B1E348 Offset: 0x1B1E348 VA: 0x1B1E348
	private void RefreshCardVisibility() { }

	// RVA: 0x1B1DF64 Offset: 0x1B1DF64 VA: 0x1B1DF64
	private void RefreshView() { }

	// RVA: 0x1B1EB94 Offset: 0x1B1EB94 VA: 0x1B1EB94
	private int NormalizeState(int state) { }

	// RVA: 0x1B1ECA0 Offset: 0x1B1ECA0 VA: 0x1B1ECA0
	private void RefreshCommonView() { }

	// RVA: 0x1B1C794 Offset: 0x1B1C794 VA: 0x1B1C794
	private static UICountDownView GetCountDownView(GameObject container) { }

	// RVA: 0x1B1F00C Offset: 0x1B1F00C VA: 0x1B1F00C
	private void RefreshTime(int state) { }

	// RVA: 0x1B1F0C4 Offset: 0x1B1F0C4 VA: 0x1B1F0C4
	private void RefreshCountDown(UICountDownView view, GameObject container, bool isCurrentState) { }

	// RVA: 0x1B1EDC8 Offset: 0x1B1EDC8 VA: 0x1B1EDC8
	private void RefreshStateView(int state) { }

	[IDTag(1)]
	// RVA: 0x1B1F204 Offset: 0x1B1F204 VA: 0x1B1F204
	private void RefreshNetworkTexture(string imageUrl) { }

	[IDTag(0)]
	// RVA: 0x1B1F2DC Offset: 0x1B1F2DC VA: 0x1B1F2DC
	private static void RefreshNetworkTexture(UINetworkTexture networkTexture, string imageUrl) { }

	// RVA: 0x1B1C908 Offset: 0x1B1C908 VA: 0x1B1C908
	private void ResetView() { }

	// RVA: 0x1B1F390 Offset: 0x1B1F390 VA: 0x1B1F390
	private void OnDetailClick() { }

	// RVA: 0x1B1F40C Offset: 0x1B1F40C VA: 0x1B1F40C
	private void OnGoClick() { }

	// RVA: 0x1B1F4CC Offset: 0x1B1F4CC VA: 0x1B1F4CC
	public void .ctor() { }

	// RVA: 0x1B1F554 Offset: 0x1B1F554 VA: 0x1B1F554
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1B1F55C Offset: 0x1B1F55C VA: 0x1B1F55C
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum CardEffectStage // TypeDefIndex: 15858
{

	// Fields
	public int value__; // 0x0
	public const UIAnniversary10CollectionCardsController.CardEffectStage Hidden = 0;
	public const UIAnniversary10CollectionCardsController.CardEffectStage MainDelay = 1;
	public const UIAnniversary10CollectionCardsController.CardEffectStage MainUnlock = 2;
	public const UIAnniversary10CollectionCardsController.CardEffectStage Main = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class CardEffect // TypeDefIndex: 15859
{

	// Fields
	public GameObject Object; // 0x10

	// Methods

	// RVA: 0x1B1CFF8 Offset: 0x1B1CFF8 VA: 0x1B1CFF8
	public void SetVisible(bool visible) { }

	// RVA: 0x1B1CF50 Offset: 0x1B1CF50 VA: 0x1B1CF50
	public void .ctor() { }
}
