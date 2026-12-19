// Dll : Assembly-CSharp.dll
// Namespace: COW
internal sealed class AudioVolumeRegistration // TypeDefIndex: 14330
{

	// Fields
	[CompilerGenerated]
	private readonly Action<AudioVolumeInfo> <Callback>k__BackingField; // 0x10
	[CompilerGenerated]
	private readonly float <LevelFullRange>k__BackingField; // 0x18
	[CompilerGenerated]
	private readonly float <ThresholdLevel>k__BackingField; // 0x1C
	[CompilerGenerated]
	private readonly AudioVolumeThresholdDirection <Direction>k__BackingField; // 0x20

	// Properties
	internal Action<AudioVolumeInfo> Callback { get; }
	internal float LevelFullRange { get; }
	internal float ThresholdLevel { get; }
	internal AudioVolumeThresholdDirection Direction { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x15ADBBC Offset: 0x15ADBBC VA: 0x15ADBBC
	internal Action<AudioVolumeInfo> get_Callback() { }

	[CompilerGenerated]
	// RVA: 0x15ADBC4 Offset: 0x15ADBC4 VA: 0x15ADBC4
	internal float get_LevelFullRange() { }

	[CompilerGenerated]
	// RVA: 0x15ADBCC Offset: 0x15ADBCC VA: 0x15ADBCC
	internal float get_ThresholdLevel() { }

	[CompilerGenerated]
	// RVA: 0x15ADBD4 Offset: 0x15ADBD4 VA: 0x15ADBD4
	internal AudioVolumeThresholdDirection get_Direction() { }

	// RVA: 0x15ADBDC Offset: 0x15ADBDC VA: 0x15ADBDC
	internal void .ctor(Action<AudioVolumeInfo> callback, float levelFullRange, float thresholdLevel, AudioVolumeThresholdDirection direction) { }

	// RVA: 0x15ADC38 Offset: 0x15ADC38 VA: 0x15ADC38
	internal bool MatchesLevel(float level) { }
}
