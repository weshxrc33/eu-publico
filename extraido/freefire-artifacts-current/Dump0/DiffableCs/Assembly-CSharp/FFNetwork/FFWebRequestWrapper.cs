// Dll : Assembly-CSharp.dll
// Namespace: FFNetwork
internal static class FFWebRequestWrapper // TypeDefIndex: 1339
{

	// Methods

	// RVA: 0x1EC73F8 Offset: 0x1EC73F8 VA: 0x1EC73F8
	public static void GlobalInit() { }

	// RVA: 0x1EC73FC Offset: 0x1EC73FC VA: 0x1EC73FC
	public static void GlobalUnInit() { }

	// RVA: 0x1EC7400 Offset: 0x1EC7400 VA: 0x1EC7400
	public static int RequestWebDownload(string url, List<string> header_list, IntPtr request_ptr, FFWebRequestWrapper.OnDownloaded onDownloaded) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnDownloaded : MulticastDelegate // TypeDefIndex: 1338
{

	// Methods

	// RVA: 0x1EC74B0 Offset: 0x1EC74B0 VA: 0x1EC74B0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x1EC7554 Offset: 0x1EC7554 VA: 0x1EC7554 Slot: 13
	public virtual void Invoke(IntPtr data, IntPtr request_ptr, int data_size, int error_code);

	// RVA: 0x1EC7568 Offset: 0x1EC7568 VA: 0x1EC7568 Slot: 14
	public virtual IAsyncResult BeginInvoke(IntPtr data, IntPtr request_ptr, int data_size, int error_code, AsyncCallback callback, object object);

	// RVA: 0x1EC766C Offset: 0x1EC766C VA: 0x1EC766C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
