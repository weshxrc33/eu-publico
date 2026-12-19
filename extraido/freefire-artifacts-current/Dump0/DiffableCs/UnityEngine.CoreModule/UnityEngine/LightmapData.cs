// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[UsedByNativeCode]
[NativeHeader("Runtime/Graphics/LightmapData.h")]
public sealed class LightmapData // TypeDefIndex: 42269
{

	// Fields
	internal Texture2D m_Light; // 0x10
	internal Texture2D m_Dir; // 0x18
	internal Texture2D m_ShadowMask; // 0x20

	// Properties
	public Texture2D lightmapColor { get; set; }
	public Texture2D shadowMask { set; }

	// Methods

	// RVA: 0x8D54AB0 Offset: 0x8D54AB0 VA: 0x8D54AB0
	public Texture2D get_lightmapColor() { }

	// RVA: 0x8D54AB8 Offset: 0x8D54AB8 VA: 0x8D54AB8
	public void set_lightmapColor(Texture2D value) { }

	// RVA: 0x8D54AC0 Offset: 0x8D54AC0 VA: 0x8D54AC0
	public void set_shadowMask(Texture2D value) { }

	// RVA: 0x8D54AC8 Offset: 0x8D54AC8 VA: 0x8D54AC8
	public void .ctor() { }
}
