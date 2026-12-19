// Dll : Assembly-CSharp.dll
// Namespace: COW.OpSysExt
internal sealed class QRCodeMgr_System : QRCodeMgr // TypeDefIndex: 32436
{

	// Fields
	private static readonly object _InstanceLock; // 0x0
	private static QRCodeMgr_System _Instance; // 0x8

	// Properties
	internal static QRCodeMgr_System Instance { get; }
	public override bool CanDecode { get; }

	// Methods

	// RVA: 0x55F57E8 Offset: 0x55F57E8 VA: 0x55F57E8
	internal static QRCodeMgr_System get_Instance() { }

	// RVA: 0x56054FC Offset: 0x56054FC VA: 0x56054FC
	private void .ctor() { }

	// RVA: 0x560557C Offset: 0x560557C VA: 0x560557C Slot: 5
	public override bool get_CanDecode() { }

	// RVA: 0x56055DC Offset: 0x56055DC VA: 0x56055DC Slot: 31
	protected override QRCodeMgr.IStreamingDecodeProvider CreateStreamingDecodeProvider() { }

	// RVA: 0x5605680 Offset: 0x5605680 VA: 0x5605680 Slot: 32
	protected override string DecodeOneShot(Color32[] pixels, int width, int height) { }

	// RVA: 0x5606098 Offset: 0x5606098 VA: 0x5606098
	private static void .cctor() { }

	// RVA: 0x5606118 Offset: 0x5606118 VA: 0x5606118
	public bool <>iFixBaseProxy_get_CanDecode() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class SystemStreamingDecodeProvider : QRCodeMgr.IStreamingDecodeProvider // TypeDefIndex: 32434
{

	// Methods

	// RVA: 0x5606174 Offset: 0x5606174 VA: 0x5606174 Slot: 4
	public void Start(QRCodeMgr.DecodeOptions options) { }

	// RVA: 0x56065A8 Offset: 0x56065A8 VA: 0x56065A8 Slot: 5
	public string Decode(QRCodeMgr.FrameBuffer frameBuffer) { }

	// RVA: 0x5606CB0 Offset: 0x5606CB0 VA: 0x5606CB0 Slot: 6
	public void Stop() { }

	// RVA: 0x5605678 Offset: 0x5605678 VA: 0x5605678
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private static class QRCodeBridge_System // TypeDefIndex: 32435
{

	// Fields
	private static readonly object _StreamLock; // 0x0
	private static IntPtr _StreamFrameBuffer; // 0x8
	private static IntPtr _StreamHandle; // 0x10
	private static int _StreamFrameByteCount; // 0x18
	private static int _StreamFrameWidth; // 0x1C
	private static int _StreamFrameHeight; // 0x20

	// Methods

	// RVA: 0x5606EA8 Offset: 0x5606EA8 VA: 0x5606EA8
	private static extern IntPtr QRCodeSystemStartStreamRGB24(IntPtr rgb, int width, int height) { }

	// RVA: 0x5606EAC Offset: 0x5606EAC VA: 0x5606EAC
	private static extern IntPtr QRCodeSystemDecodeStream(IntPtr stream) { }

	// RVA: 0x5606EB0 Offset: 0x5606EB0 VA: 0x5606EB0
	private static extern void QRCodeSystemStopStream(IntPtr stream) { }

	// RVA: 0x5606EB4 Offset: 0x5606EB4 VA: 0x5606EB4
	private static extern IntPtr QRCodeSystemDecodeOneShotRGB24(IntPtr rgb, int width, int height) { }

	// RVA: 0x5606EB8 Offset: 0x5606EB8 VA: 0x5606EB8
	private static extern void QRCodeSystemFreeString(IntPtr value) { }

	// RVA: 0x5606234 Offset: 0x5606234 VA: 0x5606234
	public static void PrepareStreamRGB24(QRCodeMgr.DecodeOptions options) { }

	// RVA: 0x5606D50 Offset: 0x5606D50 VA: 0x5606D50
	public static void ReleaseStream() { }

	// RVA: 0x5606698 Offset: 0x5606698 VA: 0x5606698
	public static string DecodeStreamRGB24(Color32[] pixels, int width, int height) { }

	// RVA: 0x5605750 Offset: 0x5605750 VA: 0x5605750
	public static string DecodeOneShotRGB24(Color32[] pixels, int width, int height) { }

	// RVA: 0x5606F7C Offset: 0x5606F7C VA: 0x5606F7C
	private static bool PrepareStreamLocked(int width, int height, int byteCount) { }

	// RVA: 0x560750C Offset: 0x560750C VA: 0x560750C
	private static void ReleaseStreamLocked() { }

	// RVA: 0x5607B30 Offset: 0x5607B30 VA: 0x5607B30
	private static bool TryGetRGB24FrameByteCount(Color32[] pixels, int width, int height, out int byteCount) { }

	// RVA: 0x5606EBC Offset: 0x5606EBC VA: 0x5606EBC
	private static bool TryGetRGB24ByteCount(int width, int height, out int byteCount) { }

	// RVA: 0x5607CC0 Offset: 0x5607CC0 VA: 0x5607CC0
	private static bool CopyPixelsAsRGB(Color32[] pixels, IntPtr dst, int dstByteCount) { }

	// RVA: 0x5607EE0 Offset: 0x5607EE0 VA: 0x5607EE0
	private static void FreeNativeString(IntPtr value) { }

	// RVA: 0x5608090 Offset: 0x5608090 VA: 0x5608090
	private static void .cctor() { }
}
