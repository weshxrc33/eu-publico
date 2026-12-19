// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCBaseFilterRepItem // TypeDefIndex: 13932
{

	// Fields
	public const int PROP_ID_TYPE = -480000;
	public const int PROP_ID_BRIGHTNESS = -480001;
	public const int PROP_ID_SATURATION = -480002;
	public const int PROP_ID_CONTRAST = -480003;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnTypeChangeEvent; // 0x18
	public Action<float> OnBrightnessChangeEvent; // 0x20
	public Action<float> OnSaturationChangeEvent; // 0x28
	public Action<float> OnContrastChangeEvent; // 0x30
	[CompilerGenerated]
	private int <Type>k__BackingField; // 0x38
	[CompilerGenerated]
	private float <Brightness>k__BackingField; // 0x3C
	[CompilerGenerated]
	private float <Saturation>k__BackingField; // 0x40
	[CompilerGenerated]
	private float <Contrast>k__BackingField; // 0x44
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x48

	// Properties
	public int Type { get; set; }
	public float Brightness { get; set; }
	public float Saturation { get; set; }
	public float Contrast { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EAD884 Offset: 0x6EAD884 VA: 0x6EAD884
	public int get_Type() { }

	[CompilerGenerated]
	// RVA: 0x6EAD88C Offset: 0x6EAD88C VA: 0x6EAD88C
	private void set_Type(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EAD894 Offset: 0x6EAD894 VA: 0x6EAD894
	public float get_Brightness() { }

	[CompilerGenerated]
	// RVA: 0x6EAD89C Offset: 0x6EAD89C VA: 0x6EAD89C
	private void set_Brightness(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAD8A4 Offset: 0x6EAD8A4 VA: 0x6EAD8A4
	public float get_Saturation() { }

	[CompilerGenerated]
	// RVA: 0x6EAD8AC Offset: 0x6EAD8AC VA: 0x6EAD8AC
	private void set_Saturation(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAD8B4 Offset: 0x6EAD8B4 VA: 0x6EAD8B4
	public float get_Contrast() { }

	[CompilerGenerated]
	// RVA: 0x6EAD8BC Offset: 0x6EAD8BC VA: 0x6EAD8BC
	private void set_Contrast(float value) { }

	[CompilerGenerated]
	// RVA: 0x6EAD8C4 Offset: 0x6EAD8C4 VA: 0x6EAD8C4
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EAD8CC Offset: 0x6EAD8CC VA: 0x6EAD8CC
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EAD8D4 Offset: 0x6EAD8D4 VA: 0x6EAD8D4
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EADAAC Offset: 0x6EADAAC VA: 0x6EADAAC
	public void OnDestroy() { }

	// RVA: 0x6EADBD4 Offset: 0x6EADBD4 VA: 0x6EADBD4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
