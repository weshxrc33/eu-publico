// Dll : Assembly-CSharp.dll
// Namespace: COW.OpSysExt
internal static class CameraMgr // TypeDefIndex: 32342
{

	// Fields
	private const int EventActionBits = 4;
	private static readonly object _CameraListCallbacksLock; // 0x0
	private static readonly HashSet<CameraMgr.CameraListCallback> _CameraListCallbacks; // 0x8

	// Methods

	// RVA: 0x55D5C9C Offset: 0x55D5C9C VA: 0x55D5C9C
	internal static int Create(string vertexShader, string fragmentShader) { }

	[IDTag(0)]
	// RVA: 0x55D5D00 Offset: 0x55D5D00 VA: 0x55D5D00
	internal static void Configure(int handle, string camera, int width, int height, float frameRate) { }

	[IDTag(1)]
	// RVA: 0x55D6058 Offset: 0x55D6058 VA: 0x55D6058
	internal static void Configure(int handle, string camera, int width, int height, float frameRate, CameraMgr.AnalysisOutput analysisOutput) { }

	// RVA: 0x55D6418 Offset: 0x55D6418 VA: 0x55D6418
	internal static void Stop(int handle) { }

	// RVA: 0x55D65C4 Offset: 0x55D65C4 VA: 0x55D65C4
	internal static void Pause(int handle) { }

	// RVA: 0x55D6770 Offset: 0x55D6770 VA: 0x55D6770
	internal static void Resume(int handle) { }

	// RVA: 0x55D691C Offset: 0x55D691C VA: 0x55D691C
	internal static void SwitchCamera(int handle, string camera) { }

	// RVA: 0x55D6B1C Offset: 0x55D6B1C VA: 0x55D6B1C
	internal static bool CanSetAutoFocusPoint(int handle) { }

	// RVA: 0x55D6CDC Offset: 0x55D6CDC VA: 0x55D6CDC
	internal static void SetAutoFocusPoint(int handle, Vector2 point) { }

	// RVA: 0x55D6F6C Offset: 0x55D6F6C VA: 0x55D6F6C
	internal static string ConsumeDecodedText(int handle) { }

	// RVA: 0x55D7164 Offset: 0x55D7164 VA: 0x55D7164
	internal static double GetAverageDecodeElapsedMs(int handle) { }

	// RVA: 0x55D7324 Offset: 0x55D7324 VA: 0x55D7324
	internal static void ListCamerasAsync(Action<string> callback) { }

	// RVA: 0x55D7488 Offset: 0x55D7488 VA: 0x55D7488
	internal static void SetOutputSize(int handle, int width, int height) { }

	// RVA: 0x55D7500 Offset: 0x55D7500 VA: 0x55D7500
	internal static int GetOutputTextureId(int handle) { }

	// RVA: 0x55D755C Offset: 0x55D755C VA: 0x55D755C
	internal static int GetRGB24FrameVersion(int handle) { }

	// RVA: 0x55D75B8 Offset: 0x55D75B8 VA: 0x55D75B8
	internal static bool IsSessionInvalidated(int handle) { }

	// RVA: 0x55D7614 Offset: 0x55D7614 VA: 0x55D7614
	internal static bool WaitForRGB24Frame(int handle, int afterVersion, int timeoutMs, out int version, out int width, out int height) { }

	// RVA: 0x55D76BC Offset: 0x55D76BC VA: 0x55D76BC
	internal static int CopyRGB24Frame(int handle, int expectedVersion, IntPtr destination, int capacity, out int width, out int height) { }

	// RVA: 0x55D7760 Offset: 0x55D7760 VA: 0x55D7760
	internal static int GetRGB24FrameWidth(int handle) { }

	// RVA: 0x55D77BC Offset: 0x55D77BC VA: 0x55D77BC
	internal static int GetRGB24FrameHeight(int handle) { }

	// RVA: 0x55D7818 Offset: 0x55D7818 VA: 0x55D7818
	internal static void SetShaderSources(string vertexShader, string fragmentShader) { }

	// RVA: 0x55D787C Offset: 0x55D787C VA: 0x55D787C
	internal static void Issue(int handle, int action) { }

