// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Playables
public struct PlayableBinding // TypeDefIndex: 42802
{

	// Fields
	private string m_StreamName; // 0x0
	private Object m_SourceObject; // 0x8
	private Type m_SourceBindingType; // 0x10
	private PlayableBinding.CreateOutputMethod m_CreateOutputMethod; // 0x18
	public static readonly PlayableBinding[] None; // 0x0
	public static readonly double DefaultDuration; // 0x8

	// Properties
	public string streamName { get; }
	public Object sourceObject { get; }
	public Type outputTargetType { get; }

	// Methods

	// RVA: 0x8DC3274 Offset: 0x8DC3274 VA: 0x8DC3274
	public string get_streamName() { }

	// RVA: 0x8DC3284 Offset: 0x8DC3284 VA: 0x8DC3284
	public Object get_sourceObject() { }

	// RVA: 0x8DC3294 Offset: 0x8DC3294 VA: 0x8DC3294
	public Type get_outputTargetType() { }

	// RVA: 0x8DC32A4 Offset: 0x8DC32A4 VA: 0x8DC32A4
	internal PlayableOutput CreateOutput(PlayableGraph graph) { }

	[VisibleToOtherModules]
	// RVA: 0x8DC3428 Offset: 0x8DC3428 VA: 0x8DC3428
	internal static PlayableBinding CreateInternal(string name, Object sourceObject, Type sourceType, PlayableBinding.CreateOutputMethod createFunction) { }

	// RVA: 0x8DC34B8 Offset: 0x8DC34B8 VA: 0x8DC34B8
	private static void .cctor() { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
[VisibleToOtherModules]
internal sealed class CreateOutputMethod : MulticastDelegate // TypeDefIndex: 42801
{

	// Methods

	// RVA: 0x8DC3644 Offset: 0x8DC3644 VA: 0x8DC3644
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8DC36E8 Offset: 0x8DC36E8 VA: 0x8DC36E8 Slot: 13
	public virtual PlayableOutput Invoke(PlayableGraph graph, string name);
}
