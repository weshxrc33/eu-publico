// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Playables
public struct FrameData // TypeDefIndex: 42789
{

	// Fields
	internal ulong m_FrameID; // 0x0
	internal double m_DeltaTime; // 0x8
	internal float m_Weight; // 0x10
	internal float m_EffectiveWeight; // 0x14
	internal double m_EffectiveParentDelay; // 0x18
	internal float m_EffectiveParentSpeed; // 0x20
	internal float m_EffectiveSpeed; // 0x24
	internal FrameData.Flags m_Flags; // 0x28
	internal PlayableOutput m_Output; // 0x30

	// Properties
	public ulong frameId { get; }
	public float deltaTime { get; }
	public float weight { get; }
	public float effectiveSpeed { get; }
	public FrameData.EvaluationType evaluationType { get; }
	public bool seekOccurred { get; }
	public bool timeLooped { get; }
	public bool timeHeld { get; }
	public PlayableOutput output { get; }
	public PlayState effectivePlayState { get; }

	// Methods

	// RVA: 0x8DC1ED4 Offset: 0x8DC1ED4 VA: 0x8DC1ED4
	private bool HasFlags(FrameData.Flags flag) { }

	// RVA: 0x8DC1EF4 Offset: 0x8DC1EF4 VA: 0x8DC1EF4
	public ulong get_frameId() { }

	// RVA: 0x8DC1F04 Offset: 0x8DC1F04 VA: 0x8DC1F04
	public float get_deltaTime() { }

	// RVA: 0x8DC1F1C Offset: 0x8DC1F1C VA: 0x8DC1F1C
	public float get_weight() { }

	// RVA: 0x8DC1F2C Offset: 0x8DC1F2C VA: 0x8DC1F2C
	public float get_effectiveSpeed() { }

	// RVA: 0x8DC1F3C Offset: 0x8DC1F3C VA: 0x8DC1F3C
	public FrameData.EvaluationType get_evaluationType() { }

	// RVA: 0x8DC1F5C Offset: 0x8DC1F5C VA: 0x8DC1F5C
	public bool get_seekOccurred() { }

	// RVA: 0x8DC1F74 Offset: 0x8DC1F74 VA: 0x8DC1F74
	public bool get_timeLooped() { }

	// RVA: 0x8DC1F8C Offset: 0x8DC1F8C VA: 0x8DC1F8C
	public bool get_timeHeld() { }

	// RVA: 0x8DC1FA4 Offset: 0x8DC1FA4 VA: 0x8DC1FA4
	public PlayableOutput get_output() { }

	// RVA: 0x8DC1FBC Offset: 0x8DC1FBC VA: 0x8DC1FBC
	public PlayState get_effectivePlayState() { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
[Flags]
internal enum Flags // TypeDefIndex: 42787
{

	// Fields
	public int value__; // 0x0
	public const FrameData.Flags Evaluate = 1;
	public const FrameData.Flags SeekOccured = 2;
	public const FrameData.Flags Loop = 4;
	public const FrameData.Flags Hold = 8;
	public const FrameData.Flags EffectivePlayStateDelayed = 16;
	public const FrameData.Flags EffectivePlayStatePlaying = 32;
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
public enum EvaluationType // TypeDefIndex: 42788
{

	// Fields
	public int value__; // 0x0
	public const FrameData.EvaluationType Evaluate = 0;
	public const FrameData.EvaluationType Playback = 1;
}
