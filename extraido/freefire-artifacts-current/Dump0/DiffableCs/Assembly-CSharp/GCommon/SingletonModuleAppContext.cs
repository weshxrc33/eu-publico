// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public static class SingletonModuleAppContext // TypeDefIndex: 38705
{

	// Fields
	private static List<ISingletonModule> Modules; // 0x0

	// Methods

	// RVA: 0x711B574 Offset: 0x711B574 VA: 0x711B574
	internal static void RegisterModule(ISingletonModule module) { }

	// RVA: 0x711B684 Offset: 0x711B684 VA: 0x711B684
	public static void InitModules() { }

	// RVA: 0x711B8C0 Offset: 0x711B8C0 VA: 0x711B8C0
	public static void CleanupModules() { }

	// RVA: 0x711BAC0 Offset: 0x711BAC0 VA: 0x711BAC0
	public static void CleanupWhenRegionChange() { }

	// RVA: 0x711BD30 Offset: 0x711BD30 VA: 0x711BD30
	private static void .cctor() { }
}
