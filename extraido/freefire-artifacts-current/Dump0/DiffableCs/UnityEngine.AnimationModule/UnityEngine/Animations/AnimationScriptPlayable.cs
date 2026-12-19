// Dll : UnityEngine.AnimationModule.dll
// Namespace: UnityEngine.Animations
[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[NativeHeader("Modules/Animation/ScriptBindings/AnimationScriptPlayable.bindings.h")]
[RequiredByNativeCode]
[StaticAccessor("AnimationScriptPlayableBindings")]
[MovedFrom(activeSceneChanged = , mAreaOccupied = , messageId = , CheckHelicopter = , )]
[NativeHeader(m_Materials = , Radius = , systemDelegate = , ioDelegate = , CheckPortal = , , Model = , PlayerMaxRequestsPerDay = , <Header>k__BackingField = , "Runtime/Director/Core/HPlayableGraph.h")]
public struct AnimationScriptPlayable : IPlayable, IEquatable<AnimationScriptPlayable> // TypeDefIndex: 43844
{

	// Fields
	private PlayableHandle m_Handle; // 0x0
	private static readonly AnimationScriptPlayable m_NullPlayable; // 0x0

	// Methods

	// RVA: 0x8D2CF94 Offset: 0x8D2CF94 VA: 0x8D2CF94
	internal void .ctor(PlayableHandle handle) { }

	// RVA: 0x8D2D0B8 Offset: 0x8D2D0B8 VA: 0x8D2D0B8 Slot: 4
	public PlayableHandle GetHandle() { }

	// RVA: 0x8D2D0D0 Offset: 0x8D2D0D0 VA: 0x8D2D0D0 Slot: 5
	public bool Equals(AnimationScriptPlayable other) { }

	// RVA: 0x8D2D270 Offset: 0x8D2D270 VA: 0x8D2D270
	private static void .cctor() { }
}
