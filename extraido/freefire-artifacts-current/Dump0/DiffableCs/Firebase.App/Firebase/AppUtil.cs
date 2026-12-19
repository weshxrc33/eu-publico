// Dll : Firebase.App.dll
// Namespace: Firebase
internal class AppUtil // TypeDefIndex: 44214
{

	// Methods

	// RVA: 0x782E698 Offset: 0x782E698 VA: 0x782E698
	internal static void PollCallbacks() { }

	// RVA: 0x781FB6C Offset: 0x781FB6C VA: 0x781FB6C
	internal static void AppEnableLogCallback(bool arg0) { }

	// RVA: 0x782979C Offset: 0x782979C VA: 0x782979C
	internal static void SetEnabledAllAppCallbacks(bool arg0) { }

	// RVA: 0x7829A68 Offset: 0x7829A68 VA: 0x7829A68
	internal static void SetEnabledAppCallbackByName(string arg0, bool arg1) { }

	// RVA: 0x7829908 Offset: 0x7829908 VA: 0x7829908
	internal static bool GetEnabledAppCallbackByName(string arg0) { }

	// RVA: 0x781FE40 Offset: 0x781FE40 VA: 0x781FE40
	internal static void SetLogFunction(LogUtil.LogMessageDelegate arg0) { }

	// RVA: 0x782B020 Offset: 0x782B020 VA: 0x782B020
	public static GooglePlayServicesAvailability CheckAndroidDependencies() { }

	// RVA: 0x782C0E0 Offset: 0x782C0E0 VA: 0x782C0E0
	public static Task FixAndroidDependenciesAsync() { }

	// RVA: 0x782B4C0 Offset: 0x782B4C0 VA: 0x782B4C0
	internal static void InitializePlayServicesInternal() { }

	// RVA: 0x782B61C Offset: 0x782B61C VA: 0x782B61C
	internal static void TerminatePlayServicesInternal() { }
}
