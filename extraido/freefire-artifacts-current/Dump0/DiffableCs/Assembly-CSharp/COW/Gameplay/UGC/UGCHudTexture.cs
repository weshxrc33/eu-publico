// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCHudTexture : UGCHudWidget // TypeDefIndex: 33595
{

	// Fields
	protected UITexture m_Texture; // 0x118
	protected UINetworkTexture m_NetworkTexture; // 0x120
	private string m_TextureName; // 0x128
	private string m_ShaderName; // 0x130

	// Properties
	public UITexture Texture { get; }
	public UINetworkTexture NetworkTexture { get; }
	public string TextureName { get; set; }
	public string ShaderName { get; set; }

	// Methods

	// RVA: 0x59E6920 Offset: 0x59E6920 VA: 0x59E6920 Slot: 30
	public override UGCHudWidgetType GetHudWidgetType() { }

	// RVA: 0x59E6980 Offset: 0x59E6980 VA: 0x59E6980
	public UITexture get_Texture() { }

	// RVA: 0x59E6A90 Offset: 0x59E6A90 VA: 0x59E6A90
	public UINetworkTexture get_NetworkTexture() { }

	// RVA: 0x59E6BA0 Offset: 0x59E6BA0 VA: 0x59E6BA0
	public string get_TextureName() { }

	// RVA: 0x59E6C00 Offset: 0x59E6C00 VA: 0x59E6C00
	public void set_TextureName(string value) { }

	// RVA: 0x59E6C70 Offset: 0x59E6C70 VA: 0x59E6C70
	public string get_ShaderName() { }

	// RVA: 0x59E6CD0 Offset: 0x59E6CD0 VA: 0x59E6CD0
	public void set_ShaderName(string value) { }

	// RVA: 0x59E6D40 Offset: 0x59E6D40 VA: 0x59E6D40
	public void .ctor() { }

	// RVA: 0x59E6DCC Offset: 0x59E6DCC VA: 0x59E6DCC
	public UGCHudWidgetType <>iFixBaseProxy_GetHudWidgetType() { }
}
