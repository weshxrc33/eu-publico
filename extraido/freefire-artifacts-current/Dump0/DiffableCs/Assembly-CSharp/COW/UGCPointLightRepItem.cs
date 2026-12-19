// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCPointLightRepItem // TypeDefIndex: 14085
{

	// Fields
	public const int PROP_ID_INTENSITY = -218000;
	public const int PROP_ID_RANGE = -218001;
	public const int PROP_ID_COLOR = -218002;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnIntensityChangeEvent; // 0x18
	public Action<float> OnRangeChangeEvent; // 0x20
	public Action<int> OnColorChangeEvent; // 0x28
	[CompilerGenerated]
	private float <Intensity>k__BackingField; // 0x30
	[CompilerGenerated]
	private float <Range>k__BackingField; // 0x34
	[CompilerGenerated]
	private int <Color>k__BackingField; // 0x38
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x40

	// Properties
	public float Intensity { get; set; }
	public float Range { get; set; }
	public int Color { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7792FB4 Offset: 0x7792FB4 VA: 0x7792FB4
	public float get_Intensity() { }

	[CompilerGenerated]
	// RVA: 0x7792FBC Offset: 0x7792FBC VA: 0x7792FBC
	private void set_Intensity(float value) { }

	[CompilerGenerated]
	// RVA: 0x7792FC4 Offset: 0x7792FC4 VA: 0x7792FC4
	public float get_Range() { }

	[CompilerGenerated]
	// RVA: 0x7792FCC Offset: 0x7792FCC VA: 0x7792FCC
	private void set_Range(float value) { }

	[CompilerGenerated]
	// RVA: 0x7792FD4 Offset: 0x7792FD4 VA: 0x7792FD4
	public int get_Color() { }

	[CompilerGenerated]
	// RVA: 0x7792FDC Offset: 0x7792FDC VA: 0x7792FDC
	private void set_Color(int value) { }

	[CompilerGenerated]
	// RVA: 0x7792FE4 Offset: 0x7792FE4 VA: 0x7792FE4
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7792FEC Offset: 0x7792FEC VA: 0x7792FEC
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7792FF4 Offset: 0x7792FF4 VA: 0x7792FF4
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77931A8 Offset: 0x77931A8 VA: 0x77931A8
	public void OnDestroy() { }

	// RVA: 0x77932C0 Offset: 0x77932C0 VA: 0x77932C0
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
