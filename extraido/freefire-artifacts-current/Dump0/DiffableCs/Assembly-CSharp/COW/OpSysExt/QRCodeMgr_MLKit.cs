// Dll : Assembly-CSharp.dll
// Namespace: COW.OpSysExt
internal class QRCodeMgr_MLKit : QRCodeMgr // TypeDefIndex: 32430
{

	// Fields
	private const int MIN_ANDROID_API_LEVEL = 23;
	private static readonly object _InstanceLock; // 0x0
	private static QRCodeMgr_MLKit _Instance; // 0x8
	private static readonly object _CanDecodeLock; // 0x10
	private static Nullable<bool> _CanDecode; // 0x18
	private static bool _CanDecodeUpdating; // 0x1A
	private static readonly object _FixLock; // 0x20
	private static readonly List<Action<bool>> _FixCallbacks; // 0x28
	private static bool _FixingDecodingAbility; // 0x30
	private static readonly object _JavaMemoryPrecheckLock; // 0x38
	private static QRCodeMgr_MLKit.JavaMemoryPrecheckState _JavaMemoryPrecheckState; // 0x40

	// Properties
	internal static QRCodeMgr_MLKit Instance { get; }
	public override bool CanDecode { get; }
	public override bool CanFixDecodingAbility { get; }

	// Methods

	// RVA: 0x55F50F0 Offset: 0x55F50F0 VA: 0x55F50F0
	internal static QRCodeMgr_MLKit get_Instance() { }

	// RVA: 0x55FEE8C Offset: 0x55FEE8C VA: 0x55FEE8C
	protected void .ctor() { }

	// RVA: 0x55FEF0C Offset: 0x55FEF0C VA: 0x55FEF0C
	internal static void Init() { }

	// RVA: 0x55FEF54 Offset: 0x55FEF54 VA: 0x55FEF54 Slot: 5
	public override bool get_CanDecode() { }

	// RVA: 0x55FEFB0 Offset: 0x55FEFB0 VA: 0x55FEFB0 Slot: 7
	public override bool get_CanFixDecodingAbility() { }

	// RVA: 0x55FF00C Offset: 0x55FF00C VA: 0x55FF00C Slot: 8
	public override void TryFixDecodingAbility(Action<bool> callback) { }

	// RVA: 0x55FF298 Offset: 0x55FF298 VA: 0x55FF298 Slot: 31
	protected override QRCodeMgr.IStreamingDecodeProvider CreateStreamingDecodeProvider() { }

	// RVA: 0x55FF33C Offset: 0x55FF33C VA: 0x55FF33C Slot: 32
	protected override string DecodeOneShot(Color32[] pixels, int width, int height) { }

	// RVA: 0x55FF6A4 Offset: 0x55FF6A4 VA: 0x55FF6A4
	private static void UpdateCanDecodeAsync(bool force) { }

	// RVA: 0x55FF700 Offset: 0x55FF700 VA: 0x55FF700
	private static void StartCanDecodeAvailabilityCheck(bool force, bool tryFixWhenUnavailable) { }

	// RVA: 0x55FF764 Offset: 0x55FF764 VA: 0x55FF764
	private static bool EnsureJavaMemoryPrecheck() { }

	// RVA: 0x55FF7AC Offset: 0x55FF7AC VA: 0x55FF7AC
	private static bool ShouldUseJavaMemoryPrecheck() { }

	// RVA: 0x55FF7F4 Offset: 0x55FF7F4 VA: 0x55FF7F4
	private static bool CanUpdateDecodingAbility(bool force) { }

	// RVA: 0x55FFB78 Offset: 0x55FFB78 VA: 0x55FFB78
	private static void OnCanDecodeUpdated(bool canDecode) { }

	// RVA: 0x55FFE0C Offset: 0x55FFE0C VA: 0x55FFE0C
	private static void OnTryFixDecodingAbilityCompleted(bool canDecode, string errorCode) { }

	// RVA: 0x5600548 Offset: 0x5600548 VA: 0x5600548
	private static void RequestModelDownloadAsync(Action<bool, string> callback) { }

