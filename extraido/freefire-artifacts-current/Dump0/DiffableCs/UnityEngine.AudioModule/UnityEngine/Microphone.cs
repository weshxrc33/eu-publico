// Dll : UnityEngine.AudioModule.dll
// Namespace: UnityEngine
[StaticAccessor("GetAudioManager()")]
public sealed class Microphone // TypeDefIndex: 44241
{

	// Properties
	public static string[] devices { get; }

	// Methods

	[NativeMethod(IsThreadSafe = true)]
	// RVA: 0x8D38258 Offset: 0x8D38258 VA: 0x8D38258
	private static int GetMicrophoneDeviceIDFromName(string name) { }

	// RVA: 0x8D382A8 Offset: 0x8D382A8 VA: 0x8D382A8
	private static AudioClip StartRecord(int deviceID, bool loop, float lengthSec, int frequency) { }

	// RVA: 0x8D38328 Offset: 0x8D38328 VA: 0x8D38328
	private static void EndRecord(int deviceID) { }

	// RVA: 0x8D38378 Offset: 0x8D38378 VA: 0x8D38378
	private static bool IsRecording(int deviceID) { }

	[NativeMethod(IsThreadSafe = true)]
	// RVA: 0x8D383C8 Offset: 0x8D383C8 VA: 0x8D383C8
	private static int GetRecordPosition(int deviceID) { }

	// RVA: 0x8D38418 Offset: 0x8D38418 VA: 0x8D38418
	public static AudioClip Start(string deviceName, bool loop, int lengthSec, int frequency) { }

	// RVA: 0x8D385BC Offset: 0x8D385BC VA: 0x8D385BC
	public static void End(string deviceName) { }

	[NativeName("GetRecordDevices")]
	// RVA: 0x8D3865C Offset: 0x8D3865C VA: 0x8D3865C
	public static string[] get_devices() { }

	// RVA: 0x8D3869C Offset: 0x8D3869C VA: 0x8D3869C
	public static bool IsRecording(string deviceName) { }

	// RVA: 0x8D38740 Offset: 0x8D38740 VA: 0x8D38740
	public static int GetPosition(string deviceName) { }
}
