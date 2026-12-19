// Dll : Assembly-CSharp.dll
// Namespace: COW
internal sealed class UIWL26SYSBoardGridObjectReward : UIWL26SYSBoardGridObject // TypeDefIndex: 15561
{

	// Fields
	private const float COLLAPSE_FADE_DURATION = 0.33;
	private const float COLLAPSE_BURST_DURATION = 1.9;
	private IWL26SYSBoardGridDataReward m_Data; // 0x68
	private readonly GameObject m_NormalGo; // 0x70
	private readonly GameObject m_CollapsingGo; // 0x78
	private readonly GameObject m_CollapsedGo; // 0x80
	private readonly GameObject m_IconGo; // 0x88
	private readonly UISprite m_IconSprite; // 0x90
	private readonly UINetworkTexture m_IconCdn; // 0x98
	private readonly AnimatedAlpha m_CollapsingAlpha; // 0xA0
	private readonly UILabel m_NumberLabel; // 0xA8
	private readonly UIModelBigEvent m_ModelBigEvent; // 0xB0
	private readonly Vector3 m_IconTweenFloatPosition; // 0xB8
	private readonly float m_IconTweenFloatDuration; // 0xC4
	private TweenPosition m_IconTweenPosition; // 0xC8
	private uint m_DelayKey; // 0xD0
	private uint m_IconFloatDelayKey; // 0xD4
	private float m_CollapseTime; // 0xD8
	private float m_CollapseAlphaDelay; // 0xDC
	private UIWL26SYSBoardGridObjectReward.ERewardVisualState m_VisualState; // 0xE0
	private UIWL26SYSBoardGridObjectReward.ERewardVisualState m_LoopEffectVisualState; // 0xE4

	// Properties
	public bool IsCollapsed { get; }

	// Methods

	// RVA: 0x19FFAA0 Offset: 0x19FFAA0 VA: 0x19FFAA0
	public bool get_IsCollapsed() { }

	// RVA: 0x19FFBBC Offset: 0x19FFBBC VA: 0x19FFBBC
	public void .ctor(GameObject gameObject, WL26SYSBoardGridView view, UIModelWL26SYS.IWL26SYSContext context) { }

	// RVA: 0x19FFE10 Offset: 0x19FFE10 VA: 0x19FFE10 Slot: 6
	public override void Init(IWL26SYSBoardGridData data) { }

	// RVA: 0x1A008C4 Offset: 0x1A008C4 VA: 0x1A008C4 Slot: 7
	public override void Reset(IWL26SYSBoardGridData data) { }

	// RVA: 0x1A00A48 Offset: 0x1A00A48 VA: 0x1A00A48 Slot: 8
	public override void Update(float deltaTime) { }

	// RVA: 0x1A00760 Offset: 0x1A00760 VA: 0x1A00760
	private void PlayLoopEffect() { }

	// RVA: 0x1A0021C Offset: 0x1A0021C VA: 0x1A0021C
	private void SetVisualState(UIWL26SYSBoardGridObjectReward.ERewardVisualState state) { }

	// RVA: 0x1A00354 Offset: 0x1A00354 VA: 0x1A00354
	private void RefreshIcon() { }

	// RVA: 0x1A00D90 Offset: 0x1A00D90 VA: 0x1A00D90
	private void SetIconVisible(bool visible) { }

	// RVA: 0x1A00B88 Offset: 0x1A00B88 VA: 0x1A00B88
	private ResourceID GetLoopUIFXResId() { }

	// RVA: 0x1A00EC0 Offset: 0x1A00EC0 VA: 0x1A00EC0 Slot: 14
	public override void OnDestroy() { }

	// RVA: 0x1A00F34 Offset: 0x1A00F34 VA: 0x1A00F34 Slot: 9
	public override void CancelPresentation() { }

	// RVA: 0x1A01108 Offset: 0x1A01108 VA: 0x1A01108
	private ResourceID GetRewardCollapseBurstUIFXResId() { }

	// RVA: 0x1A012B4 Offset: 0x1A012B4 VA: 0x1A012B4
	private float PlayRewardCollapseAnimation() { }

	// RVA: 0x1A01640 Offset: 0x1A01640 VA: 0x1A01640
	private float PlayGuaranteeRewardCollapseAnimation() { }

	// RVA: 0x1A019D0 Offset: 0x1A019D0 VA: 0x1A019D0 Slot: 12
	public override float PlayFlow(IWL26SYSBoardFlowData flow) { }

	// RVA: 0x1A01B30 Offset: 0x1A01B30 VA: 0x1A01B30
	private float PlayIconFloatAnimation() { }

	// RVA: 0x1A01C90 Offset: 0x1A01C90 VA: 0x1A01C90 Slot: 13
	protected override void OnClick() { }

	[CompilerGenerated]
	// RVA: 0x1A0218C Offset: 0x1A0218C VA: 0x1A0218C
	private void <PlayRewardCollapseAnimation>b__36_0() { }

	[CompilerGenerated]
	// RVA: 0x1A02250 Offset: 0x1A02250 VA: 0x1A02250
	private void <PlayGuaranteeRewardCollapseAnimation>b__37_0() { }

	[CompilerGenerated]
	// RVA: 0x1A0235C Offset: 0x1A0235C VA: 0x1A0235C
	private void <PlayGuaranteeRewardCollapseAnimation>b__37_1() { }

	// RVA: 0x1A02420 Offset: 0x1A02420 VA: 0x1A02420
	public void <>iFixBaseProxy_Init(IWL26SYSBoardGridData P0) { }

	// RVA: 0x1A02428 Offset: 0x1A02428 VA: 0x1A02428
	public void <>iFixBaseProxy_Reset(IWL26SYSBoardGridData P0) { }

	// RVA: 0x1A02430 Offset: 0x1A02430 VA: 0x1A02430
	public void <>iFixBaseProxy_Update(float P0) { }

	// RVA: 0x1A02438 Offset: 0x1A02438 VA: 0x1A02438
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x1A02440 Offset: 0x1A02440 VA: 0x1A02440
	public void <>iFixBaseProxy_CancelPresentation() { }

	// RVA: 0x1A02448 Offset: 0x1A02448 VA: 0x1A02448
	public float <>iFixBaseProxy_PlayFlow(IWL26SYSBoardFlowData P0) { }

	// RVA: 0x1A02450 Offset: 0x1A02450 VA: 0x1A02450
	public void <>iFixBaseProxy_OnClick() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ERewardVisualState // TypeDefIndex: 15560
{

	// Fields
	public int value__; // 0x0
	public const UIWL26SYSBoardGridObjectReward.ERewardVisualState Normal = 0;
	public const UIWL26SYSBoardGridObjectReward.ERewardVisualState Collapsing = 1;
	public const UIWL26SYSBoardGridObjectReward.ERewardVisualState Collapsed = 2;
}
