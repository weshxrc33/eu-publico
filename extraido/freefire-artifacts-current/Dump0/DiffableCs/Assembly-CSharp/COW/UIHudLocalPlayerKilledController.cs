// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudLocalPlayerKilledController : UIBaseController // TypeDefIndex: 21619
{

	// Fields
	private UIHudLocalPlayerKilledView m_View; // 0xB0
	private UIBaseProfileInfoController m_Profile; // 0xB8
	private TypewriterEffect m_WriterEffect; // 0xC0
	private const float C_ALPHA_BLEND_TIME = 2;
	private float m_alphaBlendTime; // 0xC8
	private bool m_DisableBRRank; // 0xCC

	// Methods

	// RVA: 0x36C5E30 Offset: 0x36C5E30 VA: 0x36C5E30
	public static ResourceID GetResourceID() { }

	// RVA: 0x36C5EDC Offset: 0x36C5EDC VA: 0x36C5EDC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36C6248 Offset: 0x36C6248 VA: 0x36C6248 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x36C6394 Offset: 0x36C6394 VA: 0x36C6394
	internal void OnLocalPlayerKilled(LocalplayerKilledContext data) { }

	// RVA: 0x36C6AD4 Offset: 0x36C6AD4 VA: 0x36C6AD4
	private void Update() { }

	// RVA: 0x36C6C24 Offset: 0x36C6C24 VA: 0x36C6C24
	public void .ctor() { }

	// RVA: 0x36C6CAC Offset: 0x36C6CAC VA: 0x36C6CAC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x36C6CB4 Offset: 0x36C6CB4 VA: 0x36C6CB4
	public void <>iFixBaseProxy_OnUIDestory() { }
}
