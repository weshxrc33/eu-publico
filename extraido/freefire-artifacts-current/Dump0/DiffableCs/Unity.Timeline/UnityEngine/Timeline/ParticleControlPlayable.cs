// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
public class ParticleControlPlayable : PlayableBehaviour // TypeDefIndex: 43657
{

	// Fields
	private const float kUnsetTime = 340282350000000000000000000000000000000;
	private float m_LastPlayableTime; // 0x10
	private float m_LastParticleTime; // 0x14
	private uint m_RandomSeed; // 0x18
	[CompilerGenerated]
	private ParticleSystem <particleSystem>k__BackingField; // 0x20

	// Properties
	public ParticleSystem particleSystem { get; set; }

	// Methods

	// RVA: 0x8CFD62C Offset: 0x8CFD62C VA: 0x8CFD62C
	public static ScriptPlayable<ParticleControlPlayable> Create(PlayableGraph graph, ParticleSystem component, uint randomSeed) { }

	[CompilerGenerated]
	// RVA: 0x8CFD878 Offset: 0x8CFD878 VA: 0x8CFD878
	public ParticleSystem get_particleSystem() { }

	[CompilerGenerated]
	// RVA: 0x8CFD880 Offset: 0x8CFD880 VA: 0x8CFD880
	private void set_particleSystem(ParticleSystem value) { }

	// RVA: 0x8CFD7E0 Offset: 0x8CFD7E0 VA: 0x8CFD7E0
	public void Initialize(ParticleSystem ps, uint randomSeed) { }

	// RVA: 0x8CFD888 Offset: 0x8CFD888 VA: 0x8CFD888
	private static void SetRandomSeed(ParticleSystem particleSystem, uint randomSeed) { }

	// RVA: 0x8CFD9F4 Offset: 0x8CFD9F4 VA: 0x8CFD9F4 Slot: 19
	public override void PrepareFrame(Playable playable, FrameData data) { }

	// RVA: 0x8CFDD80 Offset: 0x8CFDD80 VA: 0x8CFDD80 Slot: 17
	public override void OnBehaviourPlay(Playable playable, FrameData info) { }

	// RVA: 0x8CFDD8C Offset: 0x8CFDD8C VA: 0x8CFDD8C Slot: 18
	public override void OnBehaviourPause(Playable playable, FrameData info) { }

	// RVA: 0x8CFDCB8 Offset: 0x8CFDCB8 VA: 0x8CFDCB8
	private void Simulate(float time, bool restart) { }

	// RVA: 0x8CFDD98 Offset: 0x8CFDD98 VA: 0x8CFDD98
	public void .ctor() { }
}
