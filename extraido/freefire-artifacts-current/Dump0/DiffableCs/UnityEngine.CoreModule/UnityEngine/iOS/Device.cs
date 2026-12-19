// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.iOS
[NativeHeader("PlatformDependent/iPhonePlayer/IOSScriptBindings.h")]
public sealed class Device // TypeDefIndex: 42706
{

	// Properties
	public static string systemVersion { get; }
	public static DeviceGeneration generation { get; }

	// Methods

	[NativeConditional("PLATFORM_IOS")]
	[FreeFunction("systeminfo::GetDeviceSystemVersion")]
	// RVA: 0x8DB8FDC Offset: 0x8DB8FDC VA: 0x8DB8FDC
	public static string get_systemVersion() { }

	[NativeConditional("PLATFORM_IOS")]
	[FreeFunction("UnityDeviceGeneration")]
	// RVA: 0x8DB901C Offset: 0x8DB901C VA: 0x8DB901C
	public static DeviceGeneration get_generation() { }
}
