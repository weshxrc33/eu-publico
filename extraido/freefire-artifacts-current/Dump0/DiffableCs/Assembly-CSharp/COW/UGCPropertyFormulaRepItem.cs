// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCPropertyFormulaRepItem // TypeDefIndex: 14096
{

	// Fields
	public const int PROP_ID_BINDENTITYID = -70000;
	public const int PROP_ID_BINDPROPERTYID = -70001;
	public const int PROP_ID_MINVALUE = -70002;
	public const int PROP_ID_MAXVALUE = -70003;
	public const int PROP_ID_BASEMULTIPLIER = -70004;
	public const int PROP_ID_BEFOREACCUMULATOR = -70005;
	public const int PROP_ID_MULTIPLIER = -70006;
	public const int PROP_ID_SUMMULTIPLIER = -70007;
	public const int PROP_ID_AFTERACCUMULATOR = -70008;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnBindEntityIDChangeEvent; // 0x18
	public Action<long> OnBindPropertyIDChangeEvent; // 0x20
	public Action<float> OnMinValueChangeEvent; // 0x28
	public Action<float> OnMaxValueChangeEvent; // 0x30
	public Action<float> OnBaseMultiplierChangeEvent; // 0x38
	public Action<float> OnBeforeAccumulatorChangeEvent; // 0x40
	public Action<float> OnMultiplierChangeEvent; // 0x48
	public Action<float> OnSumMultiplierChangeEvent; // 0x50
	public Action<float> OnAfterAccumulatorChangeEvent; // 0x58
	[CompilerGenerated]
	private string <BindEntityID>k__BackingField; // 0x60
	[CompilerGenerated]
	private long <BindPropertyID>k__BackingField; // 0x68
	[CompilerGenerated]
	private float <MinValue>k__BackingField; // 0x70
	[CompilerGenerated]
	private float <MaxValue>k__BackingField; // 0x74
	[CompilerGenerated]
	private float <BaseMultiplier>k__BackingField; // 0x78
	[CompilerGenerated]
	private float <BeforeAccumulator>k__BackingField; // 0x7C
	[CompilerGenerated]
	private float <Multiplier>k__BackingField; // 0x80
	[CompilerGenerated]
	private float <SumMultiplier>k__BackingField; // 0x84
	[CompilerGenerated]
	private float <AfterAccumulator>k__BackingField; // 0x88
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x90

	// Properties
	public string BindEntityID { get; set; }
	public long BindPropertyID { get; set; }
	public float MinValue { get; set; }
	public float MaxValue { get; set; }
	public float BaseMultiplier { get; set; }
	public float BeforeAccumulator { get; set; }
	public float Multiplier { get; set; }
	public float SumMultiplier { get; set; }
	public float AfterAccumulator { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x7797A14 Offset: 0x7797A14 VA: 0x7797A14
	public string get_BindEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7797A1C Offset: 0x7797A1C VA: 0x7797A1C
	private void set_BindEntityID(string value) { }

	[CompilerGenerated]
	// RVA: 0x7797A24 Offset: 0x7797A24 VA: 0x7797A24
	public long get_BindPropertyID() { }

	[CompilerGenerated]
	// RVA: 0x7797A2C Offset: 0x7797A2C VA: 0x7797A2C
	private void set_BindPropertyID(long value) { }

	[CompilerGenerated]
	// RVA: 0x7797A34 Offset: 0x7797A34 VA: 0x7797A34
	public float get_MinValue() { }

	[CompilerGenerated]
	// RVA: 0x7797A3C Offset: 0x7797A3C VA: 0x7797A3C
	private void set_MinValue(float value) { }

	[CompilerGenerated]
	// RVA: 0x7797A44 Offset: 0x7797A44 VA: 0x7797A44
	public float get_MaxValue() { }

	[CompilerGenerated]
	// RVA: 0x7797A4C Offset: 0x7797A4C VA: 0x7797A4C
	private void set_MaxValue(float value) { }

	[CompilerGenerated]
	// RVA: 0x7797A54 Offset: 0x7797A54 VA: 0x7797A54
	public float get_BaseMultiplier() { }

	[CompilerGenerated]
	// RVA: 0x7797A5C Offset: 0x7797A5C VA: 0x7797A5C
	private void set_BaseMultiplier(float value) { }

	[CompilerGenerated]
	// RVA: 0x7797A64 Offset: 0x7797A64 VA: 0x7797A64
	public float get_BeforeAccumulator() { }

	[CompilerGenerated]
	// RVA: 0x7797A6C Offset: 0x7797A6C VA: 0x7797A6C
	private void set_BeforeAccumulator(float value) { }

	[CompilerGenerated]
	// RVA: 0x7797A74 Offset: 0x7797A74 VA: 0x7797A74
	public float get_Multiplier() { }

	[CompilerGenerated]
	// RVA: 0x7797A7C Offset: 0x7797A7C VA: 0x7797A7C
	private void set_Multiplier(float value) { }

	[CompilerGenerated]
	// RVA: 0x7797A84 Offset: 0x7797A84 VA: 0x7797A84
	public float get_SumMultiplier() { }

	[CompilerGenerated]
	// RVA: 0x7797A8C Offset: 0x7797A8C VA: 0x7797A8C
	private void set_SumMultiplier(float value) { }

	[CompilerGenerated]
	// RVA: 0x7797A94 Offset: 0x7797A94 VA: 0x7797A94
	public float get_AfterAccumulator() { }

	[CompilerGenerated]
	// RVA: 0x7797A9C Offset: 0x7797A9C VA: 0x7797A9C
	private void set_AfterAccumulator(float value) { }

	[CompilerGenerated]
	// RVA: 0x7797AA4 Offset: 0x7797AA4 VA: 0x7797AA4
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7797AAC Offset: 0x7797AAC VA: 0x7797AAC
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7797AB4 Offset: 0x7797AB4 VA: 0x7797AB4
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7797D50 Offset: 0x7797D50 VA: 0x7797D50
	public void OnDestroy() { }

	// RVA: 0x7797EC8 Offset: 0x7797EC8 VA: 0x7797EC8
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
