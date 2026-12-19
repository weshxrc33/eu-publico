// Dll : UnityEngine.VideoModule.dll
// Namespace: UnityEngine.Video
[NativeHeader("Modules/Video/Public/VideoClip.h")]
[RequiredByNativeCode]
public sealed class VideoClip : Object // TypeDefIndex: 44361
{

	// Properties
	public string originalPath { get; }
	public ulong frameCount { get; }
	public double frameRate { get; }
	[NativeName("Duration")]
	public double length { get; }
	public uint width { get; }
	public uint height { get; }
	public uint pixelAspectRatioNumerator { get; }
	public uint pixelAspectRatioDenominator { get; }
	public bool sRGB { get; }
	public ushort audioTrackCount { get; }

	// Methods

	// RVA: 0x8E3E1DC Offset: 0x8E3E1DC VA: 0x8E3E1DC
	private void .ctor() { }

	// RVA: 0x8E3E264 Offset: 0x8E3E264 VA: 0x8E3E264
	public string get_originalPath() { }

	// RVA: 0x8E3E2B4 Offset: 0x8E3E2B4 VA: 0x8E3E2B4
	public ulong get_frameCount() { }

	// RVA: 0x8E3E304 Offset: 0x8E3E304 VA: 0x8E3E304
	public double get_frameRate() { }

	// RVA: 0x8E3E354 Offset: 0x8E3E354 VA: 0x8E3E354
	public double get_length() { }

	// RVA: 0x8E3E3A4 Offset: 0x8E3E3A4 VA: 0x8E3E3A4
	public uint get_width() { }

	// RVA: 0x8E3E3F4 Offset: 0x8E3E3F4 VA: 0x8E3E3F4
	public uint get_height() { }

	// RVA: 0x8E3E444 Offset: 0x8E3E444 VA: 0x8E3E444
	public uint get_pixelAspectRatioNumerator() { }

	// RVA: 0x8E3E494 Offset: 0x8E3E494 VA: 0x8E3E494
	public uint get_pixelAspectRatioDenominator() { }

	[NativeName("IssRGB")]
	// RVA: 0x8E3E4E4 Offset: 0x8E3E4E4 VA: 0x8E3E4E4
	public bool get_sRGB() { }

	// RVA: 0x8E3E534 Offset: 0x8E3E534 VA: 0x8E3E534
	public ushort get_audioTrackCount() { }

	// RVA: 0x8E3E584 Offset: 0x8E3E584 VA: 0x8E3E584
	public ushort GetAudioChannelCount(ushort audioTrackIdx) { }

	// RVA: 0x8E3E5E8 Offset: 0x8E3E5E8 VA: 0x8E3E5E8
	public uint GetAudioSampleRate(ushort audioTrackIdx) { }

	// RVA: 0x8E3E64C Offset: 0x8E3E64C VA: 0x8E3E64C
	public string GetAudioLanguage(ushort audioTrackIdx) { }
}
