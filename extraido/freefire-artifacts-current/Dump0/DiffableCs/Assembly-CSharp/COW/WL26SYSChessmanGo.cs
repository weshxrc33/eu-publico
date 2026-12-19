// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WL26SYSChessmanGo // TypeDefIndex: 15582
{

	// Fields
	private WL26SYSChessmanSpineGo m_ChessmanSpineGo; // 0x10
	private SnowOwlSpineGo m_SnowOwlSpineGo; // 0x18
	private List<SnowOwlSpineGo> m_DisappearingSnowOwlList; // 0x20
	private GameObject m_GameObject; // 0x28
	private Transform m_Trans; // 0x30
	private Transform m_AuroraParent; // 0x38
	private GameObject m_AuroraGo; // 0x40
	private uint m_AuroraEffectDestroyDelayKey; // 0x48
	private WL26SYSChessmanGo.EWL26SYSChessmanLinkState m_LinkState; // 0x4C
	private Nullable<EWL26SYSChessmanMovementDirection> m_CurrentGridDirection; // 0x50
	private Nullable<EWL26SYSChessmanMovementDirection> m_PendingGridDirection; // 0x58
	private Nullable<uint> m_RemainingSteps; // 0x60
	private const float SHOW_FADE_DURATION = 0.2;
	private const float AURORA_YETI_SHOW_ADVANCE_DURATION = 0.333;
	private readonly float SNOWOWL_CARRYING_HEIGHT; // 0x68

	// Properties
	public bool IsCarrying { get; }

	// Methods

	// RVA: 0x1A0B9D8 Offset: 0x1A0B9D8 VA: 0x1A0B9D8
	public bool get_IsCarrying() { }

	// RVA: 0x1A0BA3C Offset: 0x1A0BA3C VA: 0x1A0BA3C
	public void .ctor(GameObject gameObject, Transform auroraParent) { }

	// RVA: 0x1A0BC1C Offset: 0x1A0BC1C VA: 0x1A0BC1C
	private void RefreshSpineMovementEffects() { }

	// RVA: 0x1A0BD54 Offset: 0x1A0BD54 VA: 0x1A0BD54
	private void ApplyDirection(EWL26SYSChessmanMovementDirection direction) { }

	// RVA: 0x1A0BF34 Offset: 0x1A0BF34 VA: 0x1A0BF34
	public void ShowChessman(Vector3 position, EWL26SYSChessmanMovementDirection direction) { }

	// RVA: 0x1A0C36C Offset: 0x1A0C36C VA: 0x1A0C36C
	public float PlayAuroraEffect(string animationName, float duration, float speed) { }

	// RVA: 0x1A0C864 Offset: 0x1A0C864 VA: 0x1A0C864
	public void HideChessman() { }

	// RVA: 0x1A0CAFC Offset: 0x1A0CAFC VA: 0x1A0CAFC
	public void Destroy() { }

	// RVA: 0x1A0CF30 Offset: 0x1A0CF30 VA: 0x1A0CF30
	public void Update(float deltaTime) { }

	// RVA: 0x1A0C080 Offset: 0x1A0C080 VA: 0x1A0C080
	public void StopPresentation(bool stopAuroraEffect = true) { }

	// RVA: 0x1A0D0F8 Offset: 0x1A0D0F8 VA: 0x1A0D0F8
	public void Location(Vector3 position, bool islink, EWL26SYSChessmanMovementDirection direction) { }

	// RVA: 0x1A0D570 Offset: 0x1A0D570 VA: 0x1A0D570
	public float PlaySnowOwlAppearAnimation(Vector3 position, EWL26SYSChessmanMovementDirection direction, bool fast, out float catchDelay) { }

	// RVA: 0x1A0DB04 Offset: 0x1A0DB04 VA: 0x1A0DB04
	public float PlaySnowOwlDisappearAnimation(Vector3 position, EWL26SYSChessmanMovementDirection direction, bool fast) { }

	// RVA: 0x1A0DEA8 Offset: 0x1A0DEA8 VA: 0x1A0DEA8
	public void SetRemainingSteps(uint remainingSteps) { }

	// RVA: 0x1A0D080 Offset: 0x1A0D080 VA: 0x1A0D080
	public void HideRemainingSteps() { }

	// RVA: 0x1A0D9E4 Offset: 0x1A0D9E4 VA: 0x1A0D9E4
	private void TransferRemainingSteps() { }

	// RVA: 0x1A0E04C Offset: 0x1A0E04C VA: 0x1A0E04C
	public void FinishMoving() { }

	// RVA: 0x1A0E15C Offset: 0x1A0E15C VA: 0x1A0E15C
	public float MoveTo(Vector3 position, float duration, EWL26SYSChessmanMovementDirection direction, bool fast = false) { }

	// RVA: 0x1A0D804 Offset: 0x1A0D804 VA: 0x1A0D804
	private SnowOwlSpineGo CreateSnowOwl() { }

	// RVA: 0x1A0D434 Offset: 0x1A0D434 VA: 0x1A0D434
	private void RestoreLinkedSnowOwl(Vector3 position) { }

	// RVA: 0x1A0C948 Offset: 0x1A0C948 VA: 0x1A0C948
	private void UnlinkCurrentSnowOwl() { }

	// RVA: 0x1A0CD74 Offset: 0x1A0CD74 VA: 0x1A0CD74
	private void DestroyCurrentSnowOwl() { }

	// RVA: 0x1A0C674 Offset: 0x1A0C674 VA: 0x1A0C674
	private void ClearSnowOwlForAurora() { }

	// RVA: 0x1A0C9B4 Offset: 0x1A0C9B4 VA: 0x1A0C9B4
	private void HideDisappearingSnowOwls() { }

	// RVA: 0x1A0CE00 Offset: 0x1A0CE00 VA: 0x1A0CE00
	private void DestroyDisappearingSnowOwls() { }

	// RVA: 0x1A0CC34 Offset: 0x1A0CC34 VA: 0x1A0CC34
	private void StopAuroraEffect() { }

	// RVA: 0x1A0C72C Offset: 0x1A0C72C VA: 0x1A0C72C
	private void ScheduleAuroraEffectDestroy(float duration) { }

	// RVA: 0x1A0C1E0 Offset: 0x1A0C1E0 VA: 0x1A0C1E0
	private Vector3 ToLocalPosition(Vector3 worldPosition) { }

	[CompilerGenerated]
	// RVA: 0x1A0E354 Offset: 0x1A0E354 VA: 0x1A0E354
	private void <ScheduleAuroraEffectDestroy>b__43_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EWL26SYSChessmanLinkState // TypeDefIndex: 15579
{

	// Fields
	public int value__; // 0x0
	public const WL26SYSChessmanGo.EWL26SYSChessmanLinkState None = 0;
	public const WL26SYSChessmanGo.EWL26SYSChessmanLinkState Linking = 1;
	public const WL26SYSChessmanGo.EWL26SYSChessmanLinkState Linked = 2;
	public const WL26SYSChessmanGo.EWL26SYSChessmanLinkState Unlinking = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 15580
{

	// Fields
	public WL26SYSChessmanGo <>4__this; // 0x10
	public SnowOwlSpineGo linkingOwl; // 0x18
	public EWL26SYSChessmanMovementDirection direction; // 0x20

	// Methods

	// RVA: 0x1A0D7FC Offset: 0x1A0D7FC VA: 0x1A0D7FC
	public void .ctor() { }

	// RVA: 0x1A0E35C Offset: 0x1A0E35C VA: 0x1A0E35C
	internal void <PlaySnowOwlAppearAnimation>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass29_0 // TypeDefIndex: 15581
{

	// Fields
	public SnowOwlSpineGo owl; // 0x10
	public WL26SYSChessmanGo <>4__this; // 0x18
	public Vector3 position; // 0x20
	public EWL26SYSChessmanMovementDirection direction; // 0x2C

	// Methods

	// RVA: 0x1A0DEA0 Offset: 0x1A0DEA0 VA: 0x1A0DEA0
	public void .ctor() { }

	// RVA: 0x1A0E3E4 Offset: 0x1A0E3E4 VA: 0x1A0E3E4
	internal void <PlaySnowOwlDisappearAnimation>b__0() { }

	// RVA: 0x1A0E4B0 Offset: 0x1A0E4B0 VA: 0x1A0E4B0
	internal void <PlaySnowOwlDisappearAnimation>b__1() { }
}
