// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class JerseyCaptureHandle // TypeDefIndex: 38724
{

	// Fields
	public JerseyCaptureInfo Info; // 0x10
	public RenderTexture Rt; // 0x18
	public bool Captured; // 0x20
	public bool Pending; // 0x21
	public int RetryCount; // 0x24
	public Object Owner; // 0x28
	public Action<JerseyCaptureHandle> OnCaptured; // 0x30

	// Methods

	// RVA: 0x71243C4 Offset: 0x71243C4 VA: 0x71243C4
	public void .ctor() { }
}
