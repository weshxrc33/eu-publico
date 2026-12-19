// Dll : UnityEngine.AudioModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Video/BaseWebCamTexture.h")]
[NativeHeader("Runtime/Video/ScriptBindings/WebCamTexture.bindings.h")]
[NativeHeader("AudioScriptingClasses.h")]
public sealed class WebCamTexture : Texture // TypeDefIndex: 44244
{

	// Properties
	public static WebCamDevice[] devices { get; }
	[NativeName("Device")]
	public string deviceName { get; }
	public float requestedFPS { get; set; }
	public int requestedWidth { get; set; }
	public int requestedHeight { get; set; }
	public int videoRotationAngle { get; }
	public bool videoVerticallyMirrored { get; }
	public bool didUpdateThisFrame { get; }
	public Nullable<Vector2> autoFocusPoint { get; set; }
	internal Vector2 internalAutoFocusPoint { get; set; }

	// Methods

	[NativeName("Internal_GetDevices")]
	[StaticAccessor("WebCamTextureBindings")]
	// RVA: 0x8D38A20 Offset: 0x8D38A20 VA: 0x8D38A20
	public static WebCamDevice[] get_devices() { }

	// RVA: 0x8D38A60 Offset: 0x8D38A60 VA: 0x8D38A60
	public void .ctor(string deviceName) { }

	// RVA: 0x8D38BB0 Offset: 0x8D38BB0 VA: 0x8D38BB0
	public void .ctor() { }

	// RVA: 0x8D38C64 Offset: 0x8D38C64 VA: 0x8D38C64
	public void Play() { }

	// RVA: 0x8D38CB4 Offset: 0x8D38CB4 VA: 0x8D38CB4
	public void Pause() { }

	// RVA: 0x8D38D04 Offset: 0x8D38D04 VA: 0x8D38D04
	public void Stop() { }

	// RVA: 0x8D38D54 Offset: 0x8D38D54 VA: 0x8D38D54
	public string get_deviceName() { }

	// RVA: 0x8D38DA4 Offset: 0x8D38DA4 VA: 0x8D38DA4
	public float get_requestedFPS() { }

	// RVA: 0x8D38DF4 Offset: 0x8D38DF4 VA: 0x8D38DF4
	public void set_requestedFPS(float value) { }

	// RVA: 0x8D38E58 Offset: 0x8D38E58 VA: 0x8D38E58
	public int get_requestedWidth() { }

	// RVA: 0x8D38EA8 Offset: 0x8D38EA8 VA: 0x8D38EA8
	public void set_requestedWidth(int value) { }

	// RVA: 0x8D38F0C Offset: 0x8D38F0C VA: 0x8D38F0C
	public int get_requestedHeight() { }

	// RVA: 0x8D38F5C Offset: 0x8D38F5C VA: 0x8D38F5C
	public void set_requestedHeight(int value) { }

	// RVA: 0x8D38FC0 Offset: 0x8D38FC0 VA: 0x8D38FC0
	public int get_videoRotationAngle() { }

	[NativeName("IsVideoVerticallyMirrored")]
	// RVA: 0x8D39010 Offset: 0x8D39010 VA: 0x8D39010
	public bool get_videoVerticallyMirrored() { }

	[NativeName("DidUpdateThisFrame")]
	// RVA: 0x8D39060 Offset: 0x8D39060 VA: 0x8D39060
	public bool get_didUpdateThisFrame() { }

	[FreeFunction("WebCamTextureBindings::Internal_GetPixels32", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8D390B0 Offset: 0x8D390B0 VA: 0x8D390B0
	public Color32[] GetPixels32(Color32[] colors) { }

	// RVA: 0x8D39114 Offset: 0x8D39114 VA: 0x8D39114
	public Nullable<Vector2> get_autoFocusPoint() { }

	// RVA: 0x8D39290 Offset: 0x8D39290 VA: 0x8D39290
	public void set_autoFocusPoint(Nullable<Vector2> value) { }

	// RVA: 0x8D39234 Offset: 0x8D39234 VA: 0x8D39234
	internal Vector2 get_internalAutoFocusPoint() { }

	// RVA: 0x8D3935C Offset: 0x8D3935C VA: 0x8D3935C
	internal void set_internalAutoFocusPoint(Vector2 value) { }

	[StaticAccessor("WebCamTextureBindings")]
	// RVA: 0x8D38B28 Offset: 0x8D38B28 VA: 0x8D38B28
	private static void Internal_CreateWebCamTexture(WebCamTexture self, string scriptingDevice, int requestedWidth, int requestedHeight, int maxFramerate) { }

	// RVA: 0x8D393CC Offset: 0x8D393CC VA: 0x8D393CC
	private void get_internalAutoFocusPoint_Injected(out Vector2 ret) { }

	// RVA: 0x8D39430 Offset: 0x8D39430 VA: 0x8D39430
	private void set_internalAutoFocusPoint_Injected(ref Vector2 value) { }
}
