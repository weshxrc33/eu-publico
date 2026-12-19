// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Extension]
public static class NGUIMath // TypeDefIndex: 41616
{

	// Methods

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x14B5474 Offset: 0x14B5474 VA: 0x14B5474
	public static float Lerp(float from, float to, float factor) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x14B548C Offset: 0x14B548C VA: 0x14B548C
	public static int ClampIndex(int val, int max) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x14B54A4 Offset: 0x14B54A4 VA: 0x14B54A4
	public static int RepeatIndex(int val, int max) { }

	[DebuggerStepThrough]
	[DebuggerHidden]
	// RVA: 0x14B54E0 Offset: 0x14B54E0 VA: 0x14B54E0
	public static float WrapAngle(float angle) { }

	[DebuggerStepThrough]
	[DebuggerHidden]
	// RVA: 0x14B553C Offset: 0x14B553C VA: 0x14B553C
	public static float Wrap01(float val) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x14B55BC Offset: 0x14B55BC VA: 0x14B55BC
	public static int HexToDecimal(char ch) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x14B55E4 Offset: 0x14B55E4 VA: 0x14B55E4
	public static char DecimalToHexChar(int num) { }

	[DebuggerStepThrough]
	[DebuggerHidden]
	// RVA: 0x14B5608 Offset: 0x14B5608 VA: 0x14B5608
	public static string DecimalToHex8(int num) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x14B5674 Offset: 0x14B5674 VA: 0x14B5674
	public static string DecimalToHex24(int num) { }

	[DebuggerStepThrough]
	[DebuggerHidden]
	// RVA: 0x14B56E0 Offset: 0x14B56E0 VA: 0x14B56E0
	public static string DecimalToHex32(int num) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x14B573C Offset: 0x14B573C VA: 0x14B573C
	public static int ColorToInt(Color c) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x14B5B54 Offset: 0x14B5B54 VA: 0x14B5B54
	public static Color IntToColor(int val) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x14B5BA4 Offset: 0x14B5BA4 VA: 0x14B5BA4
	public static string IntToBinary(int val, int bits) { }

	[DebuggerStepThrough]
	[DebuggerHidden]
	// RVA: 0x14B5CCC Offset: 0x14B5CCC VA: 0x14B5CCC
	public static Color HexToColor(uint val) { }

	// RVA: 0x14B2550 Offset: 0x14B2550 VA: 0x14B2550
	public static Rect ConvertToTexCoords(Rect rect, int width, int height) { }

	// RVA: 0x14B5D1C Offset: 0x14B5D1C VA: 0x14B5D1C
	public static Rect ConvertToPixels(Rect rect, int width, int height, bool round) { }

	// RVA: 0x14B6170 Offset: 0x14B6170 VA: 0x14B6170
	public static Rect MakePixelPerfect(Rect rect) { }

	// RVA: 0x14B6514 Offset: 0x14B6514 VA: 0x14B6514
	public static Rect MakePixelPerfect(Rect rect, int width, int height) { }

	// RVA: 0x14B6918 Offset: 0x14B6918 VA: 0x14B6918
	public static Vector2 ConstrainRect(Vector2 minRect, Vector2 maxRect, Vector2 minArea, Vector2 maxArea) { }

	// RVA: 0x14B69EC Offset: 0x14B69EC VA: 0x14B69EC
	public static Bounds CalculateAbsoluteWidgetBounds(Transform trans) { }

	// RVA: 0x14B6DB0 Offset: 0x14B6DB0 VA: 0x14B6DB0
	public static Bounds CalculateRelativeWidgetBounds(Transform trans) { }

	// RVA: 0x14B7058 Offset: 0x14B7058 VA: 0x14B7058
	public static Bounds CalculateRelativeWidgetBounds(Transform trans, bool considerInactive) { }

	// RVA: 0x14B7068 Offset: 0x14B7068 VA: 0x14B7068
	public static Bounds CalculateRelativeWidgetBounds(Transform relativeTo, Transform content) { }

	// RVA: 0x14B6DC0 Offset: 0x14B6DC0 VA: 0x14B6DC0
	public static Bounds CalculateRelativeWidgetBounds(Transform relativeTo, Transform content, bool considerInactive, bool considerChildren = true) { }

	[DebuggerHidden]
	[DebuggerStepThrough]
	// RVA: 0x14B7074 Offset: 0x14B7074 VA: 0x14B7074
	private static void CalculateRelativeWidgetBounds(Transform content, bool considerInactive, bool isRoot, ref Matrix4x4 toLocal, ref Vector3 vMin, ref Vector3 vMax, ref bool isSet, bool considerChildren) { }

	// RVA: 0x14B7B04 Offset: 0x14B7B04 VA: 0x14B7B04
	public static Vector3 SpringDampen(ref Vector3 velocity, float strength, float deltaTime) { }

	// RVA: 0x14B7CC4 Offset: 0x14B7CC4 VA: 0x14B7CC4
	public static Vector2 SpringDampen(ref Vector2 velocity, float strength, float deltaTime) { }

