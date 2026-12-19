// Dll : UnityEngine.InputLegacyModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Input/GetInput.h")]
public class Gyroscope // TypeDefIndex: 44380
{

	// Fields
	private int m_GyroIndex; // 0x10

	// Properties
	public Vector3 rotationRate { get; }
	public Vector3 rotationRateUnbiased { get; }
	public Vector3 gravity { get; }
	public Quaternion attitude { get; }
	public bool enabled { get; set; }

	// Methods

	// RVA: 0x8DE85FC Offset: 0x8DE85FC VA: 0x8DE85FC
	internal void .ctor(int index) { }

	[FreeFunction("GetGyroRotationRate")]
	// RVA: 0x8DE8628 Offset: 0x8DE8628 VA: 0x8DE8628
	private static Vector3 rotationRate_Internal(int idx) { }

	[FreeFunction("GetGyroRotationRateUnbiased")]
	// RVA: 0x8DE86F0 Offset: 0x8DE86F0 VA: 0x8DE86F0
	private static Vector3 rotationRateUnbiased_Internal(int idx) { }

	[FreeFunction("GetGravity")]
	// RVA: 0x8DE87B8 Offset: 0x8DE87B8 VA: 0x8DE87B8
	private static Vector3 gravity_Internal(int idx) { }

	[FreeFunction("GetAttitude")]
	// RVA: 0x8DE8880 Offset: 0x8DE8880 VA: 0x8DE8880
	private static Quaternion attitude_Internal(int idx) { }

	[FreeFunction("IsGyroEnabled")]
	// RVA: 0x8DE8944 Offset: 0x8DE8944 VA: 0x8DE8944
	private static bool getEnabled_Internal(int idx) { }

	[FreeFunction("SetGyroEnabled")]
	// RVA: 0x8DE8994 Offset: 0x8DE8994 VA: 0x8DE8994
	private static void setEnabled_Internal(int idx, bool enabled) { }

	// RVA: 0x8DE89F8 Offset: 0x8DE89F8 VA: 0x8DE89F8
	public Vector3 get_rotationRate() { }

	// RVA: 0x8DE8A58 Offset: 0x8DE8A58 VA: 0x8DE8A58
	public Vector3 get_rotationRateUnbiased() { }

	// RVA: 0x8DE8AB8 Offset: 0x8DE8AB8 VA: 0x8DE8AB8
	public Vector3 get_gravity() { }

	// RVA: 0x8DE8B18 Offset: 0x8DE8B18 VA: 0x8DE8B18
	public Quaternion get_attitude() { }

	// RVA: 0x8DE8B74 Offset: 0x8DE8B74 VA: 0x8DE8B74
	public bool get_enabled() { }

	// RVA: 0x8DE8BC4 Offset: 0x8DE8BC4 VA: 0x8DE8BC4
	public void set_enabled(bool value) { }

	// RVA: 0x8DE868C Offset: 0x8DE868C VA: 0x8DE868C
	private static void rotationRate_Internal_Injected(int idx, out Vector3 ret) { }

	// RVA: 0x8DE8754 Offset: 0x8DE8754 VA: 0x8DE8754
	private static void rotationRateUnbiased_Internal_Injected(int idx, out Vector3 ret) { }

	// RVA: 0x8DE881C Offset: 0x8DE881C VA: 0x8DE881C
	private static void gravity_Internal_Injected(int idx, out Vector3 ret) { }

	// RVA: 0x8DE88E0 Offset: 0x8DE88E0 VA: 0x8DE88E0
	private static void attitude_Internal_Injected(int idx, out Quaternion ret) { }
}
