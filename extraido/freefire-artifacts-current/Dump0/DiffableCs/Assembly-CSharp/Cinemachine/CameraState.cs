// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine
public struct CameraState // TypeDefIndex: 1463
{

	// Fields
	[CompilerGenerated]
	private LensSettings <Lens>k__BackingField; // 0x0
	[CompilerGenerated]
	private Vector3 <ReferenceUp>k__BackingField; // 0x28
	[CompilerGenerated]
	private Vector3 <ReferenceLookAt>k__BackingField; // 0x34
	public static Vector3 kNoPoint; // 0x0
	[CompilerGenerated]
	private Vector3 <RawPosition>k__BackingField; // 0x40
	[CompilerGenerated]
	private Quaternion <RawOrientation>k__BackingField; // 0x4C
	[CompilerGenerated]
	private Vector3 <PositionDampingBypass>k__BackingField; // 0x5C
	[CompilerGenerated]
	private float <ShotQuality>k__BackingField; // 0x68
	[CompilerGenerated]
	private Vector3 <PositionCorrection>k__BackingField; // 0x6C
	[CompilerGenerated]
	private Quaternion <OrientationCorrection>k__BackingField; // 0x78
	[CompilerGenerated]
	private CameraState.BlendHintValue <BlendHint>k__BackingField; // 0x88
	private CameraState.CustomBlendable mCustom0; // 0x90
	private CameraState.CustomBlendable mCustom1; // 0x98
	private CameraState.CustomBlendable mCustom2; // 0xA0
	private CameraState.CustomBlendable mCustom3; // 0xA8
	private List<CameraState.CustomBlendable> m_CustomOverflow; // 0xB0
	[CompilerGenerated]
	private int <NumCustomBlendables>k__BackingField; // 0xB8

	// Properties
	public LensSettings Lens { get; set; }
	public Vector3 ReferenceUp { get; set; }
	public Vector3 ReferenceLookAt { get; set; }
	public bool HasLookAt { get; }
	public Vector3 RawPosition { get; set; }
	public Quaternion RawOrientation { get; set; }
	public Vector3 PositionDampingBypass { get; set; }
	public float ShotQuality { get; set; }
	public Vector3 PositionCorrection { get; set; }
	public Quaternion OrientationCorrection { get; set; }
	public Vector3 CorrectedPosition { get; }
	public Quaternion CorrectedOrientation { get; }
	public Vector3 FinalPosition { get; }
	public Quaternion FinalOrientation { get; }
	public CameraState.BlendHintValue BlendHint { get; set; }
	public static CameraState Default { get; }
	public int NumCustomBlendables { get; set; }

	// Methods

	[IsReadOnly]
	[CompilerGenerated]
	// RVA: 0x20EFA18 Offset: 0x20EFA18 VA: 0x20EFA18
	public LensSettings get_Lens() { }

	[CompilerGenerated]
	// RVA: 0x20EFA40 Offset: 0x20EFA40 VA: 0x20EFA40
	public void set_Lens(LensSettings value) { }

	[CompilerGenerated]
	[IsReadOnly]
	// RVA: 0x20EFA68 Offset: 0x20EFA68 VA: 0x20EFA68
	public Vector3 get_ReferenceUp() { }

	[CompilerGenerated]
	// RVA: 0x20EFA80 Offset: 0x20EFA80 VA: 0x20EFA80
	public void set_ReferenceUp(Vector3 value) { }

	[IsReadOnly]
	[CompilerGenerated]
	// RVA: 0x20EFA98 Offset: 0x20EFA98 VA: 0x20EFA98
	public Vector3 get_ReferenceLookAt() { }

	[CompilerGenerated]
	// RVA: 0x20EFAB0 Offset: 0x20EFAB0 VA: 0x20EFAB0
	public void set_ReferenceLookAt(Vector3 value) { }

	// RVA: 0x20EFAC8 Offset: 0x20EFAC8 VA: 0x20EFAC8
	public bool get_HasLookAt() { }

	[IsReadOnly]
	[CompilerGenerated]
	// RVA: 0x20EFBE8 Offset: 0x20EFBE8 VA: 0x20EFBE8
	public Vector3 get_RawPosition() { }

	[CompilerGenerated]
	// RVA: 0x20EFC00 Offset: 0x20EFC00 VA: 0x20EFC00
	public void set_RawPosition(Vector3 value) { }

	[IsReadOnly]
	[CompilerGenerated]
	// RVA: 0x20EFC18 Offset: 0x20EFC18 VA: 0x20EFC18
	public Quaternion get_RawOrientation() { }

	[CompilerGenerated]
	// RVA: 0x20EFC30 Offset: 0x20EFC30 VA: 0x20EFC30
	public void set_RawOrientation(Quaternion value) { }

	[CompilerGenerated]
	[IsReadOnly]
	// RVA: 0x20EFC48 Offset: 0x20EFC48 VA: 0x20EFC48
	public Vector3 get_PositionDampingBypass() { }

	[CompilerGenerated]
	// RVA: 0x20EFC60 Offset: 0x20EFC60 VA: 0x20EFC60
	public void set_PositionDampingBypass(Vector3 value) { }

	[CompilerGenerated]
	[IsReadOnly]
	// RVA: 0x20EFC78 Offset: 0x20EFC78 VA: 0x20EFC78
	public float get_ShotQuality() { }

