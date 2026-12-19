// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ShareCamera : MonoBehaviour // TypeDefIndex: 31935
{

	// Fields
	private bool RenderFlag; // 0x20
	private Camera ShareCam; // 0x28
	private ShareCamera.AfterRender m_AfterRenderCallBack; // 0x30
	private int delayCall; // 0x38

	// Methods

	// RVA: 0x548A25C Offset: 0x548A25C VA: 0x548A25C
	public void RenderScreenshot(RenderTexture rt, ShareCamera.AfterRender callback) { }

	// RVA: 0x548A380 Offset: 0x548A380 VA: 0x548A380
	private void OnPostRender() { }

	// RVA: 0x548A448 Offset: 0x548A448 VA: 0x548A448
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class AfterRender : MulticastDelegate // TypeDefIndex: 31934
{

	// Methods

	// RVA: 0x548A4A8 Offset: 0x548A4A8 VA: 0x548A4A8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x548A548 Offset: 0x548A548 VA: 0x548A548 Slot: 13
	public virtual void Invoke();

	// RVA: 0x548A55C Offset: 0x548A55C VA: 0x548A55C Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x548A5B4 Offset: 0x548A5B4 VA: 0x548A5B4 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
