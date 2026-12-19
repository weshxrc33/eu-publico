// Dll : UnityEngine.InputLegacyModule.dll
// Namespace: UnityEngine
[NativeHeader("Runtime/Input/LocationService.h")]
[NativeHeader("Runtime/Input/InputBindings.h")]
public class LocationService // TypeDefIndex: 44383
{

	// Properties
	public LocationServiceStatus status { get; }
	public LocationInfo lastData { get; }

	// Methods

	[FreeFunction("LocationService::GetLocationStatus")]
	// RVA: 0x8DE8C68 Offset: 0x8DE8C68 VA: 0x8DE8C68
	internal static LocationServiceStatus GetLocationStatus() { }

	[FreeFunction("LocationService::GetLastLocation")]
	// RVA: 0x8DE8CA8 Offset: 0x8DE8CA8 VA: 0x8DE8CA8
	internal static LocationInfo GetLastLocation() { }

	[FreeFunction("LocationService::SetDesiredAccuracy")]
	// RVA: 0x8DE8D54 Offset: 0x8DE8D54 VA: 0x8DE8D54
	internal static void SetDesiredAccuracy(float value) { }

	[FreeFunction("LocationService::SetDistanceFilter")]
	// RVA: 0x8DE8DA8 Offset: 0x8DE8DA8 VA: 0x8DE8DA8
	internal static void SetDistanceFilter(float value) { }

	[FreeFunction("LocationService::StartUpdatingLocation")]
	// RVA: 0x8DE8DFC Offset: 0x8DE8DFC VA: 0x8DE8DFC
	internal static void StartUpdatingLocation() { }

	[FreeFunction("LocationService::StopUpdatingLocation")]
	// RVA: 0x8DE8E3C Offset: 0x8DE8E3C VA: 0x8DE8E3C
	internal static void StopUpdatingLocation() { }

	// RVA: 0x8DE8E7C Offset: 0x8DE8E7C VA: 0x8DE8E7C
	public LocationServiceStatus get_status() { }

	// RVA: 0x8DE8EBC Offset: 0x8DE8EBC VA: 0x8DE8EBC
	public LocationInfo get_lastData() { }

	// RVA: 0x8DE8FCC Offset: 0x8DE8FCC VA: 0x8DE8FCC
	public void Start(float desiredAccuracyInMeters, float updateDistanceInMeters) { }

	// RVA: 0x8DE908C Offset: 0x8DE908C VA: 0x8DE908C
	public void Start() { }

	// RVA: 0x8DE913C Offset: 0x8DE913C VA: 0x8DE913C
	public void Stop() { }

	// RVA: 0x8DE917C Offset: 0x8DE917C VA: 0x8DE917C
	public void .ctor() { }

	// RVA: 0x8DE8D04 Offset: 0x8DE8D04 VA: 0x8DE8D04
	private static void GetLastLocation_Injected(out LocationInfo ret) { }
}
