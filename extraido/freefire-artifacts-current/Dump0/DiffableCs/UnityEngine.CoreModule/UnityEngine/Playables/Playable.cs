// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Playables
[RequiredByNativeCode]
public struct Playable : IPlayable, IEquatable<Playable> // TypeDefIndex: 42797
{

	// Fields
	private PlayableHandle m_Handle; // 0x0
	private static readonly Playable m_NullPlayable; // 0x0

	// Properties
	public static Playable Null { get; }

	// Methods

	// RVA: 0x8DC289C Offset: 0x8DC289C VA: 0x8DC289C
	public static Playable get_Null() { }

	// RVA: 0x8DC2918 Offset: 0x8DC2918 VA: 0x8DC2918
	public static Playable Create(PlayableGraph graph, int inputCount = 0) { }

	[VisibleToOtherModules]
	// RVA: 0x8DC2A48 Offset: 0x8DC2A48 VA: 0x8DC2A48
	internal void .ctor(PlayableHandle handle) { }

	// RVA: 0x8DC2A58 Offset: 0x8DC2A58 VA: 0x8DC2A58 Slot: 4
	public PlayableHandle GetHandle() { }

	// RVA: -1 Offset: -1
	public bool IsPlayableOfType<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x797C4B8 Offset: 0x797C4B8 VA: 0x797C4B8
	|-Playable.IsPlayableOfType<AnimatorControllerPlayable>
	|
	|-RVA: 0x797C5B4 Offset: 0x797C5B4 VA: 0x797C5B4
	|-Playable.IsPlayableOfType<AudioClipPlayable>
	|
	|-RVA: 0x797C6B0 Offset: 0x797C6B0 VA: 0x797C6B0
	|-Playable.IsPlayableOfType<AudioMixerPlayable>
	|
	|-RVA: 0x797C7AC Offset: 0x797C7AC VA: 0x797C7AC
	|-Playable.IsPlayableOfType<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: 0x8DC2A70 Offset: 0x8DC2A70 VA: 0x8DC2A70
	public Type GetPlayableType() { }

	// RVA: 0x8DC2C5C Offset: 0x8DC2C5C VA: 0x8DC2C5C Slot: 5
	public bool Equals(Playable other) { }

	// RVA: 0x8DC2E08 Offset: 0x8DC2E08 VA: 0x8DC2E08
	private static void .cctor() { }
}
