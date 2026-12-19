// Dll : UnityEngine.InputLegacyModule.dll
// Namespace: UnityEngine
internal class SendMouseEvents // TypeDefIndex: 44387
{

	// Fields
	private static bool s_MouseUsed; // 0x0
	private static readonly SendMouseEvents.HitInfo[] m_LastHit; // 0x8
	private static readonly SendMouseEvents.HitInfo[] m_MouseDownHit; // 0x10
	private static readonly SendMouseEvents.HitInfo[] m_CurrentHit; // 0x18
	private static Camera[] m_Cameras; // 0x20
	public static Func<KeyValuePair<int, Vector2>> s_GetMouseState; // 0x28
	private static Vector2 s_MousePosition; // 0x30
	private static bool s_MouseButtonPressedThisFrame; // 0x38
	private static bool s_MouseButtonIsPressed; // 0x39

	// Methods

	// RVA: 0x8DEA110 Offset: 0x8DEA110 VA: 0x8DEA110
	private static void UpdateMouse() { }

	[RequiredByNativeCode]
	// RVA: 0x8DEA368 Offset: 0x8DEA368 VA: 0x8DEA368
	private static void SetMouseMoved() { }

	[RequiredByNativeCode]
	// RVA: 0x8DEA3EC Offset: 0x8DEA3EC VA: 0x8DEA3EC
	private static void DoSendMouseEvents(int skipRTCameras) { }

	// RVA: 0x8DEADEC Offset: 0x8DEADEC VA: 0x8DEADEC
	private static void SendEvents(int i, SendMouseEvents.HitInfo hit) { }

	// RVA: 0x8DEB904 Offset: 0x8DEB904 VA: 0x8DEB904
	private static void .cctor() { }
}

// Dll : UnityEngine.InputLegacyModule.dll
// Namespace: 
private struct HitInfo // TypeDefIndex: 44386
{

	// Fields
	public GameObject target; // 0x0
	public Camera camera; // 0x8

	// Methods

	// RVA: 0x8DEB80C Offset: 0x8DEB80C VA: 0x8DEB80C
	public void SendMessage(string name) { }

	// RVA: 0x8DEB74C Offset: 0x8DEB74C VA: 0x8DEB74C
	public static bool op_Implicit(SendMouseEvents.HitInfo exists) { }

	// RVA: 0x8DEB830 Offset: 0x8DEB830 VA: 0x8DEB830
	public static bool Compare(SendMouseEvents.HitInfo lhs, SendMouseEvents.HitInfo rhs) { }
}
