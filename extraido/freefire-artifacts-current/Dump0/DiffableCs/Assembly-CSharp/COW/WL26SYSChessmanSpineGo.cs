// Dll : Assembly-CSharp.dll
// Namespace: COW
public sealed class WL26SYSChessmanSpineGo : WL26SYSSpineGo // TypeDefIndex: 15575
{

	// Fields
	private const string IDLE_ANIMATION_FORMAT = "Yeti_Idle_{0}";
	private const string JUMP_ANIMATION_FORMAT = "Yeti_Jump_{0}";
	private const string JUMP_FAST_ANIMATION_FORMAT = "Yeti_Jump_Fast_{0}";
	private const string LEFT_ANIMATION_SUFFIX = "L";
	private const string RIGHT_ANIMATION_SUFFIX = "R";
	private const int JUMP_FRAME_COUNT = 10;
	private const int JUMP_MOVE_START_FRAME = 2;
	private const int JUMP_MOVE_END_FRAME = 6;
	private const int JUMP_FAST_FRAME_COUNT = 8;
	private const int JUMP_FAST_MOVE_START_FRAME = 2;
	private const int JUMP_FAST_MOVE_END_FRAME = 6;
	private bool m_IsFacingRight; // 0xF5

	// Methods

	// RVA: 0x1A09CE4 Offset: 0x1A09CE4 VA: 0x1A09CE4 Slot: 6
	protected override void OnOnEffectGoLoadedCompleteCallback(Object obj, Transform parent) { }

	// RVA: 0x1A09D68 Offset: 0x1A09D68 VA: 0x1A09D68
	public void PlayIdleAnimation() { }

	// RVA: 0x1A09FD4 Offset: 0x1A09FD4 VA: 0x1A09FD4
	public void ForcePlayIdleAnimation() { }

	// RVA: 0x1A0A144 Offset: 0x1A0A144 VA: 0x1A0A144
	public float JumpTo(Vector3 position, bool fast) { }

	[IDTag(1)]
	// RVA: 0x1A0A2B8 Offset: 0x1A0A2B8 VA: 0x1A0A2B8 Slot: 12
	public override void SetDirection(EWL26SYSChessmanMovementDirection direction) { }

	[IDTag(0)]
	// RVA: 0x1A0A324 Offset: 0x1A0A324 VA: 0x1A0A324
	public void SetDirection(EWL26SYSChessmanMovementDirection direction, bool isAttachedToSnowOwl, bool isParentMirrored) { }

	// RVA: 0x1A09E24 Offset: 0x1A09E24 VA: 0x1A09E24
	private string GetDirectionalAnimationName(string animationFormat) { }

	// RVA: 0x1A09EE0 Offset: 0x1A09EE0 VA: 0x1A09EE0
	private bool IsPlayingAnimation(string animationName, bool loop) { }

	// RVA: 0x1A0A0D8 Offset: 0x1A0A0D8 VA: 0x1A0A0D8
	private bool IsMixingAnimation() { }

	// RVA: 0x1A0A4D8 Offset: 0x1A0A4D8 VA: 0x1A0A4D8
	private TrackEntry GetCurrentTrackEntry() { }

	// RVA: 0x1A0A5F0 Offset: 0x1A0A5F0 VA: 0x1A0A5F0
	public void .ctor() { }

	// RVA: 0x1A0A604 Offset: 0x1A0A604 VA: 0x1A0A604
	public void <>iFixBaseProxy_OnOnEffectGoLoadedCompleteCallback(Object P0, Transform P1) { }

	// RVA: 0x1A0A608 Offset: 0x1A0A608 VA: 0x1A0A608
	public void <>iFixBaseProxy_SetDirection(EWL26SYSChessmanMovementDirection P0) { }
}
