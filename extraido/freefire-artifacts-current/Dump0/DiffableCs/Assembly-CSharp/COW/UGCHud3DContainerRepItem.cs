// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCHud3DContainerRepItem // TypeDefIndex: 13999
{

	// Fields
	public const int PROP_ID_RESOURCEID = -300000;
	public const int PROP_ID_SCALE = -300001;
	public const int PROP_ID_ROTATION = -300002;
	public const int PROP_ID_PREFABENTITY = -300003;
	public const int PROP_ID_POSITION = -300004;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnResourceIDChangeEvent; // 0x18
	public Action<Vector3> OnScaleChangeEvent; // 0x20
	public Action<Vector3> OnRotationChangeEvent; // 0x28
	public Action<string> OnPrefabEntityChangeEvent; // 0x30
	public Action<Vector3> OnPositionChangeEvent; // 0x38
	[CompilerGenerated]
	private string <ResourceID>k__BackingField; // 0x40
	[CompilerGenerated]
	private Vector3 <Scale>k__BackingField; // 0x48
	[CompilerGenerated]
	private Vector3 <Rotation>k__BackingField; // 0x54
	[CompilerGenerated]
	private string <PrefabEntity>k__BackingField; // 0x60
	[CompilerGenerated]
	private Vector3 <Position>k__BackingField; // 0x68
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x78

	// Properties
	public string ResourceID { get; set; }
	public Vector3 Scale { get; set; }
	public Vector3 Rotation { get; set; }
	public string PrefabEntity { get; set; }
	public Vector3 Position { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x712ADD4 Offset: 0x712ADD4 VA: 0x712ADD4
	public string get_ResourceID() { }

	[CompilerGenerated]
	// RVA: 0x712ADDC Offset: 0x712ADDC VA: 0x712ADDC
	private void set_ResourceID(string value) { }

	[CompilerGenerated]
	// RVA: 0x712ADE4 Offset: 0x712ADE4 VA: 0x712ADE4
	public Vector3 get_Scale() { }

	[CompilerGenerated]
	// RVA: 0x712ADF0 Offset: 0x712ADF0 VA: 0x712ADF0
	private void set_Scale(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x712ADFC Offset: 0x712ADFC VA: 0x712ADFC
	public Vector3 get_Rotation() { }

	[CompilerGenerated]
	// RVA: 0x712AE08 Offset: 0x712AE08 VA: 0x712AE08
	private void set_Rotation(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x712AE14 Offset: 0x712AE14 VA: 0x712AE14
	public string get_PrefabEntity() { }

	[CompilerGenerated]
	// RVA: 0x712AE1C Offset: 0x712AE1C VA: 0x712AE1C
	private void set_PrefabEntity(string value) { }

	[CompilerGenerated]
	// RVA: 0x712AE24 Offset: 0x712AE24 VA: 0x712AE24
	public Vector3 get_Position() { }

	[CompilerGenerated]
	// RVA: 0x712AE30 Offset: 0x712AE30 VA: 0x712AE30
	private void set_Position(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x712AE3C Offset: 0x712AE3C VA: 0x712AE3C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x712AE44 Offset: 0x712AE44 VA: 0x712AE44
	private void set_UGCEntityID(string value) { }

	// RVA: 0x712AE4C Offset: 0x712AE4C VA: 0x712AE4C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x712B074 Offset: 0x712B074 VA: 0x712B074
	public void OnDestroy() { }

	// RVA: 0x712B1AC Offset: 0x712B1AC VA: 0x712B1AC
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
