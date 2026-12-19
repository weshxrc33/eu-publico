// Dll : UnityEngine.UIModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/UI/CanvasManager.h")]
[NativeHeader("Modules/UI/Canvas.h")]
[NativeClass("UI::Canvas")]
[RequireComponent]
[NativeHeader("Modules/UI/UIStructs.h")]
public sealed class Canvas : Behaviour // TypeDefIndex: 44502
{

	// Fields
	[DebuggerBrowsable]
	[CompilerGenerated]
	private static Canvas.WillRenderCanvases preWillRenderCanvases; // 0x0
	[DebuggerBrowsable]
	[CompilerGenerated]
	private static Canvas.WillRenderCanvases willRenderCanvases; // 0x8
	[CompilerGenerated]
	[DebuggerBrowsable]
	private static Action<int> <externBeginRenderOverlays>k__BackingField; // 0x10
	[DebuggerBrowsable]
	[CompilerGenerated]
	private static Action<int, int> <externRenderOverlaysBefore>k__BackingField; // 0x18
	[DebuggerBrowsable]
	[CompilerGenerated]
	private static Action<int> <externEndRenderOverlays>k__BackingField; // 0x20

	// Properties
	public float referencePixelsPerUnit { get; }
	internal static Action<int> externBeginRenderOverlays { get; }
	internal static Action<int, int> externRenderOverlaysBefore { get; }
	internal static Action<int> externEndRenderOverlays { get; }

	// Methods

	// RVA: 0x8E36710 Offset: 0x8E36710 VA: 0x8E36710
	public float get_referencePixelsPerUnit() { }

	[CompilerGenerated]
	// RVA: 0x8E36760 Offset: 0x8E36760 VA: 0x8E36760
	internal static Action<int> get_externBeginRenderOverlays() { }

	[CompilerGenerated]
	// RVA: 0x8E367AC Offset: 0x8E367AC VA: 0x8E367AC
	internal static Action<int, int> get_externRenderOverlaysBefore() { }

	[CompilerGenerated]
	// RVA: 0x8E367F8 Offset: 0x8E367F8 VA: 0x8E367F8
	internal static Action<int> get_externEndRenderOverlays() { }

	[RequiredByNativeCode]
	// RVA: 0x8E36844 Offset: 0x8E36844 VA: 0x8E36844
	private static void SendPreWillRenderCanvases() { }

	[RequiredByNativeCode]
	// RVA: 0x8E368AC Offset: 0x8E368AC VA: 0x8E368AC
	private static void SendWillRenderCanvases() { }

	[RequiredByNativeCode]
	// RVA: 0x8E36914 Offset: 0x8E36914 VA: 0x8E36914
	private static void BeginRenderExtraOverlays(int displayIndex) { }

	[RequiredByNativeCode]
	// RVA: 0x8E36990 Offset: 0x8E36990 VA: 0x8E36990
	private static void RenderExtraOverlaysBefore(int displayIndex, int sortingOrder) { }

	[RequiredByNativeCode]
	// RVA: 0x8E36A14 Offset: 0x8E36A14 VA: 0x8E36A14
	private static void EndRenderExtraOverlays(int displayIndex) { }
}

// Dll : UnityEngine.UIModule.dll
// Namespace: 
public sealed class WillRenderCanvases : MulticastDelegate // TypeDefIndex: 44501
{

	// Methods

	// RVA: 0x8E36AE8 Offset: 0x8E36AE8 VA: 0x8E36AE8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8E36B88 Offset: 0x8E36B88 VA: 0x8E36B88 Slot: 13
	public virtual void Invoke();
}
