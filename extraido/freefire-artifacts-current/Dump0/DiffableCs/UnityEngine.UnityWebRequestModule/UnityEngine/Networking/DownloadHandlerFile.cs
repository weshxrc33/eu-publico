// Dll : UnityEngine.UnityWebRequestModule.dll
// Namespace: UnityEngine.Networking
[NativeHeader("Modules/UnityWebRequest/Public/DownloadHandler/DownloadHandlerVFS.h")]
public sealed class DownloadHandlerFile : DownloadHandler // TypeDefIndex: 44287
{

	// Methods

	[NativeThrows]
	// RVA: 0x8E39878 Offset: 0x8E39878 VA: 0x8E39878
	private static IntPtr Create(DownloadHandlerFile obj, string path, bool append) { }

	// RVA: 0x8E398E4 Offset: 0x8E398E4 VA: 0x8E398E4
	private void InternalCreateVFS(string path, bool append) { }

	// RVA: 0x8E399AC Offset: 0x8E399AC VA: 0x8E399AC
	public void .ctor(string path) { }

	// RVA: 0x8E399E0 Offset: 0x8E399E0 VA: 0x8E399E0 Slot: 6
	protected override NativeArray<byte> GetNativeData() { }

	// RVA: 0x8E39A34 Offset: 0x8E39A34 VA: 0x8E39A34 Slot: 7
	protected override byte[] GetData() { }

	// RVA: 0x8E39A88 Offset: 0x8E39A88 VA: 0x8E39A88 Slot: 8
	protected override string GetText() { }
}
