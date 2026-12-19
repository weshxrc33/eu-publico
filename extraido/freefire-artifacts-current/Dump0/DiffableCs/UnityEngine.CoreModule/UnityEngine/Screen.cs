// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Graphics/ScreenManager.h")]
[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
[NativeHeader("Runtime/Graphics/WindowLayout.h")]
[StaticAccessor("GetScreenManager()")]
public sealed class Screen // TypeDefIndex: 42265
{

	// Properties
	public static int width { get; }
	public static int height { get; }
	public static float dpi { get; }
	[NativeProperty("ScreenTimeout")]
	public static int sleepTimeout { get; set; }
	public static Resolution currentResolution { get; }
	public static FullScreenMode fullScreenMode { set; }
	public static Rect safeArea { get; }

	// Methods

	[NativeMethod(Name = "GetWidth", IsThreadSafe = true)]
	// RVA: 0x8D512D4 Offset: 0x8D512D4 VA: 0x8D512D4
	public static int get_width() { }

	[NativeMethod(Name = "GetHeight", IsThreadSafe = true)]
	// RVA: 0x8D51314 Offset: 0x8D51314 VA: 0x8D51314
	public static int get_height() { }

	[NativeName("GetDPI")]
	// RVA: 0x8D51354 Offset: 0x8D51354 VA: 0x8D51354
	public static float get_dpi() { }

	// RVA: 0x8D51394 Offset: 0x8D51394 VA: 0x8D51394
	public static int get_sleepTimeout() { }

	// RVA: 0x8D513D4 Offset: 0x8D513D4 VA: 0x8D513D4
	public static void set_sleepTimeout(int value) { }

	// RVA: 0x8D51424 Offset: 0x8D51424 VA: 0x8D51424
	public static Resolution get_currentResolution() { }

	[NativeName("RequestSetFullscreenModeFromScript")]
	// RVA: 0x8D514C4 Offset: 0x8D514C4 VA: 0x8D514C4
	public static void set_fullScreenMode(FullScreenMode value) { }

	// RVA: 0x8D51514 Offset: 0x8D51514 VA: 0x8D51514
	public static Rect get_safeArea() { }

	[NativeName("RequestResolution")]
	// RVA: 0x8D515B8 Offset: 0x8D515B8 VA: 0x8D515B8
	public static void SetResolution(int width, int height, FullScreenMode fullscreenMode, RefreshRate preferredRefreshRate) { }

	[Obsolete("SetResolution(int, int, bool, int) is obsolete. Use SetResolution(int, int, FullScreenMode, RefreshRate) instead.")]
	[EditorBrowsable]
	// RVA: 0x8D516A8 Offset: 0x8D516A8 VA: 0x8D516A8
	public static void SetResolution(int width, int height, bool fullscreen, int preferredRefreshRate) { }

	// RVA: 0x8D51728 Offset: 0x8D51728 VA: 0x8D51728
	public static void SetResolution(int width, int height, bool fullscreen) { }

	// RVA: 0x8D51474 Offset: 0x8D51474 VA: 0x8D51474
	private static void get_currentResolution_Injected(out Resolution ret) { }

	// RVA: 0x8D51568 Offset: 0x8D51568 VA: 0x8D51568
	private static void get_safeArea_Injected(out Rect ret) { }

	// RVA: 0x8D51628 Offset: 0x8D51628 VA: 0x8D51628
	private static void SetResolution_Injected(int width, int height, FullScreenMode fullscreenMode, ref RefreshRate preferredRefreshRate) { }
}
