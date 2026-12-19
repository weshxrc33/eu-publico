// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Audio
public class SoundInstancePool_Unity : SoundInstancePool<SoundInstance_Unity>, IReusableObjectOwner // TypeDefIndex: 39543
{

	// Methods

	// RVA: 0x7323B04 Offset: 0x7323B04 VA: 0x7323B04
	internal SoundInstance_Unity GetOrCreateInstance(ResourceID audioSourceID) { }

	// RVA: 0x732DED4 Offset: 0x732DED4 VA: 0x732DED4 Slot: 6
	public void OnReusableObjectRecycled(ResourceID rID, GameObject obj) { }

	// RVA: 0x7324278 Offset: 0x7324278 VA: 0x7324278
	public void AutoRecycleStoppedInstances() { }

	// RVA: 0x732E004 Offset: 0x732E004 VA: 0x732E004
	public bool StopByPredicate(Predicate<SoundInstance_Unity> predicate) { }

	// RVA: 0x732E164 Offset: 0x732E164 VA: 0x732E164
	public bool StopAll() { }

	// RVA: 0x732E16C Offset: 0x732E16C VA: 0x732E16C
	public bool StopAllSoundsByEmitter(GameObject emitter) { }

	// RVA: 0x732E244 Offset: 0x732E244 VA: 0x732E244
	public bool StopAllOneShotSounds() { }

	// RVA: 0x732E34C Offset: 0x732E34C VA: 0x732E34C
	public bool StopAllLoopingSounds() { }

	// RVA: 0x732E454 Offset: 0x732E454 VA: 0x732E454 Slot: 5
	internal override void Clear() { }

	// RVA: 0x7325B1C Offset: 0x7325B1C VA: 0x7325B1C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 39541
{

	// Fields
	public static readonly SoundInstancePool_Unity.<>c <>9; // 0x0
	public static Predicate<SoundInstance_Unity> <>9__6_0; // 0x8
	public static Predicate<SoundInstance_Unity> <>9__7_0; // 0x10

	// Methods

	// RVA: 0x732E4B4 Offset: 0x732E4B4 VA: 0x732E4B4
	private static void .cctor() { }

	// RVA: 0x732E518 Offset: 0x732E518 VA: 0x732E518
	public void .ctor() { }

	// RVA: 0x732E520 Offset: 0x732E520 VA: 0x732E520
	internal bool <StopAllOneShotSounds>b__6_0(SoundInstance_Unity s) { }

	// RVA: 0x732E5FC Offset: 0x732E5FC VA: 0x732E5FC
	internal bool <StopAllLoopingSounds>b__7_0(SoundInstance_Unity s) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass5_0 // TypeDefIndex: 39542
{

	// Fields
	public GameObject emitter; // 0x10

	// Methods

	// RVA: 0x732E23C Offset: 0x732E23C VA: 0x732E23C
	public void .ctor() { }

	// RVA: 0x732E6D0 Offset: 0x732E6D0 VA: 0x732E6D0
	internal bool <StopAllSoundsByEmitter>b__0(SoundInstance_Unity s) { }
}
