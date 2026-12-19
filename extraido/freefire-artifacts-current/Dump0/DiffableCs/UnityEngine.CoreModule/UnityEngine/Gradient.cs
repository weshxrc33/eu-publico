// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Export/Math/Gradient.bindings.h")]
[RequiredByNativeCode]
public class Gradient : IEquatable<Gradient> // TypeDefIndex: 42370
{

	// Fields
	internal IntPtr m_Ptr; // 0x10

	// Properties
	public GradientColorKey[] colorKeys { get; set; }
	public GradientAlphaKey[] alphaKeys { get; }

	// Methods

	[FreeFunction(Name = "Gradient_Bindings::Init", IsThreadSafe = true)]
	// RVA: 0x8D89AB0 Offset: 0x8D89AB0 VA: 0x8D89AB0
	private static IntPtr Init() { }

	[FreeFunction(Name = "Gradient_Bindings::Cleanup", IsThreadSafe = true, HasExplicitThis = true)]
	// RVA: 0x8D89AF0 Offset: 0x8D89AF0 VA: 0x8D89AF0
	private void Cleanup() { }

	[FreeFunction("Gradient_Bindings::Internal_Equals", IsThreadSafe = true, HasExplicitThis = true)]
	// RVA: 0x8D89B40 Offset: 0x8D89B40 VA: 0x8D89B40
	private bool Internal_Equals(IntPtr other) { }

	[RequiredByNativeCode]
	// RVA: 0x8D89BA4 Offset: 0x8D89BA4 VA: 0x8D89BA4
	public void .ctor() { }

	// RVA: 0x8D89C00 Offset: 0x8D89C00 VA: 0x8D89C00 Slot: 1
	protected override void Finalize() { }

	[FreeFunction(Name = "Gradient_Bindings::Evaluate", IsThreadSafe = true, HasExplicitThis = true)]
	// RVA: 0x8D89CB8 Offset: 0x8D89CB8 VA: 0x8D89CB8
	public Color Evaluate(float time) { }

	[FreeFunction("Gradient_Bindings::GetColorKeys", IsThreadSafe = true, HasExplicitThis = true)]
	// RVA: 0x8D89DA0 Offset: 0x8D89DA0 VA: 0x8D89DA0
	public GradientColorKey[] get_colorKeys() { }

	[FreeFunction("Gradient_Bindings::SetColorKeys", IsThreadSafe = true, HasExplicitThis = true)]
	// RVA: 0x8D89DF0 Offset: 0x8D89DF0 VA: 0x8D89DF0
	public void set_colorKeys(GradientColorKey[] value) { }

	[FreeFunction("Gradient_Bindings::GetAlphaKeys", IsThreadSafe = true, HasExplicitThis = true)]
	// RVA: 0x8D89E54 Offset: 0x8D89E54 VA: 0x8D89E54
	public GradientAlphaKey[] get_alphaKeys() { }

	[FreeFunction(Name = "Gradient_Bindings::SetKeys", IsThreadSafe = true, HasExplicitThis = true)]
	// RVA: 0x8D89EA4 Offset: 0x8D89EA4 VA: 0x8D89EA4
	public void SetKeys(GradientColorKey[] colorKeys, GradientAlphaKey[] alphaKeys) { }

	// RVA: 0x8D89F10 Offset: 0x8D89F10 VA: 0x8D89F10 Slot: 0
	public override bool Equals(object o) { }

	// RVA: 0x8D8A0C4 Offset: 0x8D8A0C4 VA: 0x8D8A0C4 Slot: 4
	public bool Equals(Gradient other) { }

	// RVA: 0x8D8A1B0 Offset: 0x8D8A1B0 VA: 0x8D8A1B0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8D89D28 Offset: 0x8D89D28 VA: 0x8D89D28
	private void Evaluate_Injected(float time, out Color ret) { }
}
