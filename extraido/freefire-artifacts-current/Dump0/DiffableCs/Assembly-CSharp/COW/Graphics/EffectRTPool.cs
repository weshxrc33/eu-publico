// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public class EffectRTPool : SingletonModule<EffectRTPool> // TypeDefIndex: 32513
{

	// Fields
	private Dictionary<RenderTexture, EffectRTPool.RTStat> m_totalRT; // 0x18

	// Methods

	// RVA: 0x562E5FC Offset: 0x562E5FC VA: 0x562E5FC Slot: 7
	protected override void OnInit() { }

	// RVA: 0x562E658 Offset: 0x562E658 VA: 0x562E658 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x562E8AC Offset: 0x562E8AC VA: 0x562E8AC
	public RenderTexture GetTemporary(int width, int height, int depthBuffer = 0, RenderTextureFormat format = 7) { }

	// RVA: 0x562ED08 Offset: 0x562ED08 VA: 0x562ED08
	public void ReleaseTemporary(RenderTexture tex) { }

	// RVA: 0x562EAE0 Offset: 0x562EAE0 VA: 0x562EAE0
	private bool CheckRenderTexture(RenderTexture tex, EffectRTPool.RTStat rtStat, int width, int height, int depthBuffer, RenderTextureFormat format) { }

	// RVA: 0x562EEAC Offset: 0x562EEAC VA: 0x562EEAC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class RTStat // TypeDefIndex: 32512
{

	// Fields
	public bool used; // 0x10
	public int depth; // 0x14

	// Methods

	// RVA: 0x562ECCC Offset: 0x562ECCC VA: 0x562ECCC
	public void .ctor(bool u, int d) { }
}
