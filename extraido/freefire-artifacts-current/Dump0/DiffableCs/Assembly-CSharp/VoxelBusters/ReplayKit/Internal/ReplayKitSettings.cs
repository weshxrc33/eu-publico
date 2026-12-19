// Dll : Assembly-CSharp.dll
// Namespace: VoxelBusters.ReplayKit.Internal
public class ReplayKitSettings // TypeDefIndex: 1041
{

	// Fields
	private const string strReplayKitVideoQualityKey = "ReplayKitVideoQuality";
	private const string ReplayKitMicrophoneKey = "ReplayKitMicrophoneKey";
	private const string ReplayKitAudioCodecCombineKey = "ReplayKitAudioCodecCombineKey";
	private const string ReplayKitVideoBitRateKey = "ReplayKitVideoBitRateKey";
	private const string AudioFormatCodeKey = "AudioFormatCodeKey";

	// Properties
	public static bool UsesMicrophone { get; set; }
	public static VideoQuality VideoQuality { get; set; }
	public static bool EnableAudioCodecCombine { get; set; }
	public static bool HighlightRecordRequestPermession { get; }
	public static bool EnableVideoBitRate { get; set; }
	public static bool EncodePCMFloat { get; set; }
	public static bool UseMinimalEncoder { get; }

	// Methods

	// RVA: 0x17C5E4C Offset: 0x17C5E4C VA: 0x17C5E4C
	public static bool get_UsesMicrophone() { }

	// RVA: 0x17CBD88 Offset: 0x17CBD88 VA: 0x17CBD88
	public static void set_UsesMicrophone(bool value) { }

	// RVA: 0x17CBDE0 Offset: 0x17CBDE0 VA: 0x17CBDE0
	public static void SetUsesMicrophone(bool state) { }

	// RVA: 0x17CBDE4 Offset: 0x17CBDE4 VA: 0x17CBDE4
	public static VideoQuality get_VideoQuality() { }

	// RVA: 0x17C68AC Offset: 0x17C68AC VA: 0x17C68AC
	public static void set_VideoQuality(VideoQuality value) { }

	// RVA: 0x17CBE68 Offset: 0x17CBE68 VA: 0x17CBE68
	public static NativeVideoQualityType GetNativeVideoQualityType(VideoQuality videoQuality) { }

	// RVA: 0x17CBA50 Offset: 0x17CBA50 VA: 0x17CBA50
	public static NativeVideoQualityType GetNativeVideoQualityType() { }

	// RVA: 0x17CBE78 Offset: 0x17CBE78 VA: 0x17CBE78
	public static bool get_EnableAudioCodecCombine() { }

	// RVA: 0x17CBE80 Offset: 0x17CBE80 VA: 0x17CBE80
	public static void set_EnableAudioCodecCombine(bool value) { }

	// RVA: 0x17CBED8 Offset: 0x17CBED8 VA: 0x17CBED8
	public static void SetAudioCodecCombine(bool state) { }

	// RVA: 0x17CBEDC Offset: 0x17CBEDC VA: 0x17CBEDC
	public static bool get_HighlightRecordRequestPermession() { }

	// RVA: 0x17CBF34 Offset: 0x17CBF34 VA: 0x17CBF34
	public static bool get_EnableVideoBitRate() { }

	// RVA: 0x17CBF3C Offset: 0x17CBF3C VA: 0x17CBF3C
	public static void set_EnableVideoBitRate(bool value) { }

	// RVA: 0x17CBF94 Offset: 0x17CBF94 VA: 0x17CBF94
	public static void SetVideoBitRate(bool state) { }

	// RVA: 0x17CBF98 Offset: 0x17CBF98 VA: 0x17CBF98
	public static bool get_EncodePCMFloat() { }

	// RVA: 0x17CBFA0 Offset: 0x17CBFA0 VA: 0x17CBFA0
	public static void set_EncodePCMFloat(bool value) { }

	// RVA: 0x17CBFF8 Offset: 0x17CBFF8 VA: 0x17CBFF8
	public static void SetAudioEncodeFormat(bool floating) { }

	// RVA: 0x17CBFFC Offset: 0x17CBFFC VA: 0x17CBFFC
	public static bool get_UseMinimalEncoder() { }

	// RVA: 0x17CC080 Offset: 0x17CC080 VA: 0x17CC080
	public static Camera GetUICamera() { }

	// RVA: 0x17CC0F0 Offset: 0x17CC0F0 VA: 0x17CC0F0
	public static PostEffectManagerBase GetPostEffectManager() { }

	// RVA: 0x17CC32C Offset: 0x17CC32C VA: 0x17CC32C
	public void .ctor() { }
}