	// RVA: 0x55D78E0 Offset: 0x55D78E0 VA: 0x55D78E0
	internal static void Destroy(int handle) { }

	// RVA: 0x55D793C Offset: 0x55D793C VA: 0x55D793C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Flags]
internal enum AnalysisOutput // TypeDefIndex: 32337
{

	// Fields
	public int value__; // 0x0
	public const CameraMgr.AnalysisOutput None = 0;
	public const CameraMgr.AnalysisOutput NativeRGB24 = 1;
	public const CameraMgr.AnalysisOutput DirectImage = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private static class Bridge // TypeDefIndex: 32338
{

	// Fields
	private const string ClassName = "com.garena.opsysext.camera2.Camera2Mgr";
	private static AndroidJavaClass _Class; // 0x0

	// Properties
	private static AndroidJavaClass Class { get; }

	// Methods

	// RVA: 0x55D7A14 Offset: 0x55D7A14 VA: 0x55D7A14
	private static AndroidJavaClass get_Class() { }

	[IDTag(0)]
	// RVA: 0x55D5DA8 Offset: 0x55D5DA8 VA: 0x55D5DA8
	public static void Configure(int handle, string camera, int width, int height, float frameRate) { }

	[IDTag(1)]
	// RVA: 0x55D6118 Offset: 0x55D6118 VA: 0x55D6118
	public static void Configure(int handle, string camera, int width, int height, float frameRate, CameraMgr.AnalysisOutput analysisOutput) { }

	// RVA: 0x55D6478 Offset: 0x55D6478 VA: 0x55D6478
	public static void Stop(int handle) { }

	// RVA: 0x55D6624 Offset: 0x55D6624 VA: 0x55D6624
	public static void Pause(int handle) { }

	// RVA: 0x55D67D0 Offset: 0x55D67D0 VA: 0x55D67D0
	public static void Resume(int handle) { }

	// RVA: 0x55D6988 Offset: 0x55D6988 VA: 0x55D6988
	public static void SwitchCamera(int handle, string camera) { }

	// RVA: 0x55D6B7C Offset: 0x55D6B7C VA: 0x55D6B7C
	public static bool CanSetAutoFocusPoint(int handle) { }

	// RVA: 0x55D6D60 Offset: 0x55D6D60 VA: 0x55D6D60
	public static void SetAutoFocusPoint(int handle, Vector2 point) { }

	// RVA: 0x55D6FCC Offset: 0x55D6FCC VA: 0x55D6FCC
	public static string ConsumeDecodedText(int handle) { }

	// RVA: 0x55D71C4 Offset: 0x55D71C4 VA: 0x55D71C4
	public static double GetAverageDecodeElapsedMs(int handle) { }

	// RVA: 0x55D7B04 Offset: 0x55D7B04 VA: 0x55D7B04
	public static void ListCamerasAsync(AndroidJavaProxy callback) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class CameraListCallback : AndroidJavaProxy // TypeDefIndex: 32340
{

	// Fields
	private Action<string> _Callback; // 0x20

	// Methods

	// RVA: 0x55D7C18 Offset: 0x55D7C18 VA: 0x55D7C18
	public void .ctor(Action<string> callback) { }

	// RVA: 0x55D7CA8 Offset: 0x55D7CA8 VA: 0x55D7CA8
	public void onCameraListResult(string resultJson) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass2_0 // TypeDefIndex: 32339
{

	// Fields
	public CameraMgr.CameraListCallback <>4__this; // 0x10
	public string resultJson; // 0x18

	// Methods

	// RVA: 0x55D7E00 Offset: 0x55D7E00 VA: 0x55D7E00
	public void .ctor() { }

	// RVA: 0x55D7E08 Offset: 0x55D7E08 VA: 0x55D7E08
	internal void <onCameraListResult>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 32341
{

	// Fields
	public Action<string> callback; // 0x10

	// Methods

	// RVA: 0x55D7480 Offset: 0x55D7480 VA: 0x55D7480
	public void .ctor() { }

	// RVA: 0x55D7FBC Offset: 0x55D7FBC VA: 0x55D7FBC
	internal void <ListCamerasAsync>b__0() { }
}
