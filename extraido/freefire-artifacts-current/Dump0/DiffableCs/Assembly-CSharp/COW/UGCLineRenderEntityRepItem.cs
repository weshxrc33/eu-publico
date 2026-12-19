// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCLineRenderEntityRepItem // TypeDefIndex: 14035
{

	// Fields
	public const int PROP_ID_POINTS = -457000;
	public const int PROP_ID_CUSTOMMATERIAL = -457001;
	public const int PROP_ID_WIDTH = -457002;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<List<object>> OnPointsChangeEvent; // 0x18
	public Action<string> OnCustomMaterialChangeEvent; // 0x20
	public Action<float> OnWidthChangeEvent; // 0x28
	[CompilerGenerated]
	private List<object> <Points>k__BackingField; // 0x30
	[CompilerGenerated]
	private string <CustomMaterial>k__BackingField; // 0x38
	[CompilerGenerated]
	private float <Width>k__BackingField; // 0x40
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x48

	// Properties
	public List<object> Points { get; set; }
	public string CustomMaterial { get; set; }
	public float Width { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x72525CC Offset: 0x72525CC VA: 0x72525CC
	public List<object> get_Points() { }

	[CompilerGenerated]
	// RVA: 0x72525D4 Offset: 0x72525D4 VA: 0x72525D4
	private void set_Points(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x72525DC Offset: 0x72525DC VA: 0x72525DC
	public string get_CustomMaterial() { }

	[CompilerGenerated]
	// RVA: 0x72525E4 Offset: 0x72525E4 VA: 0x72525E4
	private void set_CustomMaterial(string value) { }

	[CompilerGenerated]
	// RVA: 0x72525EC Offset: 0x72525EC VA: 0x72525EC
	public float get_Width() { }

	[CompilerGenerated]
	// RVA: 0x72525F4 Offset: 0x72525F4 VA: 0x72525F4
	private void set_Width(float value) { }

	[CompilerGenerated]
	// RVA: 0x72525FC Offset: 0x72525FC VA: 0x72525FC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7252604 Offset: 0x7252604 VA: 0x7252604
	private void set_UGCEntityID(string value) { }

	// RVA: 0x725260C Offset: 0x725260C VA: 0x725260C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x72527E0 Offset: 0x72527E0 VA: 0x72527E0
	public void OnDestroy() { }

	// RVA: 0x72528F8 Offset: 0x72528F8 VA: 0x72528F8
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
