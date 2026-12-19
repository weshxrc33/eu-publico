// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class EnvSkybox // TypeDefIndex: 336
{

	// Fields
	public Color tint; // 0x10
	[Range(0, 360)]
	public float rotation; // 0x20
	public Texture frontTex; // 0x28
	public Texture backTex; // 0x30
	public Texture leftTex; // 0x38
	public Texture rightTex; // 0x40
	public Texture upTex; // 0x48
	public Texture downTex; // 0x50
	public bool nightMode; // 0x58

	// Methods

	// RVA: 0x1FE9E18 Offset: 0x1FE9E18 VA: 0x1FE9E18
	public void CopyTo(EnvSkybox to) { }

	// RVA: 0x1FE2298 Offset: 0x1FE2298 VA: 0x1FE2298
	public void .ctor() { }
}
