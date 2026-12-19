// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class VFXSoundReactorLevel : MonoBehaviour // TypeDefIndex: 38753
{

	// Fields
	[Range(0, 1)]
	public float Input; // 0x20
	[Header("Input Control")]
	public VFXSoundReactorLevel.LevelEffectType LevelType; // 0x24
	public List<Animation> Anims; // 0x28
	[Header("Trigger")]
	public float TriggerValue; // 0x30
	public VFXSoundReactorLevel.TriggerType TrigType; // 0x34
	public List<GameObject> VfxPrefabs; // 0x38
	public float VfxDuration; // 0x40
	private List<List<GameObject>> m_vfxPools; // 0x48
	private int m_maxVfxCount; // 0x50
	private int m_curActivedVfxCount; // 0x54
	[Header("Smooth Mode")]
	public VFXSoundReactorLevel.SmoothType InputSmoothType; // 0x58
	[Range(0, 4)]
	public float InputSmooth; // 0x5C
	private const float INPUT_DECREASE_BASE = 0.0000005;
	private const float INPUT_DECREASE_MULTIPLIER = 1.2;
	private float m_inputDecrease; // 0x60
	private float m_curInput; // 0x64
	private float m_curInputTemp; // 0x68
	private float m_cachedPow10InputSmooth; // 0x6C
	private List<AnimationState> m_cachedAnimationStates; // 0x70

	// Methods

	// RVA: 0x713D7CC Offset: 0x713D7CC VA: 0x713D7CC
	public void SetInput(float input) { }

	// RVA: 0x713D7D4 Offset: 0x713D7D4 VA: 0x713D7D4
	public void Start() { }

	// RVA: 0x713D7D8 Offset: 0x713D7D8 VA: 0x713D7D8
	public void Init() { }

	// RVA: 0x713D380 Offset: 0x713D380 VA: 0x713D380
	public void OnUpdate() { }

	// RVA: 0x713E384 Offset: 0x713E384 VA: 0x713E384
	private void OnDisable() { }

	// RVA: 0x713E0B0 Offset: 0x713E0B0 VA: 0x713E0B0
	private void SpawnVFX() { }

	[IteratorStateMachine]
	// RVA: 0x713E650 Offset: 0x713E650 VA: 0x713E650
	private IEnumerator VFXGC(GameObject vfx, int vfxId) { }

	// RVA: 0x713E388 Offset: 0x713E388 VA: 0x713E388
	private void PoolGC() { }

	// RVA: 0x713E758 Offset: 0x713E758 VA: 0x713E758
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LevelEffectType // TypeDefIndex: 38749
{

	// Fields
	public int value__; // 0x0
	public const VFXSoundReactorLevel.LevelEffectType Animation = 0;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SmoothType // TypeDefIndex: 38750
{

	// Fields
	public int value__; // 0x0
	public const VFXSoundReactorLevel.SmoothType Jump = 0;
	public const VFXSoundReactorLevel.SmoothType Sharpness = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum TriggerType // TypeDefIndex: 38751
{

	// Fields
	public int value__; // 0x0
	public const VFXSoundReactorLevel.TriggerType SpawnVFX = 0;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <VFXGC>d__28 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 38752
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public VFXSoundReactorLevel <>4__this; // 0x20
	public GameObject vfx; // 0x28
	public int vfxId; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x713E6EC Offset: 0x713E6EC VA: 0x713E6EC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x713E914 Offset: 0x713E914 VA: 0x713E914 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x713E918 Offset: 0x713E918 VA: 0x713E918 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x713EB28 Offset: 0x713EB28 VA: 0x713EB28 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x713EB30 Offset: 0x713EB30 VA: 0x713EB30 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x713EB70 Offset: 0x713EB70 VA: 0x713EB70 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
