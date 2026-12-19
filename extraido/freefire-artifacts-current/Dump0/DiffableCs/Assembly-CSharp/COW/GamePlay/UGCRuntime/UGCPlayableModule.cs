// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCPlayableModule : IUGCModule // TypeDefIndex: 38227
{

	// Fields
	public const int C_PLAYABLE_FLAG_RESET = 0;
	public const int C_PLAYABLE_FLAG_PLAYED = 1;
	public const int C_PLAYABLE_FLAG_WAIT = 2;
	private UGCRuntime ugcRuntime; // 0x10
	private UGCEntityDataStore entityModule; // 0x18
	private int guid; // 0x20
	private uint prevGameTime; // 0x24
	private GNFNPKLHPDD m_playableSystem; // 0x28
	private UGCParticlesUpdateSystem m_particlesUpdateSystem; // 0x30
	private UGCCubicBezierV2 m_uGCCubicBezierV2; // 0x38
	private UGCCubicBezier m_uGCCubicBezier; // 0x40

	// Properties
	public GNFNPKLHPDD playableSystem { get; set; }
	public UGCParticlesUpdateSystem particlesUpdateSystem { get; }
	public UGCCubicBezierV2 CubicBezierV2 { get; }
	public UGCCubicBezier CubicBezier { get; }

	// Methods

	// RVA: 0x6EE0CF4 Offset: 0x6EE0CF4 VA: 0x6EE0CF4
	public GNFNPKLHPDD get_playableSystem() { }

	// RVA: 0x6EE0D4C Offset: 0x6EE0D4C VA: 0x6EE0D4C
	public void set_playableSystem(GNFNPKLHPDD value) { }

	// RVA: 0x6EE0DBC Offset: 0x6EE0DBC VA: 0x6EE0DBC
	public UGCParticlesUpdateSystem get_particlesUpdateSystem() { }

	// RVA: 0x6EE0E1C Offset: 0x6EE0E1C VA: 0x6EE0E1C
	public UGCCubicBezierV2 get_CubicBezierV2() { }

	// RVA: 0x6EE0ED8 Offset: 0x6EE0ED8 VA: 0x6EE0ED8
	public UGCCubicBezier get_CubicBezier() { }

	// RVA: 0x6EE0F98 Offset: 0x6EE0F98 VA: 0x6EE0F98
	public UGCPlayableModule Create(UGCRuntime ugcRuntime) { }

	// RVA: 0x6EE1010 Offset: 0x6EE1010 VA: 0x6EE1010 Slot: 4
	public void Init(object[] args) { }

	// RVA: 0x6EE1264 Offset: 0x6EE1264 VA: 0x6EE1264 Slot: 6
	public void Destroy() { }

	// RVA: 0x6EE1434 Offset: 0x6EE1434 VA: 0x6EE1434 Slot: 5
	public void LoadParameters(Dictionary<object, object> parameters) { }

	// RVA: 0x6EE1498 Offset: 0x6EE1498 VA: 0x6EE1498
	public int allocateID() { }

	// RVA: 0x6EE14F8 Offset: 0x6EE14F8 VA: 0x6EE14F8
	public UGCLogicEntity NewTweenV2(EntityIndex entityIndex, long propID, object src, object dst, float duration, int style, List<object> controlPoints) { }

	// RVA: 0x6EE1ED0 Offset: 0x6EE1ED0 VA: 0x6EE1ED0
	public UGCLogicEntity NewTrajectory(UGCLogicEntity targetEntity, Vector3 initialVelocity, Vector3 acceleration, float maxDisplacement) { }

	// RVA: 0x6EE2320 Offset: 0x6EE2320 VA: 0x6EE2320
	public UGCLogicEntity NewPosFollow(UGCLogicEntity selfEntity, UGCLogicEntity targetEntity, Vector3 offset, int coordinateType) { }

	// RVA: 0x6EE2824 Offset: 0x6EE2824 VA: 0x6EE2824
	public UGCLogicEntity NewLookAt(UGCLogicEntity selfEntity, UGCLogicEntity targetEntity, Vector3 offset, int coordinateType) { }

	// RVA: 0x6EE2CE4 Offset: 0x6EE2CE4 VA: 0x6EE2CE4
	public UGCLogicEntity NewSelfRelative(EntityIndex entityIndex, long propID, object delta, float duration, int style, List<object> controlPoints) { }

	// RVA: 0x6EE34D8 Offset: 0x6EE34D8 VA: 0x6EE34D8
	public UGCLogicEntity NewSelfRelativeFrame(EntityIndex entityIndex, long propID, object delta, bool isSwitch) { }

	// RVA: 0x6EE3BA8 Offset: 0x6EE3BA8 VA: 0x6EE3BA8
	public UGCLogicEntity NewEffectEntity(string effectType, int loopType, bool autoPlay) { }

	// RVA: 0x6EE4144 Offset: 0x6EE4144 VA: 0x6EE4144
	public UGCLogicEntity CloneSoundEntity(UGCLogicEntity entityToClone) { }

	// RVA: 0x6EE4358 Offset: 0x6EE4358 VA: 0x6EE4358
	public void InitSoundEntityV2(string entityId, UGCLogicEntity entity) { }

	// RVA: 0x6EE44A4 Offset: 0x6EE44A4 VA: 0x6EE44A4
	public UGCLogicEntity NewAlongPathMotion(UGCLogicEntity targetEntity, UGCLogicEntity path, int style, float speed, bool tangentFacing, bool autoPlay) { }

	// RVA: 0x6EE488C Offset: 0x6EE488C VA: 0x6EE488C
	public UGCLogicEntity NewSyncedAlongPathMotion(UGCLogicEntity targetEntity, UGCLogicEntity path, int style, List<object> curve, float duration, bool tangentFacing, bool autoPlay) { }

	// RVA: 0x6EE3EAC Offset: 0x6EE3EAC VA: 0x6EE3EAC
	public void Play(string entityID, bool reset) { }

	// RVA: 0x6EE4D14 Offset: 0x6EE4D14 VA: 0x6EE4D14
	public void Reset(string entityID) { }

	// RVA: 0x6EE4010 Offset: 0x6EE4010 VA: 0x6EE4010
	public void Pause(string entityID) { }

	// RVA: 0x6EE4E48 Offset: 0x6EE4E48 VA: 0x6EE4E48
	public void Delete(UGCLogicEntity entity) { }

	// RVA: 0x6EE4ED4 Offset: 0x6EE4ED4 VA: 0x6EE4ED4
	public void .ctor() { }
}