	// RVA: 0x14B7E68 Offset: 0x14B7E68 VA: 0x14B7E68
	public static float SpringLerp(float strength, float deltaTime) { }

	// RVA: 0x14B7FDC Offset: 0x14B7FDC VA: 0x14B7FDC
	public static float SpringLerp(float from, float to, float strength, float deltaTime) { }

	// RVA: 0x14B8190 Offset: 0x14B8190 VA: 0x14B8190
	public static Vector2 SpringLerp(Vector2 from, Vector2 to, float strength, float deltaTime) { }

	// RVA: 0x14B81FC Offset: 0x14B81FC VA: 0x14B81FC
	public static Vector3 SpringLerp(Vector3 from, Vector3 to, float strength, float deltaTime) { }

	// RVA: 0x14B8284 Offset: 0x14B8284 VA: 0x14B8284
	public static Quaternion SpringLerp(Quaternion from, Quaternion to, float strength, float deltaTime) { }

	// RVA: 0x14B8304 Offset: 0x14B8304 VA: 0x14B8304
	public static float RotateTowards(float from, float to, float maxAngle) { }

	// RVA: 0x14B8380 Offset: 0x14B8380 VA: 0x14B8380
	private static float DistancePointToLineSegment(Vector2 point, Vector2 a, Vector2 b) { }

	// RVA: 0x14B8504 Offset: 0x14B8504 VA: 0x14B8504
	public static float DistanceToRectangle(Vector2[] screenPoints, Vector2 mousePos) { }

	// RVA: 0x14B8770 Offset: 0x14B8770 VA: 0x14B8770
	public static float DistanceToRectangle(Vector3[] worldPoints, Vector2 mousePos, Camera cam) { }

	// RVA: 0x14B88D8 Offset: 0x14B88D8 VA: 0x14B88D8
	public static Vector2 GetPivotOffset(UIWidget.Pivot pv) { }

	// RVA: 0x14B8954 Offset: 0x14B8954 VA: 0x14B8954
	public static UIWidget.Pivot GetPivot(Vector2 offset) { }

	// RVA: 0x14B89BC Offset: 0x14B89BC VA: 0x14B89BC
	public static void MoveWidget(UIRect w, float x, float y) { }

	// RVA: 0x14B89C0 Offset: 0x14B89C0 VA: 0x14B89C0
	public static void MoveRect(UIRect rect, float x, float y) { }

	// RVA: 0x14B8CF8 Offset: 0x14B8CF8 VA: 0x14B8CF8
	public static void ResizeWidget(UIWidget w, UIWidget.Pivot pivot, float x, float y, int minWidth, int minHeight) { }

	// RVA: 0x14B8D14 Offset: 0x14B8D14 VA: 0x14B8D14
	public static void ResizeWidget(UIWidget w, UIWidget.Pivot pivot, float x, float y, int minWidth, int minHeight, int maxWidth, int maxHeight) { }

	// RVA: 0x14B9AF8 Offset: 0x14B9AF8 VA: 0x14B9AF8
	public static void AdjustWidget(UIWidget w, float left, float bottom, float right, float top) { }

	// RVA: 0x14B90B8 Offset: 0x14B90B8 VA: 0x14B90B8
	public static void AdjustWidget(UIWidget w, float left, float bottom, float right, float top, int minWidth, int minHeight) { }

	// RVA: 0x14B90CC Offset: 0x14B90CC VA: 0x14B90CC
	public static void AdjustWidget(UIWidget w, float left, float bottom, float right, float top, int minWidth, int minHeight, int maxWidth, int maxHeight) { }

	// RVA: 0x14B9B14 Offset: 0x14B9B14 VA: 0x14B9B14
	public static int AdjustByDPI(float height) { }

	// RVA: 0x14B9CA8 Offset: 0x14B9CA8 VA: 0x14B9CA8
	public static Vector2 ScreenToPixels(Vector2 pos, Transform relativeTo) { }

	// RVA: 0x14BA0E0 Offset: 0x14BA0E0 VA: 0x14BA0E0
	public static Vector2 ScreenToParentPixels(Vector2 pos, Transform relativeTo) { }

	// RVA: 0x14BA35C Offset: 0x14BA35C VA: 0x14BA35C
	public static Vector3 WorldToLocalPoint(Vector3 worldPos, Camera worldCam, Camera uiCam, Transform relativeTo) { }

	[Extension]
	// RVA: 0x14BA4CC Offset: 0x14BA4CC VA: 0x14BA4CC
	public static void OverlayPosition(Transform trans, Vector3 worldPos, Camera worldCam, Camera myCam) { }

	[Extension]
	// RVA: 0x14BA5F8 Offset: 0x14BA5F8 VA: 0x14BA5F8
	public static void OverlayPosition(Transform trans, Vector3 worldPos, Camera worldCam) { }

	[Extension]
	// RVA: 0x14BA738 Offset: 0x14BA738 VA: 0x14BA738
	public static void OverlayPosition(Transform trans, Transform target) { }
}
