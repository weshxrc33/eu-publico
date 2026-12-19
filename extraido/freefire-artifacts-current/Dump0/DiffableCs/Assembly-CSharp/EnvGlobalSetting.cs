// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class EnvGlobalSetting // TypeDefIndex: 335
{

	// Fields
	public Vector3 eulerAngles; // 0x10
	public Color lightColor; // 0x1C
	[Range(0.01, 4)]
	public float lightIntensity; // 0x2C
	[Range(0, 1)]
	public float darkness; // 0x30
	[Range(0, 1)]
	public float shadowStrength; // 0x34
	[Range(0, 1)]
	public float terrainWetness; // 0x38
	[Range(0, 1)]
	public float lensFlare; // 0x3C
	[Range(0, 1)]
	public float emissiveStrength; // 0x40
	public int fogStartDistance; // 0x44
	public int fogEndDistance; // 0x48
	public bool enableUGCFogFeature; // 0x4C
	public bool fogEnable; // 0x4D
	public FogMode fogMode; // 0x50
	public float fogDensity; // 0x54
	public bool enableSkyboxFogBlend; // 0x58
	public bool enableUGCLightRotateFeature; // 0x59
	public Quaternion mainLightRotate; // 0x5C
	public Color fogColor; // 0x6C
	public Color waterFogColor; // 0x7C
	public Color farWaterColor; // 0x8C
	public Color ambientColor; // 0x9C
	public bool nightMode; // 0xAC
	public Cubemap skyCubemap; // 0xB0
	public bool controlCloud; // 0xB8
	public bool cloudFadeIn; // 0xB9

	// Methods

	// RVA: 0x1FE9D7C Offset: 0x1FE9D7C VA: 0x1FE9D7C
	public void CopyTo(EnvGlobalSetting to) { }

	// RVA: 0x1FE28D4 Offset: 0x1FE28D4 VA: 0x1FE28D4
	public void .ctor() { }
}
