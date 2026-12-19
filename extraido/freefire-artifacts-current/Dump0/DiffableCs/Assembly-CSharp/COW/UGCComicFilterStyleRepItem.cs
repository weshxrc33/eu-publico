// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCComicFilterStyleRepItem // TypeDefIndex: 13955
{

	// Fields
	public const int PROP_ID_THRESHOLD = -481000;
	public const int PROP_ID_RANGE = -481001;
	public const int PROP_ID_FLASHSPEED = -481002;
	public const int PROP_ID_LINEINTENSITY = -481003;
	public const int PROP_ID_LINESIZE = -481004;
	public const int PROP_ID_PENCILSIZE = -481005;
	public const int PROP_ID_PENCILCORRECTION = -481006;
	public const int PROP_ID_PENCILCOLOR = -481007;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnThresholdChangeEvent; // 0x18
	public Action<float> OnRangeChangeEvent; // 0x20
	public Action<float> OnFlashSpeedChangeEvent; // 0x28
	public Action<float> OnLineIntensityChangeEvent; // 0x30
	public Action<float> OnLineSizeChangeEvent; // 0x38
	public Action<float> OnPencilSizeChangeEvent; // 0x40
	public Action<float> OnPencilCorrectionChangeEvent; // 0x48
	public Action<int> OnPencilColorChangeEvent; // 0x50
	[CompilerGenerated]
	private float <Threshold>k__BackingField; // 0x58
	[CompilerGenerated]
	private float <Range>k__BackingField; // 0x5C
	[CompilerGenerated]
	private float <FlashSpeed>k__BackingField; // 0x60
	[CompilerGenerated]
	private float <LineIntensity>k__BackingField; // 0x64
	[CompilerGenerated]
	private float <LineSize>k__BackingField; // 0x68
	[CompilerGenerated]
	private float <PencilSize>k__BackingField; // 0x6C
	[CompilerGenerated]
	private float <PencilCorrection>k__BackingField; // 0x70
	[CompilerGenerated]
	private int <PencilColor>k__BackingField; // 0x74
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x78

	// Properties
	public float Threshold { get; set; }
	public float Range { get; set; }
	public float FlashSpeed { get; set; }
	public float LineIntensity { get; set; }
	public float LineSize { get; set; }
	public float PencilSize { get; set; }
	public float PencilCorrection { get; set; }
	public int PencilColor { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EB4AB8 Offset: 0x6EB4AB8 VA: 0x6EB4AB8
	public float get_Threshold() { }

	[CompilerGenerated]
	// RVA: 0x6EB4AC0 Offset: 0x6EB4AC0 VA: 0x6EB4AC0
	private void set_Threshold(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EB4AC8 Offset: 0x6EB4AC8 VA: 0x6EB4AC8
	public float get_Range() { }

	[CompilerGenerated]
	// RVA: 0x6EB4AD0 Offset: 0x6EB4AD0 VA: 0x6EB4AD0
	private void set_Range(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EB4AD8 Offset: 0x6EB4AD8 VA: 0x6EB4AD8
	public float get_FlashSpeed() { }

	[CompilerGenerated]
	// RVA: 0x6EB4AE0 Offset: 0x6EB4AE0 VA: 0x6EB4AE0
	private void set_FlashSpeed(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EB4AE8 Offset: 0x6EB4AE8 VA: 0x6EB4AE8
	public float get_LineIntensity() { }

	[CompilerGenerated]
	// RVA: 0x6EB4AF0 Offset: 0x6EB4AF0 VA: 0x6EB4AF0
	private void set_LineIntensity(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EB4AF8 Offset: 0x6EB4AF8 VA: 0x6EB4AF8
	public float get_LineSize() { }

	[CompilerGenerated]
	// RVA: 0x6EB4B00 Offset: 0x6EB4B00 VA: 0x6EB4B00
	private void set_LineSize(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EB4B08 Offset: 0x6EB4B08 VA: 0x6EB4B08
	public float get_PencilSize() { }

	[CompilerGenerated]
	// RVA: 0x6EB4B10 Offset: 0x6EB4B10 VA: 0x6EB4B10
	private void set_PencilSize(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EB4B18 Offset: 0x6EB4B18 VA: 0x6EB4B18
	public float get_PencilCorrection() { }

	[CompilerGenerated]
	// RVA: 0x6EB4B20 Offset: 0x6EB4B20 VA: 0x6EB4B20
	private void set_PencilCorrection(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EB4B28 Offset: 0x6EB4B28 VA: 0x6EB4B28
	public int get_PencilColor() { }

	[CompilerGenerated]
	// RVA: 0x6EB4B30 Offset: 0x6EB4B30 VA: 0x6EB4B30
	private void set_PencilColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EB4B38 Offset: 0x6EB4B38 VA: 0x6EB4B38
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EB4B40 Offset: 0x6EB4B40 VA: 0x6EB4B40
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EB4B48 Offset: 0x6EB4B48 VA: 0x6EB4B48
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EB4DB0 Offset: 0x6EB4DB0 VA: 0x6EB4DB0
	public void OnDestroy() { }

	// RVA: 0x6EB4F18 Offset: 0x6EB4F18 VA: 0x6EB4F18
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
