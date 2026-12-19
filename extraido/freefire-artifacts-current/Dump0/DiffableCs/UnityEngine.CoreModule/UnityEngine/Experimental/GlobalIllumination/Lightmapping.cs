// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Experimental.GlobalIllumination
public static class Lightmapping // TypeDefIndex: 42832
{

	// Fields
	[RequiredByNativeCode]
	private static readonly Lightmapping.RequestLightsDelegate s_DefaultDelegate; // 0x0
	[RequiredByNativeCode]
	private static Lightmapping.RequestLightsDelegate s_RequestLightsDelegate; // 0x8

	// Methods

	[RequiredByNativeCode]
	// RVA: 0x8DCCB98 Offset: 0x8DCCB98 VA: 0x8DCCB98
	public static void SetDelegate(Lightmapping.RequestLightsDelegate del) { }

	[RequiredByNativeCode]
	// RVA: 0x8DCCC48 Offset: 0x8DCCC48 VA: 0x8DCCC48
	public static Lightmapping.RequestLightsDelegate GetDelegate() { }

	[RequiredByNativeCode]
	// RVA: 0x8DCCCC4 Offset: 0x8DCCCC4 VA: 0x8DCCCC4
	public static void ResetDelegate() { }

	[RequiredByNativeCode]
	// RVA: 0x8DCCD48 Offset: 0x8DCCD48 VA: 0x8DCCD48
	internal static void RequestLights(Light[] lights, IntPtr outLightsPtr, int outLightsCount) { }

	// RVA: 0x8DCCE18 Offset: 0x8DCCE18 VA: 0x8DCCE18
	private static void .cctor() { }
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
public sealed class RequestLightsDelegate : MulticastDelegate // TypeDefIndex: 42830
{

	// Methods

	// RVA: 0x8DCCF80 Offset: 0x8DCCF80 VA: 0x8DCCF80
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8DCD0E8 Offset: 0x8DCD0E8 VA: 0x8DCD0E8 Slot: 13
	public virtual void Invoke(Light[] requests, NativeArray<LightDataGI> lightsOutput);
}

// Dll : UnityEngine.CoreModule.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 42831
{

	// Fields
	public static readonly Lightmapping.<>c <>9; // 0x0

	// Methods

	// RVA: 0x8DCD0FC Offset: 0x8DCD0FC VA: 0x8DCD0FC
	private static void .cctor() { }

	// RVA: 0x8DCD160 Offset: 0x8DCD160 VA: 0x8DCD160
	public void .ctor() { }

	// RVA: 0x8DCD168 Offset: 0x8DCD168 VA: 0x8DCD168
	internal void <.cctor>b__7_0(Light[] requests, NativeArray<LightDataGI> lightsOutput) { }
}
