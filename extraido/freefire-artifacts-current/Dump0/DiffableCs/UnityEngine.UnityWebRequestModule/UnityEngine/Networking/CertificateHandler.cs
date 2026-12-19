// Dll : UnityEngine.UnityWebRequestModule.dll
// Namespace: UnityEngine.Networking
[NativeHeader("Modules/UnityWebRequest/Public/CertificateHandler/CertificateHandlerScript.h")]
public class CertificateHandler // TypeDefIndex: 44283
{

	// Fields
	internal IntPtr m_Ptr; // 0x10

	// Methods

	[NativeMethod(IsThreadSafe = true)]
	// RVA: 0x8E38ACC Offset: 0x8E38ACC VA: 0x8E38ACC
	private void Release() { }

	// RVA: 0x8E38B1C Offset: 0x8E38B1C VA: 0x8E38B1C Slot: 4
	protected virtual bool ValidateCertificate(byte[] certificateData) { }

	[RequiredByNativeCode]
	// RVA: 0x8E38B24 Offset: 0x8E38B24 VA: 0x8E38B24
	internal bool ValidateCertificateNative(byte[] certificateData) { }

	// RVA: 0x8E38B5C Offset: 0x8E38B5C VA: 0x8E38B5C Slot: 5
	public void Dispose() { }
}
