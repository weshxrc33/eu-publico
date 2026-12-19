// Dll : UnityEngine.UnityWebRequestModule.dll
// Namespace: UnityEngine.Networking
[NativeHeader("Modules/UnityWebRequest/Public/UploadHandler/UploadHandler.h")]
public class UploadHandler : IDisposable // TypeDefIndex: 44293
{

	// Fields
	internal IntPtr m_Ptr; // 0x10

	// Properties
	public string contentType { set; }

	// Methods

	[NativeMethod(IsThreadSafe = true)]
	// RVA: 0x8E3C598 Offset: 0x8E3C598 VA: 0x8E3C598
	private void Release() { }

	// RVA: 0x8E3C5E8 Offset: 0x8E3C5E8 VA: 0x8E3C5E8
	internal void .ctor() { }

	// RVA: 0x8E3C5F0 Offset: 0x8E3C5F0 VA: 0x8E3C5F0 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x8E3C698 Offset: 0x8E3C698 VA: 0x8E3C698 Slot: 5
	public virtual void Dispose() { }

	// RVA: 0x8E3C6F4 Offset: 0x8E3C6F4 VA: 0x8E3C6F4
	public void set_contentType(string value) { }

	// RVA: 0x8E3C72C Offset: 0x8E3C72C VA: 0x8E3C72C Slot: 6
	internal virtual void SetContentType(string newContentType) { }

	[NativeMethod("SetContentType")]
	// RVA: 0x8E3C790 Offset: 0x8E3C790 VA: 0x8E3C790
	private void InternalSetContentType(string newContentType) { }
}
