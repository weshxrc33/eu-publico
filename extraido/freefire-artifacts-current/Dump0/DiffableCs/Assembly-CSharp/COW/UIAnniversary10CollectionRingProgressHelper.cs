// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIAnniversary10CollectionRingProgressHelper // TypeDefIndex: 15885
{

	// Fields
	private const string SOLID_RING_NAME = "xian";
	private const string WRAP_SUFFIX = "_Wrap";
	private const int MASK_SHADER_LOD = 600;
	private const float MIN_U_LENGTH = 0.0001;
	private const int MAX_WINDOW_COUNT = 3;
	private const float MIN_ROTATING_SLOTS_PER_SECOND = 0.05;
	private const float FLOW_SETTLE_EPSILON = 0.001;
	private static readonly int MASK_ST_ID; // 0x0
	private static readonly int MAIN_ST_ID; // 0x4
	private static readonly int MAIN_PANNER_ID; // 0x8
	private static readonly int SIMPLE_MAIN_PANNER_ID; // 0xC
	private static readonly int DISSOLVE_ST_ID; // 0x10
	private static readonly int DISSOLVE_PANNER_ID; // 0x14
	private readonly List<Renderer> m_Renderers; // 0x10
	private readonly List<Vector4> m_AuthoredMaskST; // 0x18
	private readonly List<List<Renderer>> m_WrapRendererSets; // 0x20
	private readonly List<UIAnniversary10CollectionRingProgressHelper.MaskWindow> m_Windows; // 0x28
	private readonly List<UIAnniversary10CollectionRingProgressHelper.MaskWindow> m_AppliedWindows; // 0x30
	private readonly List<UIAnniversary10CollectionRingProgressHelper.FlowRenderer> m_FlowRenderers; // 0x38
	private readonly List<float> m_AnchorTravels; // 0x40
	private MaterialPropertyBlock m_PropertyBlock; // 0x48
	private Transform m_SolidRing; // 0x50
	private bool m_HasOverride; // 0x58
	private bool m_IsFlowSettled; // 0x59

	// Properties
	public bool IsBound { get; }

	// Methods

	// RVA: 0x1B2CCD8 Offset: 0x1B2CCD8 VA: 0x1B2CCD8
	public bool get_IsBound() { }

	// RVA: 0x1B2CD8C Offset: 0x1B2CD8C VA: 0x1B2CD8C
	public bool TryBind(VFXCreateHelper container, UIAnniversary10CollectionRingFlowSettings flowSettings) { }

	// RVA: 0x1B2DADC Offset: 0x1B2DADC VA: 0x1B2DADC
	public void AdvanceFlow(float slotsPerSecond, bool held, UIAnniversary10CollectionRingFlowSettings settings, float deltaTime, float unscaledDeltaTime) { }

	// RVA: 0x1B2DDA8 Offset: 0x1B2DDA8 VA: 0x1B2DDA8
	private static float EvaluateFlowTarget(UIAnniversary10CollectionRingFlowEffectSettings effect, float slotsPerSecond, bool rotating, bool held, UIAnniversary10CollectionRingFlowSettings settings) { }

	// RVA: 0x1B2DFF4 Offset: 0x1B2DFF4 VA: 0x1B2DFF4
	public void ResetFlow() { }

	// RVA: 0x1B2E108 Offset: 0x1B2E108 VA: 0x1B2E108
	private static UIAnniversary10CollectionRingFlowEffectSettings FindFlowEffect(string rendererName, UIAnniversary10CollectionRingFlowSettings settings) { }

	// RVA: 0x1B2D6A8 Offset: 0x1B2D6A8 VA: 0x1B2D6A8
	private void BindFlowRenderer(Renderer renderer, UIAnniversary10CollectionRingFlowSettings settings) { }

	// RVA: 0x1B2DE8C Offset: 0x1B2DE8C VA: 0x1B2DE8C
	private void WriteFlow(UIAnniversary10CollectionRingProgressHelper.FlowRenderer flow) { }

	// RVA: 0x1B2E22C Offset: 0x1B2E22C VA: 0x1B2E22C
	public void Apply(int openedCount, UITurntable table, UIAnniversary10CollectionRingProgressSettings settings, float progress = 1) { }

	// RVA: 0x1B2D350 Offset: 0x1B2D350 VA: 0x1B2D350
	public void Clear() { }

	// RVA: 0x1B2F3D8 Offset: 0x1B2F3D8 VA: 0x1B2F3D8
	public float GetEntranceProgress(int openedCount, UITurntable table, UIAnniversary10CollectionRingProgressSettings settings, List<int> animatedCards, float slot) { }

	// RVA: 0x1B2FAAC Offset: 0x1B2FAAC VA: 0x1B2FAAC
	private static float GetTravel(float u, bool towardZero, float uPeriod) { }

	// RVA: 0x1B2F96C Offset: 0x1B2F96C VA: 0x1B2F96C
	private static bool GrowsTowardZero(UITurntable table, UIAnniversary10CollectionRingProgressSettings settings) { }

	// RVA: 0x1B2FB50 Offset: 0x1B2FB50 VA: 0x1B2FB50
	private static float GetSweep(int openedCount, UITurntable table, out float start) { }

	// RVA: 0x1B2ED20 Offset: 0x1B2ED20 VA: 0x1B2ED20
	private static bool ResolveFullRingWindow(UITurntable table, UIAnniversary10CollectionRingProgressSettings settings, float progress, List<UIAnniversary10CollectionRingProgressHelper.MaskWindow> windows) { }

	// RVA: 0x1B2E848 Offset: 0x1B2E848 VA: 0x1B2E848
	private static bool ResolveWindows(int openedCount, UITurntable table, UIAnniversary10CollectionRingProgressSettings settings, float progress, List<UIAnniversary10CollectionRingProgressHelper.MaskWindow> windows) { }

	// RVA: 0x1B2E4B4 Offset: 0x1B2E4B4 VA: 0x1B2E4B4
	private void SetSolidRingVisible(bool visible) { }

	// RVA: 0x1B2EEC4 Offset: 0x1B2EEC4 VA: 0x1B2EEC4
	private void WriteMask(List<UIAnniversary10CollectionRingProgressHelper.MaskWindow> windows) { }

	// RVA: 0x1B2FCD0 Offset: 0x1B2FCD0 VA: 0x1B2FCD0
	private bool IsApplied(List<UIAnniversary10CollectionRingProgressHelper.MaskWindow> windows) { }

	// RVA: 0x1B302FC Offset: 0x1B302FC VA: 0x1B302FC
	private void WriteWindow(Renderer renderer, Vector4 authored, UIAnniversary10CollectionRingProgressHelper.MaskWindow window) { }

	// RVA: 0x1B2FE2C Offset: 0x1B2FE2C VA: 0x1B2FE2C
	private List<Renderer> CreateWrapRenderers() { }

	// RVA: 0x1B2E55C Offset: 0x1B2E55C VA: 0x1B2E55C
	private void RestoreMask() { }

	// RVA: 0x1B304E8 Offset: 0x1B304E8 VA: 0x1B304E8
	public void .ctor() { }

	// RVA: 0x1B3073C Offset: 0x1B3073C VA: 0x1B3073C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct MaskWindow // TypeDefIndex: 15883
{

	// Fields
	public float Scale; // 0x0
	public float Offset; // 0x4
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class FlowRenderer // TypeDefIndex: 15884
{

	// Fields
	public Renderer Renderer; // 0x10
	public int TextureSTID; // 0x18
	public Vector4 AuthoredST; // 0x1C
	public float UnitsPerSecond; // 0x2C
	public float Offset; // 0x30
	public float Multiplier; // 0x34
	public UIAnniversary10CollectionRingFlowEffectSettings Effect; // 0x38

	// Methods

	// RVA: 0x1B2E224 Offset: 0x1B2E224 VA: 0x1B2E224
	public void .ctor() { }
}
