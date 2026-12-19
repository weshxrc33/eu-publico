// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public static class ThunderFlashRegistry // TypeDefIndex: 38731
{

	// Fields
	private static readonly List<ThunderFlashTarget> s_LightningNodes; // 0x0
	private static readonly List<ThunderFlashTarget> s_Windows; // 0x8
	private static readonly List<ThunderFlashTarget> s_Animations; // 0x10

	// Properties
	public static List<ThunderFlashTarget> LightningNodes { get; }
	public static List<ThunderFlashTarget> Windows { get; }
	public static List<ThunderFlashTarget> Animations { get; }

	// Methods

	// RVA: 0x71337D0 Offset: 0x71337D0 VA: 0x71337D0
	public static List<ThunderFlashTarget> get_LightningNodes() { }

	// RVA: 0x713384C Offset: 0x713384C VA: 0x713384C
	public static List<ThunderFlashTarget> get_Windows() { }

	// RVA: 0x71338C8 Offset: 0x71338C8 VA: 0x71338C8
	public static List<ThunderFlashTarget> get_Animations() { }

	// RVA: 0x7133944 Offset: 0x7133944 VA: 0x7133944
	public static void Register(ThunderFlashTarget target) { }

	// RVA: 0x7133B10 Offset: 0x7133B10 VA: 0x7133B10
	public static void Unregister(ThunderFlashTarget target) { }

	// RVA: 0x7133C3C Offset: 0x7133C3C VA: 0x7133C3C
	private static void .cctor() { }
}
