// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Experimental.GlobalIllumination
[UsedByNativeCode]
public struct LightDataGI // TypeDefIndex: 42828
{

	// Fields
	public int instanceID; // 0x0
	public int cookieID; // 0x4
	public float cookieScale; // 0x8
	public LinearColor color; // 0xC
	public LinearColor indirectColor; // 0x1C
	public Quaternion orientation; // 0x2C
	public Vector3 position; // 0x3C
	public float range; // 0x48
	public float coneAngle; // 0x4C
	public float innerConeAngle; // 0x50
	public float shape0; // 0x54
	public float shape1; // 0x58
	public LightType type; // 0x5C
	public LightMode mode; // 0x5D
	public byte shadow; // 0x5E
	public FalloffType falloff; // 0x5F

	// Methods

	// RVA: 0x8DCB60C Offset: 0x8DCB60C VA: 0x8DCB60C
	public void Init(ref DirectionalLight light, ref Cookie cookie) { }

	// RVA: 0x8DCB6EC Offset: 0x8DCB6EC VA: 0x8DCB6EC
	public void Init(ref PointLight light, ref Cookie cookie) { }

	// RVA: 0x8DCB7DC Offset: 0x8DCB7DC VA: 0x8DCB7DC
	public void Init(ref SpotLight light, ref Cookie cookie) { }

	// RVA: 0x8DCB8D4 Offset: 0x8DCB8D4 VA: 0x8DCB8D4
	public void Init(ref RectangleLight light, ref Cookie cookie) { }

	// RVA: 0x8DCB9BC Offset: 0x8DCB9BC VA: 0x8DCB9BC
	public void Init(ref DiscLight light, ref Cookie cookie) { }

	// RVA: 0x8DCBAAC Offset: 0x8DCBAAC VA: 0x8DCBAAC
	public void InitNoBake(int lightInstanceID) { }
}