	// RVA: 0x55FF0D4 Offset: 0x55FF0D4 VA: 0x55FF0D4
	private static void DispatchFixCallback(Action<bool> callback, bool canDecode) { }

	// RVA: 0x560030C Offset: 0x560030C VA: 0x560030C
	private static void DispatchFixCallbacks(Action<bool>[] callbacks, bool canDecode) { }

	// RVA: 0x56005F0 Offset: 0x56005F0 VA: 0x56005F0
	private static void .cctor() { }

	// RVA: 0x5600740 Offset: 0x5600740 VA: 0x5600740
	public bool <>iFixBaseProxy_get_CanDecode() { }

	// RVA: 0x560079C Offset: 0x560079C VA: 0x560079C
	public bool <>iFixBaseProxy_get_CanFixDecodingAbility() { }

	// RVA: 0x56007F8 Offset: 0x56007F8 VA: 0x56007F8
	public void <>iFixBaseProxy_TryFixDecodingAbility(Action<bool> P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum JavaMemoryPrecheckState // TypeDefIndex: 32424
{

	// Fields
	public int value__; // 0x0
	public const QRCodeMgr_MLKit.JavaMemoryPrecheckState Unknown = 0;
	public const QRCodeMgr_MLKit.JavaMemoryPrecheckState Checking = 1;
	public const QRCodeMgr_MLKit.JavaMemoryPrecheckState Allowed = 2;
	public const QRCodeMgr_MLKit.JavaMemoryPrecheckState Denied = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class MLKitStreamingDecodeProvider : QRCodeMgr.IStreamingDecodeProvider // TypeDefIndex: 32425
{

	// Fields
	private int _DecodeCount; // 0x10

	// Methods

	// RVA: 0x5600894 Offset: 0x5600894 VA: 0x5600894 Slot: 4
	public void Start(QRCodeMgr.DecodeOptions options) { }

	// RVA: 0x5600FDC Offset: 0x5600FDC VA: 0x5600FDC Slot: 5
	public string Decode(QRCodeMgr.FrameBuffer frameBuffer) { }

	// RVA: 0x56019D4 Offset: 0x56019D4 VA: 0x56019D4 Slot: 6
	public void Stop() { }

	// RVA: 0x55FF334 Offset: 0x55FF334 VA: 0x55FF334
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class IDecodeAbilityCallback : AndroidJavaProxy // TypeDefIndex: 32428
{

	// Fields
	public Action<bool> OnCanDecodeResult; // 0x20
	public Action<bool, string> OnFixDecodingAbilityResult; // 0x28

	// Methods

	// RVA: 0x5601C5C Offset: 0x5601C5C VA: 0x5601C5C
	public void .ctor() { }

	// RVA: 0x5601CD8 Offset: 0x5601CD8 VA: 0x5601CD8
	public void onCanDecodeResult(bool canDecode) { }

	// RVA: 0x5601FD0 Offset: 0x5601FD0 VA: 0x5601FD0
	public void onFixDecodingAbilityResult(bool canDecode, string errorCode) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass3_0 // TypeDefIndex: 32426
{

	// Fields
	public Action<bool> onResult; // 0x10
	public bool canDecode; // 0x18

	// Methods

	// RVA: 0x5601FC8 Offset: 0x5601FC8 VA: 0x5601FC8
	public void .ctor() { }

	// RVA: 0x5602398 Offset: 0x5602398 VA: 0x5602398
	internal void <onCanDecodeResult>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass4_0 // TypeDefIndex: 32427
{

	// Fields
	public Action<bool, string> onResult; // 0x10
	public bool canDecode; // 0x18
	public string errorCode; // 0x20

	// Methods

	// RVA: 0x5602390 Offset: 0x5602390 VA: 0x5602390
	public void .ctor() { }

	// RVA: 0x56023C0 Offset: 0x56023C0 VA: 0x56023C0
	internal void <onFixDecodingAbilityResult>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private static class QRCodeBridge_MLKit // TypeDefIndex: 32429
{

	// Fields
	private const string BRIDGE_CLASS_NAME = "com.garena.opsysext.qrcode.QRCodeMgr_MLKit";
	private static readonly object _StreamLock; // 0x0
	private static AndroidJavaClass _BridgeClass; // 0x8
	private static QRCodeMgr_MLKit.IDecodeAbilityCallback _DecodeAbilityCallback; // 0x10
	private static IntPtr _StreamFrameBuffer; // 0x18
	private static AndroidJavaObject _StreamByteBuffer; // 0x20
	private static int _StreamFrameByteCount; // 0x28
	private static int _StreamFrameWidth; // 0x2C
	private static int _StreamFrameHeight; // 0x30
	private static bool _StreamUseARGB32; // 0x34
	private static int _AppliedOneShotDecodeTimeoutMs; // 0x38

	// Properties
	private static AndroidJavaClass BridgeClass { get; }
	private static bool UseARGB32StreamDecodeBuffer { get; }

	// Methods

	// RVA: 0x5602444 Offset: 0x5602444 VA: 0x5602444
	public static void UpdateCanDecodeAsync(Action<bool> onResult) { }

	// RVA: 0x56024C0 Offset: 0x56024C0 VA: 0x56024C0
	public static void RequestModelDownloadAsync(Action<bool, string> onResult) { }

	// RVA: 0x5600B34 Offset: 0x5600B34 VA: 0x5600B34
	public static void PrepareStream(QRCodeMgr.DecodeOptions options) { }

	// RVA: 0x5601B00 Offset: 0x5601B00 VA: 0x5601B00
	public static void ReleaseStream() { }

	// RVA: 0x56012F4 Offset: 0x56012F4 VA: 0x56012F4
	public static string DecodeStream(Color32[] pixels, int width, int height) { }

	// RVA: 0x55FF40C Offset: 0x55FF40C VA: 0x55FF40C
	public static string DecodeOneShotRGB24(Color32[] pixels, int width, int height) { }

	// RVA: 0x5602728 Offset: 0x5602728 VA: 0x5602728
	private static void ApplyDecodeTimeouts() { }

	// RVA: 0x5602770 Offset: 0x5602770 VA: 0x5602770
	private static bool PrepareStreamLocked(int width, int height, int byteCount, bool useARGB32) { }

	// RVA: 0x5602FB8 Offset: 0x5602FB8 VA: 0x5602FB8
	private static void ReleaseStreamLocked(bool releaseScanner) { }

	// RVA: 0x5603934 Offset: 0x5603934 VA: 0x5603934
	private static AndroidJavaClass get_BridgeClass() { }

	// RVA: 0x5603B34 Offset: 0x5603B34 VA: 0x5603B34
	private static void EnsureCallback() { }

	// RVA: 0x56038CC Offset: 0x56038CC VA: 0x56038CC
	private static AndroidJavaObject CreateDirectByteBuffer(IntPtr buffer, int byteCount) { }

	// RVA: 0x5603274 Offset: 0x5603274 VA: 0x5603274
	private static bool TryGetRGB24FrameByteCount(Color32[] pixels, int width, int height, out int byteCount) { }

	// RVA: 0x5603404 Offset: 0x5603404 VA: 0x5603404
	private static bool TryGetARGB32FrameByteCount(Color32[] pixels, int width, int height, out int byteCount) { }

	// RVA: 0x56025B0 Offset: 0x56025B0 VA: 0x56025B0
	private static bool TryGetRGB24ByteCount(int width, int height, out int byteCount) { }

	// RVA: 0x5602670 Offset: 0x5602670 VA: 0x5602670
	private static bool TryGetARGB32ByteCount(int width, int height, out int byteCount) { }

	// RVA: 0x5602568 Offset: 0x5602568 VA: 0x5602568
	private static bool get_UseARGB32StreamDecodeBuffer() { }

	// RVA: 0x560358C Offset: 0x560358C VA: 0x560358C
	private static bool CopyPixelsAsRGB(Color32[] pixels, int width, int height, IntPtr dst, int dstByteCount) { }

	// RVA: 0x560372C Offset: 0x560372C VA: 0x560372C
	private static bool CopyPixelsAsARGB32(Color32[] pixels, int width, int height, IntPtr dst, int dstByteCount) { }

	// RVA: 0x5603B7C Offset: 0x5603B7C VA: 0x5603B7C
	private static void .cctor() { }
}
