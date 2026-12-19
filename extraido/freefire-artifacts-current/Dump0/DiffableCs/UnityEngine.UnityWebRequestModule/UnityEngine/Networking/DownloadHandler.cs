// Dll : UnityEngine.UnityWebRequestModule.dll
// Namespace: UnityEngine.Networking
[NativeHeader("Modules/UnityWebRequest/Public/DownloadHandler/DownloadHandler.h")]
public class DownloadHandler : IDisposable // TypeDefIndex: 44284
{

	// Fields
	[VisibleToOtherModules]
	internal IntPtr m_Ptr; // 0x10

	// Properties
	public byte[] data { get; }
	public string text { get; }

	// Methods

	[NativeMethod(IsThreadSafe = true)]
	// RVA: 0x8E38BD4 Offset: 0x8E38BD4 VA: 0x8E38BD4
	private void Release() { }

	[VisibleToOtherModules]
	// RVA: 0x8E38C24 Offset: 0x8E38C24 VA: 0x8E38C24
	internal void .ctor() { }

	// RVA: 0x8E38C2C Offset: 0x8E38C2C VA: 0x8E38C2C Slot: 1
	protected override void Finalize() { }

	// RVA: 0x8E38CD4 Offset: 0x8E38CD4 VA: 0x8E38CD4 Slot: 5
	public virtual void Dispose() { }

	// RVA: 0x8E38D30 Offset: 0x8E38D30 VA: 0x8E38D30
	public byte[] get_data() { }

	// RVA: 0x8E38D60 Offset: 0x8E38D60 VA: 0x8E38D60
	public string get_text() { }

	// RVA: 0x8E38D90 Offset: 0x8E38D90 VA: 0x8E38D90 Slot: 6
	protected virtual NativeArray<byte> GetNativeData() { }

	// RVA: 0x8E38D9C Offset: 0x8E38D9C VA: 0x8E38D9C Slot: 7
	protected virtual byte[] GetData() { }

	// RVA: 0x8E38EB4 Offset: 0x8E38EB4 VA: 0x8E38EB4 Slot: 8
	protected virtual string GetText() { }

	// RVA: 0x8E38F88 Offset: 0x8E38F88 VA: 0x8E38F88
	private Encoding GetTextEncoder() { }

	// RVA: 0x8E39238 Offset: 0x8E39238 VA: 0x8E39238
	private string GetContentType() { }

	[RequiredByNativeCode]
	// RVA: 0x8E39288 Offset: 0x8E39288 VA: 0x8E39288 Slot: 9
	protected virtual bool ReceiveData(byte[] data, int dataLength) { }

	[RequiredByNativeCode]
	// RVA: 0x8E39290 Offset: 0x8E39290 VA: 0x8E39290 Slot: 10
	protected virtual void ReceiveContentLengthHeader(ulong contentLength) { }

	[Obsolete("Use ReceiveContentLengthHeader")]
	// RVA: 0x8E392C8 Offset: 0x8E392C8 VA: 0x8E392C8 Slot: 11
	protected virtual void ReceiveContentLength(int contentLength) { }

	[RequiredByNativeCode]
	// RVA: 0x8E392CC Offset: 0x8E392CC VA: 0x8E392CC Slot: 12
	protected virtual void CompleteContent() { }

	[RequiredByNativeCode]
	// RVA: 0x8E392D0 Offset: 0x8E392D0 VA: 0x8E392D0 Slot: 13
	protected virtual float GetProgress() { }

	// RVA: -1 Offset: -1
	protected static T GetCheckedDownloader<T>(UnityWebRequest www) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78FCBD4 Offset: 0x78FCBD4 VA: 0x78FCBD4
	|-DownloadHandler.GetCheckedDownloader<object>
	*/

	[NativeThrows]
	[VisibleToOtherModules]
	// RVA: 0x8E392D8 Offset: 0x8E392D8 VA: 0x8E392D8
	internal static byte* InternalGetByteArray(DownloadHandler dh, out int length) { }

	// RVA: 0x8E38E28 Offset: 0x8E38E28 VA: 0x8E38E28
	internal static byte[] InternalGetByteArray(DownloadHandler dh) { }

	// RVA: 0x8E3933C Offset: 0x8E3933C VA: 0x8E3933C
	internal static NativeArray<byte> InternalGetNativeArray(DownloadHandler dh, ref NativeArray<byte> nativeArray) { }

	// RVA: 0x8E39498 Offset: 0x8E39498 VA: 0x8E39498
	internal static void DisposeNativeArray(ref NativeArray<byte> data) { }

	// RVA: 0x8E394E0 Offset: 0x8E394E0 VA: 0x8E394E0
	internal static void CreateNativeArrayForNativeData(ref NativeArray<byte> data, byte* bytes, int length) { }
}
