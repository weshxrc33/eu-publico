// Dll : UnityEngine.AnimationModule.dll
// Namespace: UnityEngine.Animations
[NativeHeader("Modules/Animation/ScriptBindings/AnimationPlayableOutput.bindings.h")]
[NativeHeader("Modules/Animation/Director/AnimationPlayableOutput.h")]
[StaticAccessor("AnimationPlayableOutputBindings")]
[NativeHeader(<HasExplicitThis>k__BackingField = , swigCPtr = , nullReferenceDelegate = , SpawnPointList = , )]
[RequiredByNativeCode(ToRatio = , CheckHelicopter = , m_AnimChangeDuration = , tokenReceivedDelegate = , , _uwr = , m_TrainResID = , m_SidewaysSlip = , CrystalSpawnPoints = , m_Point = , <Name>k__BackingField = , , <externRenderOverlaysBefore>k__BackingField = , app = , m_SidewaysDir = , SpawnPointList = , <>2__current = , m_ForwardSlip = , m_PropertyHashID = , m_ForwardSlip = , CheckHelicopter = , m_AnimChangeDuration = , tokenReceivedDelegate = , , _uwr = , m_StartPoint = , , invalidOperationDelegate = , , <externRenderOverlaysBefore>k__BackingField = , mDeIceWallInside = , WishingTree = , m_LerpBeginAnimColor = , m_SidewaysDir = , , Model = , CloseRoot = , SpawnPointList = , m_SidewaysSlip = , m_ForwardSlip = , m_Point = )]
public struct AnimationPlayableOutput : IPlayableOutput // TypeDefIndex: 43841
{

	// Fields
	private PlayableOutputHandle m_Handle; // 0x0

	// Properties
	public static AnimationPlayableOutput Null { get; }

	// Methods

	// RVA: 0x8D27774 Offset: 0x8D27774 VA: 0x8D27774
	public static AnimationPlayableOutput Create(PlayableGraph graph, string name, Animator target) { }

	// RVA: 0x8D2C120 Offset: 0x8D2C120 VA: 0x8D2C120
	internal void .ctor(PlayableOutputHandle handle) { }

	// RVA: 0x8D2C0A0 Offset: 0x8D2C0A0 VA: 0x8D2C0A0
	public static AnimationPlayableOutput get_Null() { }

	// RVA: 0x8D2C2A8 Offset: 0x8D2C2A8 VA: 0x8D2C2A8 Slot: 4
	public PlayableOutputHandle GetHandle() { }

	// RVA: 0x8D278A8 Offset: 0x8D278A8 VA: 0x8D278A8
	public static PlayableOutput op_Implicit(AnimationPlayableOutput output) { }

	// RVA: 0x8D2C2C0 Offset: 0x8D2C2C0 VA: 0x8D2C2C0
	public static AnimationPlayableOutput op_Explicit(PlayableOutput output) { }

	// RVA: 0x8D2C348 Offset: 0x8D2C348 VA: 0x8D2C348
	public Animator GetTarget() { }

	// RVA: 0x8D2C23C Offset: 0x8D2C23C VA: 0x8D2C23C
	public void SetTarget(Animator value) { }

	[NativeThrows]
	// RVA: 0x8D2C398 Offset: 0x8D2C398 VA: 0x8D2C398
	private static Animator InternalGetTarget(ref PlayableOutputHandle handle) { }

	[NativeThrows]
	// RVA: 0x8D2C438 Offset: 0x8D2C438 VA: 0x8D2C438
	private static void InternalSetTarget(ref PlayableOutputHandle handle, Animator target) { }
}