	[CompilerGenerated]
	// RVA: 0x20EFC88 Offset: 0x20EFC88 VA: 0x20EFC88
	public void set_ShotQuality(float value) { }

	[IsReadOnly]
	[CompilerGenerated]
	// RVA: 0x20EFC98 Offset: 0x20EFC98 VA: 0x20EFC98
	public Vector3 get_PositionCorrection() { }

	[CompilerGenerated]
	// RVA: 0x20EFCB0 Offset: 0x20EFCB0 VA: 0x20EFCB0
	public void set_PositionCorrection(Vector3 value) { }

	[IsReadOnly]
	[CompilerGenerated]
	// RVA: 0x20EFCC8 Offset: 0x20EFCC8 VA: 0x20EFCC8
	public Quaternion get_OrientationCorrection() { }

	[CompilerGenerated]
	// RVA: 0x20EFCE0 Offset: 0x20EFCE0 VA: 0x20EFCE0
	public void set_OrientationCorrection(Quaternion value) { }

	// RVA: 0x20EFCF8 Offset: 0x20EFCF8 VA: 0x20EFCF8
	public Vector3 get_CorrectedPosition() { }

	// RVA: 0x20EFDE8 Offset: 0x20EFDE8 VA: 0x20EFDE8
	public Quaternion get_CorrectedOrientation() { }

	// RVA: 0x20EFEE0 Offset: 0x20EFEE0 VA: 0x20EFEE0
	public Vector3 get_FinalPosition() { }

	// RVA: 0x20EFFD0 Offset: 0x20EFFD0 VA: 0x20EFFD0
	public Quaternion get_FinalOrientation() { }

	[CompilerGenerated]
	[IsReadOnly]
	// RVA: 0x20F017C Offset: 0x20F017C VA: 0x20F017C
	public CameraState.BlendHintValue get_BlendHint() { }

	[CompilerGenerated]
	// RVA: 0x20F018C Offset: 0x20F018C VA: 0x20F018C
	public void set_BlendHint(CameraState.BlendHintValue value) { }

	// RVA: 0x20F019C Offset: 0x20F019C VA: 0x20F019C
	public static CameraState get_Default() { }

	[CompilerGenerated]
	[IsReadOnly]
	// RVA: 0x20F044C Offset: 0x20F044C VA: 0x20F044C
	public int get_NumCustomBlendables() { }

	[CompilerGenerated]
	// RVA: 0x20F045C Offset: 0x20F045C VA: 0x20F045C
	private void set_NumCustomBlendables(int value) { }

	// RVA: 0x20F046C Offset: 0x20F046C VA: 0x20F046C
	public CameraState.CustomBlendable GetCustomBlendable(int index) { }

	// RVA: 0x20F05F8 Offset: 0x20F05F8 VA: 0x20F05F8
	private int FindCustomBlendable(Object custom) { }

	// RVA: 0x20F086C Offset: 0x20F086C VA: 0x20F086C
	public void AddCustomBlendable(CameraState.CustomBlendable b) { }

	// RVA: 0x20F0AB8 Offset: 0x20F0AB8 VA: 0x20F0AB8
	public static CameraState Lerp(CameraState stateA, CameraState stateB, float t) { }

	// RVA: 0x20F20F8 Offset: 0x20F20F8 VA: 0x20F20F8
	private static float InterpolateFOV(float fovA, float fovB, float dA, float dB, float t) { }

	// RVA: 0x20F2060 Offset: 0x20F2060 VA: 0x20F2060
	private static Vector3 ApplyPosBlendHint(Vector3 posA, CameraState.BlendHintValue hintA, Vector3 posB, CameraState.BlendHintValue hintB, Vector3 original, Vector3 blended) { }

	// RVA: 0x20F20A4 Offset: 0x20F20A4 VA: 0x20F20A4
	private static Quaternion ApplyRotBlendHint(Quaternion rotA, CameraState.BlendHintValue hintA, Quaternion rotB, CameraState.BlendHintValue hintB, Quaternion original, Quaternion blended) { }

	// RVA: 0x20F21F8 Offset: 0x20F21F8 VA: 0x20F21F8
	private Vector3 InterpolatePosition(Vector3 posA, Vector3 pivotA, Vector3 posB, Vector3 pivotB, float t) { }

	// RVA: 0x20F3154 Offset: 0x20F3154 VA: 0x20F3154
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum BlendHintValue // TypeDefIndex: 1461
{

	// Fields
	public int value__; // 0x0
	public const CameraState.BlendHintValue Nothing = 0;
	public const CameraState.BlendHintValue NoPosition = 1;
	public const CameraState.BlendHintValue NoOrientation = 2;
	public const CameraState.BlendHintValue NoTransform = 3;
	public const CameraState.BlendHintValue SphericalPositionBlend = 4;
	public const CameraState.BlendHintValue CylindricalPositionBlend = 8;
	public const CameraState.BlendHintValue RadialAimBlend = 16;
	public const CameraState.BlendHintValue IgnoreLookAtTarget = 32;
	public const CameraState.BlendHintValue NoLens = 64;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CustomBlendable // TypeDefIndex: 1462
{

	// Fields
	public Object m_Custom; // 0x10
	public float m_Weight; // 0x18

	// Methods

	// RVA: 0x20F05A8 Offset: 0x20F05A8 VA: 0x20F05A8
	public void .ctor(Object custom, float weight) { }
}
