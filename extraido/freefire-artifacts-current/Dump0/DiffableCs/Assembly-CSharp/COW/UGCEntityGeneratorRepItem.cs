// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCEntityGeneratorRepItem // TypeDefIndex: 13972
{

	// Fields
	public const int PROP_ID_COUNTEACHBATCH = -2509000;
	public const int PROP_ID_BATCHCOUNT = -2509001;
	public const int PROP_ID_CURBATCH = -2509002;
	public const int PROP_ID_BATCHINTERVAL = -2509003;
	public const int PROP_ID_LOGICENTITY = -2509004;
	public const int PROP_ID_STARTGENTIME = -2509005;
	public const int PROP_ID_ISCONTINUOUS = -2509006;
	public const int PROP_ID_BATCHINTERVALFLOAT = -2509007;
	public const int PROP_ID_TEMPLATEPREFABID = -2509008;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnTemplatePrefabIDChangeEvent; // 0x18
	[CompilerGenerated]
	private string <TemplatePrefabID>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public string TemplatePrefabID { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FCA5F4 Offset: 0x6FCA5F4 VA: 0x6FCA5F4
	public string get_TemplatePrefabID() { }

	[CompilerGenerated]
	// RVA: 0x6FCA5FC Offset: 0x6FCA5FC VA: 0x6FCA5FC
	private void set_TemplatePrefabID(string value) { }

	[CompilerGenerated]
	// RVA: 0x6FCA604 Offset: 0x6FCA604 VA: 0x6FCA604
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6FCA60C Offset: 0x6FCA60C VA: 0x6FCA60C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6FCA614 Offset: 0x6FCA614 VA: 0x6FCA614
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6FCA790 Offset: 0x6FCA790 VA: 0x6FCA790
	public void OnDestroy() { }

	// RVA: 0x6FCA888 Offset: 0x6FCA888 VA: 0x6FCA888
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
