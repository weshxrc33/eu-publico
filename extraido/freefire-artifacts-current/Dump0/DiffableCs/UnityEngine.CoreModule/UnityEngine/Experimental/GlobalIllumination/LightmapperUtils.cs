// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Experimental.GlobalIllumination
public static class LightmapperUtils // TypeDefIndex: 42829
{

	// Methods

	// RVA: 0x8DCBACC Offset: 0x8DCBACC VA: 0x8DCBACC
	public static LightMode Extract(LightmapBakeType baketype) { }

	// RVA: 0x8DCBAE4 Offset: 0x8DCBAE4 VA: 0x8DCBAE4
	public static LinearColor ExtractIndirect(Light l) { }

	// RVA: 0x8DCBB68 Offset: 0x8DCBB68 VA: 0x8DCBB68
	public static float ExtractInnerCone(Light l) { }

	// RVA: 0x8DCBBC4 Offset: 0x8DCBBC4 VA: 0x8DCBBC4
	private static Color ExtractColorTemperature(Light l) { }

	// RVA: 0x8DCBC94 Offset: 0x8DCBC94 VA: 0x8DCBC94
	private static void ApplyColorTemperature(Color cct, ref LinearColor lightColor) { }

	// RVA: 0x8DCBCE8 Offset: 0x8DCBCE8 VA: 0x8DCBCE8
	public static void Extract(Light l, ref DirectionalLight dir) { }

	// RVA: 0x8DCBF6C Offset: 0x8DCBF6C VA: 0x8DCBF6C
	public static void Extract(Light l, ref PointLight point) { }

	// RVA: 0x8DCC208 Offset: 0x8DCC208 VA: 0x8DCC208
	public static void Extract(Light l, ref SpotLight spot) { }

	// RVA: 0x8DCC504 Offset: 0x8DCC504 VA: 0x8DCC504
	public static void Extract(Light l, ref RectangleLight rect) { }

	// RVA: 0x8DCC7A0 Offset: 0x8DCC7A0 VA: 0x8DCC7A0
	public static void Extract(Light l, ref DiscLight disc) { }

	// RVA: 0x8DCCA3C Offset: 0x8DCCA3C VA: 0x8DCCA3C
	public static void Extract(Light l, out Cookie cookie) { }
}
