// Dll : UnityEngine.UnityWebRequestModule.dll
// Namespace: UnityEngine.Networking
[NativeHeader("Modules/UnityWebRequest/Public/UploadHandler/UploadHandlerRaw.h")]
public sealed class UploadHandlerRaw : UploadHandler // TypeDefIndex: 44294
{

	// Fields
	private NativeArray<byte> m_Payload; // 0x18

	// Methods

	// RVA: 0x8E3C820 Offset: 0x8E3C820 VA: 0x8E3C820
	private static IntPtr Create(UploadHandlerRaw self, byte* data, int dataLength) { }

	// RVA: 0x8E3C304 Offset: 0x8E3C304 VA: 0x8E3C304
	public void .ctor(byte[] data) { }

	// RVA: 0x8E3C88C Offset: 0x8E3C88C VA: 0x8E3C88C
	public void .ctor(NativeArray<byte> data, bool transferOwnership) { }

	// RVA: 0x8E3C98C Offset: 0x8E3C98C VA: 0x8E3C98C Slot: 5
	public override void Dispose() { }
}
