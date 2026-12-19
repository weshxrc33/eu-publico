// Dll : UnityEngine.InputLegacyModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Input/InputBindings.h")]
public class Input // TypeDefIndex: 44385
{

	// Fields
	private static LocationService locationServiceInstance; // 0x0
	private static Gyroscope s_MainGyro; // 0x8

	// Properties
	[NativeThrows]
	public static bool anyKeyDown { get; }
	[NativeThrows]
	public static string inputString { get; }
	[NativeThrows]
	public static Vector3 mousePosition { get; }
	[NativeThrows]
	public static Vector2 mouseScrollDelta { get; }
	public static IMECompositionMode imeCompositionMode { set; }
	public static string compositionString { get; }
	public static Vector2 compositionCursorPos { set; }
	public static int touchCount { get; }
	public static Vector3 acceleration { get; }
	public static LocationService location { get; }
	public static Gyroscope gyro { get; }

	// Methods

	// RVA: 0x8DE9384 Offset: 0x8DE9384 VA: 0x8DE9384
	public static float GetAxis(string axisName) { }

	// RVA: 0x8DE9424 Offset: 0x8DE9424 VA: 0x8DE9424
	public static float GetAxisRaw(string axisName) { }

	// RVA: 0x8DE94C4 Offset: 0x8DE94C4 VA: 0x8DE94C4
	public static bool GetButton(string buttonName) { }

	// RVA: 0x8DE9564 Offset: 0x8DE9564 VA: 0x8DE9564
	public static bool GetButtonDown(string buttonName) { }

	// RVA: 0x8DE9604 Offset: 0x8DE9604 VA: 0x8DE9604
	public static bool GetButtonUp(string buttonName) { }

	[NativeThrows]
	// RVA: 0x8DE96A4 Offset: 0x8DE96A4 VA: 0x8DE96A4
	private static bool GetKeyInt(KeyCode key) { }

	[NativeThrows]
	// RVA: 0x8DE96F4 Offset: 0x8DE96F4 VA: 0x8DE96F4
	private static bool GetKeyUpInt(KeyCode key) { }

	[NativeThrows]
	// RVA: 0x8DE9744 Offset: 0x8DE9744 VA: 0x8DE9744
	private static bool GetKeyDownInt(KeyCode key) { }

	[NativeThrows]
	// RVA: 0x8DE9794 Offset: 0x8DE9794 VA: 0x8DE9794
	public static bool GetMouseButton(int button) { }

	[NativeThrows]
	// RVA: 0x8DE97E4 Offset: 0x8DE97E4 VA: 0x8DE97E4
	public static bool GetMouseButtonDown(int button) { }

	[NativeThrows]
	// RVA: 0x8DE9834 Offset: 0x8DE9834 VA: 0x8DE9834
	public static bool GetMouseButtonUp(int button) { }

	[NativeThrows]
	// RVA: 0x8DE9884 Offset: 0x8DE9884 VA: 0x8DE9884
	public static Touch GetTouch(int index) { }

	// RVA: 0x8DE9970 Offset: 0x8DE9970 VA: 0x8DE9970
	public static bool GetKey(KeyCode key) { }

	// RVA: 0x8DE99C0 Offset: 0x8DE99C0 VA: 0x8DE99C0
	public static bool GetKey(string name) { }

	// RVA: 0x8DE9A60 Offset: 0x8DE9A60 VA: 0x8DE9A60
	public static bool GetKeyUp(KeyCode key) { }

	// RVA: 0x8DE9AB0 Offset: 0x8DE9AB0 VA: 0x8DE9AB0
	public static bool GetKeyDown(KeyCode key) { }

	// RVA: 0x8DE9B00 Offset: 0x8DE9B00 VA: 0x8DE9B00
	public static bool get_anyKeyDown() { }

	// RVA: 0x8DE9B40 Offset: 0x8DE9B40 VA: 0x8DE9B40
	public static string get_inputString() { }

	// RVA: 0x8DE9B80 Offset: 0x8DE9B80 VA: 0x8DE9B80
	public static Vector3 get_mousePosition() { }

	// RVA: 0x8DE9C28 Offset: 0x8DE9C28 VA: 0x8DE9C28
	public static Vector2 get_mouseScrollDelta() { }

	// RVA: 0x8DE9CC8 Offset: 0x8DE9CC8 VA: 0x8DE9CC8
	public static void set_imeCompositionMode(IMECompositionMode value) { }

	// RVA: 0x8DE9D18 Offset: 0x8DE9D18 VA: 0x8DE9D18
	public static string get_compositionString() { }

	// RVA: 0x8DE9D58 Offset: 0x8DE9D58 VA: 0x8DE9D58
	public static void set_compositionCursorPos(Vector2 value) { }

	[FreeFunction("GetTouchCount")]
	// RVA: 0x8DE9E0C Offset: 0x8DE9E0C VA: 0x8DE9E0C
	public static int get_touchCount() { }

	[FreeFunction("GetAcceleration")]
	// RVA: 0x8DE9E4C Offset: 0x8DE9E4C VA: 0x8DE9E4C
	public static Vector3 get_acceleration() { }

	// RVA: 0x8DE9EF4 Offset: 0x8DE9EF4 VA: 0x8DE9EF4
	public static LocationService get_location() { }

	[FreeFunction("GetGyro")]
	// RVA: 0x8DE9FA8 Offset: 0x8DE9FA8 VA: 0x8DE9FA8
	private static int GetGyroInternal() { }

	// RVA: 0x8DE9FE8 Offset: 0x8DE9FE8 VA: 0x8DE9FE8
	public static Gyroscope get_gyro() { }

	// RVA: 0x8DEA0D0 Offset: 0x8DEA0D0 VA: 0x8DEA0D0
	internal static bool CheckDisabled() { }

	// RVA: 0x8DE990C Offset: 0x8DE990C VA: 0x8DE990C
	private static void GetTouch_Injected(int index, out Touch ret) { }

	// RVA: 0x8DE9BD8 Offset: 0x8DE9BD8 VA: 0x8DE9BD8
	private static void get_mousePosition_Injected(out Vector3 ret) { }

	// RVA: 0x8DE9C78 Offset: 0x8DE9C78 VA: 0x8DE9C78
	private static void get_mouseScrollDelta_Injected(out Vector2 ret) { }

	// RVA: 0x8DE9DBC Offset: 0x8DE9DBC VA: 0x8DE9DBC
	private static void set_compositionCursorPos_Injected(ref Vector2 value) { }

	// RVA: 0x8DE9EA4 Offset: 0x8DE9EA4 VA: 0x8DE9EA4
	private static void get_acceleration_Injected(out Vector3 ret) { }
}
