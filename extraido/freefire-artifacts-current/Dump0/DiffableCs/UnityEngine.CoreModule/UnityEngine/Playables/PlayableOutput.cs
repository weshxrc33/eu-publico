// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Playables
[RequiredByNativeCode]
public struct PlayableOutput : IPlayableOutput, IEquatable<PlayableOutput> // TypeDefIndex: 42809
{

	// Fields
	private PlayableOutputHandle m_Handle; // 0x0
	private static readonly PlayableOutput m_NullPlayableOutput; // 0x0

	// Properties
	public static PlayableOutput Null { get; }

	// Methods

	// RVA: 0x8DC33A4 Offset: 0x8DC33A4 VA: 0x8DC33A4
	public static PlayableOutput get_Null() { }

	[VisibleToOtherModules]
	// RVA: 0x8DC39E4 Offset: 0x8DC39E4 VA: 0x8DC39E4
	internal void .ctor(PlayableOutputHandle handle) { }

	// RVA: 0x8DC8E4C Offset: 0x8DC8E4C VA: 0x8DC8E4C Slot: 4
	public PlayableOutputHandle GetHandle() { }

	// RVA: -1 Offset: -1
	public bool IsPlayableOutputOfType<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7984A54 Offset: 0x7984A54 VA: 0x7984A54
	|-PlayableOutput.IsPlayableOutputOfType<AnimationPlayableOutput>
	|
	|-RVA: 0x7984B50 Offset: 0x7984B50 VA: 0x7984B50
	|-PlayableOutput.IsPlayableOutputOfType<AudioPlayableOutput>
	|
	|-RVA: 0x7984C4C Offset: 0x7984C4C VA: 0x7984C4C
	|-PlayableOutput.IsPlayableOutputOfType<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: 0x8DC8E64 Offset: 0x8DC8E64 VA: 0x8DC8E64 Slot: 5
	public bool Equals(PlayableOutput other) { }

	// RVA: 0x8DC9010 Offset: 0x8DC9010 VA: 0x8DC9010
	private static void .cctor() { }
}
