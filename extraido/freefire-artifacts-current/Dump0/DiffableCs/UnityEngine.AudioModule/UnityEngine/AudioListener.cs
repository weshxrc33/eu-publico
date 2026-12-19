// Dll : UnityEngine.AudioModule.dll
// Namespace: UnityEngine
[RequireComponent]
[StaticAccessor(played = , Circles = , skipSpawnInBREvent = , _assetBundle = , m_Point = , ItemMaterialNode1_NoAlpha = , ItemMaterialNode1_NoAlpha = , m_lastHitFlyTime = , <ThrowsException>k__BackingField = )]
public sealed class AudioListener : AudioBehaviour // TypeDefIndex: 44236
{

	// Properties
	public static float volume { get; set; }
	[NativeProperty("ListenerPause")]
	public static bool pause { get; set; }
	public AudioVelocityUpdateMode velocityUpdateMode { get; set; }

	// Methods

	[NativeThrows]
	// RVA: 0x8D3575C Offset: 0x8D3575C VA: 0x8D3575C
	private static void GetOutputDataHelper([Out] float[] samples, int channel) { }

	[NativeThrows]
	// RVA: 0x8D357C0 Offset: 0x8D357C0 VA: 0x8D357C0
	private static void GetSpectrumDataHelper([Out] float[] samples, int channel, FFTWindow window) { }

	// RVA: 0x8D3582C Offset: 0x8D3582C VA: 0x8D3582C
	public static float get_volume() { }

	// RVA: 0x8D3586C Offset: 0x8D3586C VA: 0x8D3586C
	public static void set_volume(float value) { }

	// RVA: 0x8D358C0 Offset: 0x8D358C0 VA: 0x8D358C0
	public static bool get_pause() { }

	// RVA: 0x8D35900 Offset: 0x8D35900 VA: 0x8D35900
	public static void set_pause(bool value) { }

	// RVA: 0x8D35950 Offset: 0x8D35950 VA: 0x8D35950
	public AudioVelocityUpdateMode get_velocityUpdateMode() { }

	// RVA: 0x8D359A0 Offset: 0x8D359A0 VA: 0x8D359A0
	public void set_velocityUpdateMode(AudioVelocityUpdateMode value) { }

	[Obsolete("GetOutputData returning a float[] is deprecated, use GetOutputData and pass a pre allocated array instead.")]
	// RVA: 0x8D35A04 Offset: 0x8D35A04 VA: 0x8D35A04
	public static float[] GetOutputData(int numSamples, int channel) { }

	// RVA: 0x8D35A94 Offset: 0x8D35A94 VA: 0x8D35A94
	public static void GetOutputData(float[] samples, int channel) { }

	[Obsolete("GetSpectrumData returning a float[] is deprecated, use GetSpectrumData and pass a pre allocated array instead.")]
	// RVA: 0x8D35AF8 Offset: 0x8D35AF8 VA: 0x8D35AF8
	public static float[] GetSpectrumData(int numSamples, int channel, FFTWindow window) { }

	// RVA: 0x8D35B98 Offset: 0x8D35B98 VA: 0x8D35B98
	public static void GetSpectrumData(float[] samples, int channel, FFTWindow window) { }

	// RVA: 0x8D35C04 Offset: 0x8D35C04 VA: 0x8D35C04
	public void .ctor() { }
}
