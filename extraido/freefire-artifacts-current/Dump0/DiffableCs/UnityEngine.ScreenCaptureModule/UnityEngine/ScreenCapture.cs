// Dll : UnityEngine.ScreenCaptureModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/ScreenCapture/Public/CaptureScreenshot.h")]
public static class ScreenCapture // TypeDefIndex: 44556
{

	// Methods

	// RVA: 0x8E2DEB0 Offset: 0x8E2DEB0 VA: 0x8E2DEB0
	public static Texture2D CaptureScreenshotAsTexture() { }

	// RVA: 0x8E2DF04 Offset: 0x8E2DF04 VA: 0x8E2DF04
	private static Texture2D CaptureScreenshotAsTexture(int superSize, ScreenCapture.StereoScreenCaptureMode stereoScreenCaptureMode) { }
}

// Dll : UnityEngine.ScreenCaptureModule.dll
// Namespace: 
public enum StereoScreenCaptureMode // TypeDefIndex: 44555
{

	// Fields
	public int value__; // 0x0
	public const ScreenCapture.StereoScreenCaptureMode LeftEye = 1;
	public const ScreenCapture.StereoScreenCaptureMode RightEye = 2;
	public const ScreenCapture.StereoScreenCaptureMode BothEyes = 3;
}
