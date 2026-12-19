// Dll : Assembly-CSharp.dll
// Namespace: InterApp
public static class InterAppUtility // TypeDefIndex: 939
{

	// Fields
	public static InterAppUtility.LogDelegate OnLog; // 0x0
	public static Dictionary<int, BaseAppInfo> appInfos; // 0x8

	// Properties
	public static string[] LSApplicationQueriesSchemes { get; }

	// Methods

	// RVA: 0x16BA574 Offset: 0x16BA574 VA: 0x16BA574
	public static BaseAppInfo Info(InterAppName name) { }

	// RVA: 0x16BA6F0 Offset: 0x16BA6F0 VA: 0x16BA6F0
	public static string[] get_LSApplicationQueriesSchemes() { }

	// RVA: 0x16BAADC Offset: 0x16BAADC VA: 0x16BAADC
	public static void Log(string log) { }

	// RVA: 0x16BABE4 Offset: 0x16BABE4 VA: 0x16BABE4
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class LogDelegate : MulticastDelegate // TypeDefIndex: 938
{

	// Methods

	// RVA: 0x16BB320 Offset: 0x16BB320 VA: 0x16BB320
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x16BB3D4 Offset: 0x16BB3D4 VA: 0x16BB3D4 Slot: 13
	public virtual void Invoke(string log);

	// RVA: 0x16BB3E8 Offset: 0x16BB3E8 VA: 0x16BB3E8 Slot: 14
	public virtual IAsyncResult BeginInvoke(string log, AsyncCallback callback, object object);

	// RVA: 0x16BB438 Offset: 0x16BB438 VA: 0x16BB438 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
