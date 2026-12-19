// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Playables
[RequiredByNativeCode]
public struct ScriptPlayableOutput : IPlayableOutput // TypeDefIndex: 42814
{

	// Fields
	private PlayableOutputHandle m_Handle; // 0x0

	// Properties
	public static ScriptPlayableOutput Null { get; }

	// Methods

	// RVA: 0x8DCAA30 Offset: 0x8DCAA30 VA: 0x8DCAA30
	public static ScriptPlayableOutput Create(PlayableGraph graph, string name) { }

	// RVA: 0x8DCAB9C Offset: 0x8DCAB9C VA: 0x8DCAB9C
	internal void .ctor(PlayableOutputHandle handle) { }

	// RVA: 0x8DCAAD0 Offset: 0x8DCAAD0 VA: 0x8DCAAD0
	public static ScriptPlayableOutput get_Null() { }

	// RVA: 0x8DCAD2C Offset: 0x8DCAD2C VA: 0x8DCAD2C Slot: 4
	public PlayableOutputHandle GetHandle() { }

	// RVA: 0x8DCAACC Offset: 0x8DCAACC VA: 0x8DCAACC
	public static PlayableOutput op_Implicit(ScriptPlayableOutput output) { }
}
