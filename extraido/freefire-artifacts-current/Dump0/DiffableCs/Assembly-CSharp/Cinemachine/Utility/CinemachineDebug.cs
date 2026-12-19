// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine.Utility
public class CinemachineDebug // TypeDefIndex: 1509
{

	// Fields
	private static HashSet<Object> mClients; // 0x0
	public static CinemachineDebug.OnGUIDelegate OnGUIHandlers; // 0x8
	private static List<StringBuilder> mAvailableStringBuilders; // 0x10

	// Methods

	// RVA: 0x20FE5CC Offset: 0x20FE5CC VA: 0x20FE5CC
	public static void ReleaseScreenPos(Object client) { }

	// RVA: 0x20FE68C Offset: 0x20FE68C VA: 0x20FE68C
	public static Rect GetScreenPos(Object client, string text, GUIStyle style) { }

	// RVA: 0x20F3838 Offset: 0x20F3838 VA: 0x20F3838
	public static StringBuilder SBFromPool() { }

	// RVA: 0x20F3948 Offset: 0x20F3948 VA: 0x20F3948
	public static void ReturnToPool(StringBuilder sb) { }

	// RVA: 0x20FE998 Offset: 0x20FE998 VA: 0x20FE998
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnGUIDelegate : MulticastDelegate // TypeDefIndex: 1508
{

	// Methods

	// RVA: 0x20FE9F8 Offset: 0x20FE9F8 VA: 0x20FE9F8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x20FEA98 Offset: 0x20FEA98 VA: 0x20FEA98 Slot: 13
	public virtual void Invoke();

	// RVA: 0x20FEAAC Offset: 0x20FEAAC VA: 0x20FEAAC Slot: 14
	public virtual IAsyncResult BeginInvoke(AsyncCallback callback, object object);

	// RVA: 0x20FEB04 Offset: 0x20FEB04 VA: 0x20FEB04 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
