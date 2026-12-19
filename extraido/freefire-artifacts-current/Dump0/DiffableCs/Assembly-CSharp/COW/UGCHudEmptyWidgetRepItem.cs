// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCHudEmptyWidgetRepItem // TypeDefIndex: 14003
{

	// Fields
	public const int PROP_ID_ALPHA = -38000;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnAlphaChangeEvent; // 0x18
	[CompilerGenerated]
	private float <Alpha>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public float Alpha { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x712CE50 Offset: 0x712CE50 VA: 0x712CE50
	public float get_Alpha() { }

	[CompilerGenerated]
	// RVA: 0x712CE58 Offset: 0x712CE58 VA: 0x712CE58
	private void set_Alpha(float value) { }

	[CompilerGenerated]
	// RVA: 0x712CE60 Offset: 0x712CE60 VA: 0x712CE60
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x712CE68 Offset: 0x712CE68 VA: 0x712CE68
	private void set_UGCEntityID(string value) { }

	// RVA: 0x712CE70 Offset: 0x712CE70 VA: 0x712CE70
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x712CFCC Offset: 0x712CFCC VA: 0x712CFCC
	public void OnDestroy() { }

	// RVA: 0x712D0C4 Offset: 0x712D0C4 VA: 0x712D0C4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
