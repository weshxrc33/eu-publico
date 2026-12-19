// Dll : UnityEngine.IMGUIModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/IMGUI/GUISkin.bindings.h")]
[NativeHeader("Modules/IMGUI/GUI.bindings.h")]
public class GUI // TypeDefIndex: 43984
{

	// Fields
	private static int s_HotTextField; // 0x0
	private static readonly int s_BoxHash; // 0x4
	private static readonly int s_ButonHash; // 0x8
	private static readonly int s_RepeatButtonHash; // 0xC
	private static readonly int s_ToggleHash; // 0x10
	private static readonly int s_ButtonGridHash; // 0x14
	private static readonly int s_SliderHash; // 0x18
	private static readonly int s_BeginGroupHash; // 0x1C
	private static readonly int s_ScrollviewHash; // 0x20
	[DebuggerBrowsable]
	[CompilerGenerated]
	private static DateTime <nextScrollStepTime>k__BackingField; // 0x28
	private static GUISkin s_Skin; // 0x30
	internal static Rect s_ToolTipRect; // 0x38
	[CompilerGenerated]
	[DebuggerBrowsable]
	private static GenericStack <scrollViewStates>k__BackingField; // 0x48

	// Properties
	public static Color color { get; set; }
	public static Color contentColor { get; set; }
	public static bool changed { set; }
	internal static Material blendMaterial { get; }
	internal static Material blitMaterial { get; }
	internal static Material roundedRectMaterial { get; }
	internal static Material roundedRectWithColorPerBorderMaterial { get; }
	internal static DateTime nextScrollStepTime { set; }
	public static GUISkin skin { get; set; }
	internal static GenericStack scrollViewStates { get; }

	// Methods

	// RVA: 0x8DD7858 Offset: 0x8DD7858 VA: 0x8DD7858
	public static Color get_color() { }

	// RVA: 0x8DD7954 Offset: 0x8DD7954 VA: 0x8DD7954
	public static void set_color(Color value) { }

	// RVA: 0x8DD7A5C Offset: 0x8DD7A5C VA: 0x8DD7A5C
	public static Color get_contentColor() { }

	// RVA: 0x8DD7B58 Offset: 0x8DD7B58 VA: 0x8DD7B58
	public static void set_contentColor(Color value) { }

	// RVA: 0x8DD7C60 Offset: 0x8DD7C60 VA: 0x8DD7C60
	public static void set_changed(bool value) { }

	[FreeFunction("GetGUIBlendMaterial")]
	// RVA: 0x8DD7CB0 Offset: 0x8DD7CB0 VA: 0x8DD7CB0
	internal static Material get_blendMaterial() { }

	[FreeFunction("GetGUIBlitMaterial")]
	// RVA: 0x8DD7CF0 Offset: 0x8DD7CF0 VA: 0x8DD7CF0
	internal static Material get_blitMaterial() { }

	[FreeFunction("GetGUIRoundedRectMaterial")]
	// RVA: 0x8DD7D30 Offset: 0x8DD7D30 VA: 0x8DD7D30
	internal static Material get_roundedRectMaterial() { }

	[FreeFunction("GetGUIRoundedRectWithColorPerBorderMaterial")]
	// RVA: 0x8DD7D70 Offset: 0x8DD7D70 VA: 0x8DD7D70
	internal static Material get_roundedRectWithColorPerBorderMaterial() { }

	// RVA: 0x8DD7DB0 Offset: 0x8DD7DB0 VA: 0x8DD7DB0
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x8DD80F0 Offset: 0x8DD80F0 VA: 0x8DD80F0
	internal static void set_nextScrollStepTime(DateTime value) { }

	// RVA: 0x8DD817C Offset: 0x8DD817C VA: 0x8DD817C
	public static void set_skin(GUISkin value) { }

	// RVA: 0x8DD8510 Offset: 0x8DD8510 VA: 0x8DD8510
	public static GUISkin get_skin() { }

	// RVA: 0x8DD8320 Offset: 0x8DD8320 VA: 0x8DD8320
	internal static void DoSetSkin(GUISkin newSkin) { }

	// RVA: 0x8DD87A8 Offset: 0x8DD87A8 VA: 0x8DD87A8
	public static void Label(Rect position, string text) { }

