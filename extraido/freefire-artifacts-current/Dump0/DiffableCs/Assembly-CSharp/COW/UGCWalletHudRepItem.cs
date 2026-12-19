// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCWalletHudRepItem // TypeDefIndex: 14164
{

	// Fields
	public const int PROP_ID_BINDMONEYENTITY = -96000;
	public const int PROP_ID_OFFSET = -96001;
	public const int PROP_ID_SCALE = -96002;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnBindMoneyEntityChangeEvent; // 0x18
	public Action<Vector3> OnOffsetChangeEvent; // 0x20
	public Action<Vector3> OnScaleChangeEvent; // 0x28
	[CompilerGenerated]
	private string <BindMoneyEntity>k__BackingField; // 0x30
	[CompilerGenerated]
	private Vector3 <Offset>k__BackingField; // 0x38
	[CompilerGenerated]
	private Vector3 <Scale>k__BackingField; // 0x44
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x50

	// Properties
	public string BindMoneyEntity { get; set; }
	public Vector3 Offset { get; set; }
	public Vector3 Scale { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77B2D24 Offset: 0x77B2D24 VA: 0x77B2D24
	public string get_BindMoneyEntity() { }

	[CompilerGenerated]
	// RVA: 0x77B2D2C Offset: 0x77B2D2C VA: 0x77B2D2C
	private void set_BindMoneyEntity(string value) { }

	[CompilerGenerated]
	// RVA: 0x77B2D34 Offset: 0x77B2D34 VA: 0x77B2D34
	public Vector3 get_Offset() { }

	[CompilerGenerated]
	// RVA: 0x77B2D40 Offset: 0x77B2D40 VA: 0x77B2D40
	private void set_Offset(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x77B2D4C Offset: 0x77B2D4C VA: 0x77B2D4C
	public Vector3 get_Scale() { }

	[CompilerGenerated]
	// RVA: 0x77B2D58 Offset: 0x77B2D58 VA: 0x77B2D58
	private void set_Scale(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x77B2D64 Offset: 0x77B2D64 VA: 0x77B2D64
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77B2D6C Offset: 0x77B2D6C VA: 0x77B2D6C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77B2D74 Offset: 0x77B2D74 VA: 0x77B2D74
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77B2F40 Offset: 0x77B2F40 VA: 0x77B2F40
	public void OnDestroy() { }

	// RVA: 0x77B3058 Offset: 0x77B3058 VA: 0x77B3058
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
