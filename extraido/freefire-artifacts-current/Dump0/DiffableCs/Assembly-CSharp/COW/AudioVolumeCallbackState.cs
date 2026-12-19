// Dll : Assembly-CSharp.dll
// Namespace: COW
internal sealed class AudioVolumeCallbackState // TypeDefIndex: 14328
{

	// Fields
	private const int GrtcLevelFullRange = 32767;
	private readonly Dictionary<string, AudioVolumeRegistration> _otherRegistrations; // 0x10
	[CompilerGenerated]
	private AudioVolumeRegistration <SelfRegistration>k__BackingField; // 0x18

	// Properties
	internal AudioVolumeRegistration SelfRegistration { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x15AD524 Offset: 0x15AD524 VA: 0x15AD524
	internal AudioVolumeRegistration get_SelfRegistration() { }

	[CompilerGenerated]
	// RVA: 0x15AD52C Offset: 0x15AD52C VA: 0x15AD52C
	internal void set_SelfRegistration(AudioVolumeRegistration value) { }

	// RVA: 0x15AD534 Offset: 0x15AD534 VA: 0x15AD534
	internal void SetOtherRegistration(string accountId, AudioVolumeRegistration registration) { }

	// RVA: 0x15AD5E0 Offset: 0x15AD5E0 VA: 0x15AD5E0
	internal bool RemoveOtherRegistration(string accountId) { }

	// RVA: 0x15AD680 Offset: 0x15AD680 VA: 0x15AD680
	internal bool TryGetOtherRegistration(string accountId, out AudioVolumeRegistration registration) { }

	// RVA: 0x15AD72C Offset: 0x15AD72C VA: 0x15AD72C
	internal void Clear() { }

	// RVA: 0x15AD7C4 Offset: 0x15AD7C4 VA: 0x15AD7C4
	internal static float ToCallbackLevel(int grtcLevel, float levelFullRange) { }

	// RVA: 0x15AD8A4 Offset: 0x15AD8A4 VA: 0x15AD8A4
	internal static bool TryToGrtcThreshold(float levelFullRange, float level, AudioVolumeThresholdDirection direction, out int threshold) { }

	// RVA: 0x15ADAA8 Offset: 0x15ADAA8 VA: 0x15ADAA8
	public void .ctor() { }
}