	// RVA: 0x8DD8B08 Offset: 0x8DD8B08 VA: 0x8DD8B08
	public static void Label(Rect position, string text, GUIStyle style) { }

	// RVA: 0x8DD8A20 Offset: 0x8DD8A20 VA: 0x8DD8A20
	public static void Label(Rect position, GUIContent content, GUIStyle style) { }

	// RVA: 0x8DD90F0 Offset: 0x8DD90F0 VA: 0x8DD90F0
	public static void DrawTexture(Rect position, Texture image) { }

	// RVA: 0x8DD922C Offset: 0x8DD922C VA: 0x8DD922C
	public static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode) { }

	// RVA: 0x8DD9324 Offset: 0x8DD9324 VA: 0x8DD9324
	public static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend) { }

	// RVA: 0x8DD93D0 Offset: 0x8DD93D0 VA: 0x8DD93D0
	public static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend, float imageAspect) { }

	// RVA: 0x8DD95EC Offset: 0x8DD95EC VA: 0x8DD95EC
	public static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend, float imageAspect, Color color, float borderWidth, float borderRadius) { }

	// RVA: 0x8DD970C Offset: 0x8DD970C VA: 0x8DD970C
	public static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend, float imageAspect, Color color, Vector4 borderWidths, float borderRadius) { }

	// RVA: 0x8DD98E4 Offset: 0x8DD98E4 VA: 0x8DD98E4
	public static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend, float imageAspect, Color color, Vector4 borderWidths, Vector4 borderRadiuses) { }

	// RVA: 0x8DD9A48 Offset: 0x8DD9A48 VA: 0x8DD9A48
	internal static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend, float imageAspect, Color color, Vector4 borderWidths, Vector4 borderRadiuses, bool drawSmoothCorners) { }

	// RVA: 0x8DD9B94 Offset: 0x8DD9B94 VA: 0x8DD9B94
	internal static void DrawTexture(Rect position, Texture image, ScaleMode scaleMode, bool alphaBlend, float imageAspect, Color leftColor, Color topColor, Color rightColor, Color bottomColor, Vector4 borderWidths, Vector4 borderRadiuses, bool drawSmoothCorners) { }

	// RVA: 0x8DDA3A0 Offset: 0x8DDA3A0 VA: 0x8DDA3A0
	internal static bool CalculateScaledTextureRects(Rect position, ScaleMode scaleMode, float imageAspect, ref Rect outScreenRect, ref Rect outSourceRect) { }

	// RVA: 0x8DD8C90 Offset: 0x8DD8C90 VA: 0x8DD8C90
	private static void DoLabel(Rect position, GUIContent content, GUIStyle style) { }

	[CompilerGenerated]
	// RVA: 0x8DDA690 Offset: 0x8DDA690 VA: 0x8DDA690
	internal static GenericStack get_scrollViewStates() { }

	[RequiredByNativeCode]
	// RVA: 0x8DDA70C Offset: 0x8DDA70C VA: 0x8DDA70C
	internal static void CallWindowDelegate(GUI.WindowFunction func, int id, int instanceID, GUISkin _skin, int forceRect, float width, float height, GUIStyle style) { }

	// RVA: 0x8DD7904 Offset: 0x8DD7904 VA: 0x8DD7904
	private static void get_color_Injected(out Color ret) { }

	// RVA: 0x8DD7A0C Offset: 0x8DD7A0C VA: 0x8DD7A0C
	private static void set_color_Injected(ref Color value) { }

	// RVA: 0x8DD7B08 Offset: 0x8DD7B08 VA: 0x8DD7B08
	private static void get_contentColor_Injected(out Color ret) { }

	// RVA: 0x8DD7C10 Offset: 0x8DD7C10 VA: 0x8DD7C10
	private static void set_contentColor_Injected(ref Color value) { }
}

// Dll : UnityEngine.IMGUIModule.dll
// Namespace: 
public sealed class WindowFunction : MulticastDelegate // TypeDefIndex: 43983
{

	// Methods

	// RVA: 0x8DDB7D4 Offset: 0x8DDB7D4 VA: 0x8DDB7D4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8DDB878 Offset: 0x8DDB878 VA: 0x8DDB878 Slot: 13
	public virtual void Invoke(int id);
}
