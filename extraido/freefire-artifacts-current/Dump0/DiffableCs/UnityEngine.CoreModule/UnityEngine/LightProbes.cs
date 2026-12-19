// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Export/Graphics/Graphics.bindings.h")]
public sealed class LightProbes : Object // TypeDefIndex: 42271
{

	// Fields
	[DebuggerBrowsable]
	[CompilerGenerated]
	private static Action lightProbesUpdated; // 0x0
	[DebuggerBrowsable]
	[CompilerGenerated]
	private static Action tetrahedralizationCompleted; // 0x8
	[CompilerGenerated]
	[DebuggerBrowsable]
	private static Action needsRetetrahedralization; // 0x10

	// Properties
	public Vector3[] positions { get; }
	public SphericalHarmonicsL2[] bakedProbes { get; set; }
	public int count { get; }
	public int cellCount { get; }
	[Obsolete("Use bakedProbes instead.", true)]
	[EditorBrowsable]
	public float[] coefficients { get; set; }

	// Methods

	// RVA: 0x8D54E84 Offset: 0x8D54E84 VA: 0x8D54E84
	private void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x8D54F0C Offset: 0x8D54F0C VA: 0x8D54F0C
	public static void add_lightProbesUpdated(Action value) { }

	[CompilerGenerated]
	// RVA: 0x8D54FCC Offset: 0x8D54FCC VA: 0x8D54FCC
	public static void remove_lightProbesUpdated(Action value) { }

	[RequiredByNativeCode]
	// RVA: 0x8D5508C Offset: 0x8D5508C VA: 0x8D5508C
	private static void Internal_CallLightProbesUpdatedFunction() { }

	[CompilerGenerated]
	// RVA: 0x8D550F4 Offset: 0x8D550F4 VA: 0x8D550F4
	public static void add_tetrahedralizationCompleted(Action value) { }

	[CompilerGenerated]
	// RVA: 0x8D551B8 Offset: 0x8D551B8 VA: 0x8D551B8
	public static void remove_tetrahedralizationCompleted(Action value) { }

	[RequiredByNativeCode]
	// RVA: 0x8D5527C Offset: 0x8D5527C VA: 0x8D5527C
	private static void Internal_CallTetrahedralizationCompletedFunction() { }

	[CompilerGenerated]
	// RVA: 0x8D552E4 Offset: 0x8D552E4 VA: 0x8D552E4
	public static void add_needsRetetrahedralization(Action value) { }

	[CompilerGenerated]
	// RVA: 0x8D553A8 Offset: 0x8D553A8 VA: 0x8D553A8
	public static void remove_needsRetetrahedralization(Action value) { }

	[RequiredByNativeCode]
	// RVA: 0x8D5546C Offset: 0x8D5546C VA: 0x8D5546C
	private static void Internal_CallNeedsRetetrahedralizationFunction() { }

	[FreeFunction]
	// RVA: 0x8D554D4 Offset: 0x8D554D4 VA: 0x8D554D4
	public static void Tetrahedralize() { }

	[FreeFunction]
	// RVA: 0x8D55514 Offset: 0x8D55514 VA: 0x8D55514
	public static void TetrahedralizeAsync() { }

	[FreeFunction]
	// RVA: 0x8D55554 Offset: 0x8D55554 VA: 0x8D55554
	public static void GetInterpolatedProbe(Vector3 position, Renderer renderer, out SphericalHarmonicsL2 probe) { }

	[FreeFunction]
	// RVA: 0x8D55628 Offset: 0x8D55628 VA: 0x8D55628
	internal static bool AreLightProbesAllowed(Renderer renderer) { }

	// RVA: 0x8D55678 Offset: 0x8D55678 VA: 0x8D55678
	public static void CalculateInterpolatedLightAndOcclusionProbes(Vector3[] positions, SphericalHarmonicsL2[] lightProbes, Vector4[] occlusionProbes) { }

	// RVA: 0x8D558C4 Offset: 0x8D558C4 VA: 0x8D558C4
	public static void CalculateInterpolatedLightAndOcclusionProbes(List<Vector3> positions, List<SphericalHarmonicsL2> lightProbes, List<Vector4> occlusionProbes) { }

	[NativeName("CalculateInterpolatedLightAndOcclusionProbes")]
	[FreeFunction]
	// RVA: 0x8D55844 Offset: 0x8D55844 VA: 0x8D55844
	internal static void CalculateInterpolatedLightAndOcclusionProbes_Internal(Vector3[] positions, int positionsCount, SphericalHarmonicsL2[] lightProbes, Vector4[] occlusionProbes) { }

	[NativeName("GetLightProbePositions")]
	[FreeFunction(HasExplicitThis = true)]
	// RVA: 0x8D55B6C Offset: 0x8D55B6C VA: 0x8D55B6C
	public Vector3[] get_positions() { }

	[FreeFunction(HasExplicitThis = true)]
	[NativeName("GetBakedCoefficients")]
	// RVA: 0x8D55BBC Offset: 0x8D55BBC VA: 0x8D55BBC
	public SphericalHarmonicsL2[] get_bakedProbes() { }

	[NativeName("SetBakedCoefficients")]
	[FreeFunction(HasExplicitThis = true)]
	// RVA: 0x8D55C0C Offset: 0x8D55C0C VA: 0x8D55C0C
	public void set_bakedProbes(SphericalHarmonicsL2[] value) { }

	[NativeName("GetLightProbeCount")]
	[FreeFunction(HasExplicitThis = true)]
	// RVA: 0x8D55C70 Offset: 0x8D55C70 VA: 0x8D55C70
	public int get_count() { }

	[FreeFunction(HasExplicitThis = true)]
	[NativeName("GetTetrahedraSize")]
	// RVA: 0x8D55CC0 Offset: 0x8D55CC0 VA: 0x8D55CC0
	public int get_cellCount() { }

	[FreeFunction]
	[NativeName("GetLightProbeCount")]
	// RVA: 0x8D55D10 Offset: 0x8D55D10 VA: 0x8D55D10
	internal static int GetCount() { }

	[Obsolete("Use GetInterpolatedProbe instead.", true)]
	[EditorBrowsable]
	// RVA: 0x8D55D50 Offset: 0x8D55D50 VA: 0x8D55D50
	public void GetInterpolatedLightProbe(Vector3 position, Renderer renderer, float[] coefficients) { }

	// RVA: 0x8D55D54 Offset: 0x8D55D54 VA: 0x8D55D54
	public float[] get_coefficients() { }

	// RVA: 0x8D55D9C Offset: 0x8D55D9C VA: 0x8D55D9C
	public void set_coefficients(float[] value) { }

	// RVA: 0x8D555BC Offset: 0x8D555BC VA: 0x8D555BC
	private static void GetInterpolatedProbe_Injected(ref Vector3 position, Renderer renderer, out SphericalHarmonicsL2 probe) { }
}
