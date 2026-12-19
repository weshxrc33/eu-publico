// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[UsedByNativeCode]
[NativeHeader("Runtime/Graphics/DisplayManager.h")]
public class Display // TypeDefIndex: 42261
{

	// Fields
	internal IntPtr nativeDisplay; // 0x10
	public static Display[] displays; // 0x0
	private static Display _mainDisplay; // 0x8
	private static int m_ActiveEditorGameViewTarget; // 0x10
	[CompilerGenerated]
	[DebuggerBrowsable]
	private static Display.DisplaysUpdatedDelegate onDisplaysUpdated; // 0x18

	// Properties
	public int systemWidth { get; }
	public int systemHeight { get; }
	public static Display main { get; }

	// Methods

	// RVA: 0x8D507C4 Offset: 0x8D507C4 VA: 0x8D507C4
	internal void .ctor() { }

	// RVA: 0x8D5080C Offset: 0x8D5080C VA: 0x8D5080C
	internal void .ctor(IntPtr nativeDisplay) { }

	// RVA: 0x8D50838 Offset: 0x8D50838 VA: 0x8D50838
	public int get_systemWidth() { }

	// RVA: 0x8D50968 Offset: 0x8D50968 VA: 0x8D50968
	public int get_systemHeight() { }

	// RVA: 0x8D50A2C Offset: 0x8D50A2C VA: 0x8D50A2C
	public static Vector3 RelativeMouseAt(Vector3 inputMouseCoordinates) { }

	// RVA: 0x8D50B98 Offset: 0x8D50B98 VA: 0x8D50B98
	public static Display get_main() { }

	[RequiredByNativeCode]
	// RVA: 0x8D50C14 Offset: 0x8D50C14 VA: 0x8D50C14
	internal static void RecreateDisplayList(IntPtr[] nativeDisplay) { }

	[RequiredByNativeCode]
	// RVA: 0x8D50DB8 Offset: 0x8D50DB8 VA: 0x8D50DB8
	internal static void FireDisplaysUpdated() { }

	[FreeFunction("UnityDisplayManager_DisplaySystemResolution")]
	// RVA: 0x8D508FC Offset: 0x8D508FC VA: 0x8D508FC
	private static void GetSystemExtImpl(IntPtr nativeDisplay, out int w, out int h) { }

	[FreeFunction("UnityDisplayManager_RelativeMouseAt")]
	// RVA: 0x8D50B18 Offset: 0x8D50B18 VA: 0x8D50B18
	private static int RelativeMouseAtImpl(int x, int y, out int rx, out int ry) { }

	// RVA: 0x8D50E68 Offset: 0x8D50E68 VA: 0x8D50E68
	private static void .cctor() { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
public sealed class DisplaysUpdatedDelegate : MulticastDelegate // TypeDefIndex: 42260
{

	// Methods

	// RVA: 0x8D50FFC Offset: 0x8D50FFC VA: 0x8D50FFC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8D5109C Offset: 0x8D5109C VA: 0x8D5109C Slot: 13
	public virtual void Invoke();
}
