// Dll : UnityEngine.UnityWebRequestModule.dll
// Namespace: UnityEngine.Networking
[NativeHeader("Modules/UnityWebRequest/Public/DownloadHandler/DownloadHandlerBuffer.h")]
public sealed class DownloadHandlerBuffer : DownloadHandler // TypeDefIndex: 44285
{

	// Fields
	private NativeArray<byte> m_NativeData; // 0x18

	// Methods

	// RVA: 0x8E39580 Offset: 0x8E39580 VA: 0x8E39580
	private static IntPtr Create(DownloadHandlerBuffer obj) { }

	// RVA: 0x8E395D0 Offset: 0x8E395D0 VA: 0x8E395D0
	private void InternalCreateBuffer() { }

	// RVA: 0x8E39630 Offset: 0x8E39630 VA: 0x8E39630
	public void .ctor() { }

	// RVA: 0x8E39698 Offset: 0x8E39698 VA: 0x8E39698 Slot: 6
	protected override NativeArray<byte> GetNativeData() { }

	// RVA: 0x8E396A0 Offset: 0x8E396A0 VA: 0x8E396A0 Slot: 5
	public override void Dispose() { }
}
