// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[StaticAccessor("GizmoBindings")]
[NativeHeader(<HasExplicitThis>k__BackingField = , swigCPtr = , nullReferenceDelegate = , SpawnPointList = , )]
public sealed class Gizmos // TypeDefIndex: 42255
{

	// Properties
	public static Color color { get; set; }

	// Methods

	[NativeThrows]
	// RVA: 0x8D4FFFC Offset: 0x8D4FFFC VA: 0x8D4FFFC
	public static void DrawLine(Vector3 from, Vector3 to) { }

	[NativeThrows]
	// RVA: 0x8D500BC Offset: 0x8D500BC VA: 0x8D500BC
	public static void DrawWireSphere(Vector3 center, float radius) { }

	[NativeThrows]
	// RVA: 0x8D50180 Offset: 0x8D50180 VA: 0x8D50180
	public static void DrawSphere(Vector3 center, float radius) { }

	[NativeThrows]
	// RVA: 0x8D50244 Offset: 0x8D50244 VA: 0x8D50244
	public static void DrawWireCube(Vector3 center, Vector3 size) { }

	[NativeThrows]
	// RVA: 0x8D50304 Offset: 0x8D50304 VA: 0x8D50304
	public static void DrawCube(Vector3 center, Vector3 size) { }

	// RVA: 0x8D503C4 Offset: 0x8D503C4 VA: 0x8D503C4
	public static Color get_color() { }

	// RVA: 0x8D50468 Offset: 0x8D50468 VA: 0x8D50468
	public static void set_color(Color value) { }

	// RVA: 0x8D50520 Offset: 0x8D50520 VA: 0x8D50520
	public static void DrawRay(Vector3 from, Vector3 direction) { }

	// RVA: 0x8D50058 Offset: 0x8D50058 VA: 0x8D50058
	private static void DrawLine_Injected(ref Vector3 from, ref Vector3 to) { }

	// RVA: 0x8D5011C Offset: 0x8D5011C VA: 0x8D5011C
	private static void DrawWireSphere_Injected(ref Vector3 center, float radius) { }

	// RVA: 0x8D501E0 Offset: 0x8D501E0 VA: 0x8D501E0
	private static void DrawSphere_Injected(ref Vector3 center, float radius) { }

	// RVA: 0x8D502A0 Offset: 0x8D502A0 VA: 0x8D502A0
	private static void DrawWireCube_Injected(ref Vector3 center, ref Vector3 size) { }

	// RVA: 0x8D50360 Offset: 0x8D50360 VA: 0x8D50360
	private static void DrawCube_Injected(ref Vector3 center, ref Vector3 size) { }

	// RVA: 0x8D50418 Offset: 0x8D50418 VA: 0x8D50418
	private static void get_color_Injected(out Color ret) { }

	// RVA: 0x8D504D0 Offset: 0x8D504D0 VA: 0x8D504D0
	private static void set_color_Injected(ref Color value) { }
}
