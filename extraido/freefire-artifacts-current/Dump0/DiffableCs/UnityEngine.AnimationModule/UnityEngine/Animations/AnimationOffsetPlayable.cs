// Dll : UnityEngine.AnimationModule.dll
// Namespace: UnityEngine.Animations
[NativeHeader("Modules/Animation/Director/AnimationOffsetPlayable.h")]
[NativeHeader("Modules/Animation/ScriptBindings/AnimationOffsetPlayable.bindings.h")]
[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[StaticAccessor("AnimationOffsetPlayableBindings")]
[RequiredByNativeCode()]
internal struct AnimationOffsetPlayable : IPlayable, IEquatable<AnimationOffsetPlayable> // TypeDefIndex: 43838
{

	// Fields
	private PlayableHandle m_Handle; // 0x0
	private static readonly AnimationOffsetPlayable m_NullPlayable; // 0x0

	// Methods

	// RVA: 0x8D2B7D0 Offset: 0x8D2B7D0 VA: 0x8D2B7D0
	public static AnimationOffsetPlayable Create(PlayableGraph graph, Vector3 position, Quaternion rotation, int inputCount) { }

	// RVA: 0x8D2B8CC Offset: 0x8D2B8CC VA: 0x8D2B8CC
	private static PlayableHandle CreateHandle(PlayableGraph graph, Vector3 position, Quaternion rotation, int inputCount) { }

	// RVA: 0x8D2BAB0 Offset: 0x8D2BAB0 VA: 0x8D2BAB0
	internal void .ctor(PlayableHandle handle) { }

	// RVA: 0x8D2BC9C Offset: 0x8D2BC9C VA: 0x8D2BC9C Slot: 4
	public PlayableHandle GetHandle() { }

	// RVA: 0x8D2BCB4 Offset: 0x8D2BCB4 VA: 0x8D2BCB4
	public static Playable op_Implicit(AnimationOffsetPlayable playable) { }

	// RVA: 0x8D2BD38 Offset: 0x8D2BD38 VA: 0x8D2BD38 Slot: 5
	public bool Equals(AnimationOffsetPlayable other) { }

	[NativeThrows]
	// RVA: 0x8D2BBCC Offset: 0x8D2BBCC VA: 0x8D2BBCC
	private static bool CreateHandleInternal(PlayableGraph graph, Vector3 position, Quaternion rotation, ref PlayableHandle handle) { }

	// RVA: 0x8D2BF30 Offset: 0x8D2BF30 VA: 0x8D2BF30
	private static void .cctor() { }

	// RVA: 0x8D2BEB0 Offset: 0x8D2BEB0 VA: 0x8D2BEB0
	private static bool CreateHandleInternal_Injected(ref PlayableGraph graph, ref Vector3 position, ref Quaternion rotation, ref PlayableHandle handle) { }
}
