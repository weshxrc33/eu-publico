// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCAppearanceRepItem // TypeDefIndex: 13928
{

	// Fields
	public const int PROP_ID_DIFFUSECOLOR = -125000;
	public const int PROP_ID_RIMCOLOR = -125001;
	public const int PROP_ID_DIFFUSETEXTURE = -125002;
	public const int PROP_ID_RIMTEXTURE = -125003;
	public const int PROP_ID_DIFFUSEALPHA = -125004;
	public const int PROP_ID_RIMALPHA = -125005;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnDiffuseColorChangeEvent; // 0x18
	public Action<int> OnRimColorChangeEvent; // 0x20
	public Action<string> OnDiffuseTextureChangeEvent; // 0x28
	public Action<string> OnRimTextureChangeEvent; // 0x30
	[CompilerGenerated]
	private int <DiffuseColor>k__BackingField; // 0x38
	[CompilerGenerated]
	private int <RimColor>k__BackingField; // 0x3C
	[CompilerGenerated]
	private string <DiffuseTexture>k__BackingField; // 0x40
	[CompilerGenerated]
	private string <RimTexture>k__BackingField; // 0x48
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x50

	// Properties
	public int DiffuseColor { get; set; }
	public int RimColor { get; set; }
	public string DiffuseTexture { get; set; }
	public string RimTexture { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6EABB4C Offset: 0x6EABB4C VA: 0x6EABB4C
	public int get_DiffuseColor() { }

	[CompilerGenerated]
	// RVA: 0x6EABB54 Offset: 0x6EABB54 VA: 0x6EABB54
	private void set_DiffuseColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EABB5C Offset: 0x6EABB5C VA: 0x6EABB5C
	public int get_RimColor() { }

	[CompilerGenerated]
	// RVA: 0x6EABB64 Offset: 0x6EABB64 VA: 0x6EABB64
	private void set_RimColor(int value) { }

	[CompilerGenerated]
	// RVA: 0x6EABB6C Offset: 0x6EABB6C VA: 0x6EABB6C
	public string get_DiffuseTexture() { }

	[CompilerGenerated]
	// RVA: 0x6EABB74 Offset: 0x6EABB74 VA: 0x6EABB74
	private void set_DiffuseTexture(string value) { }

	[CompilerGenerated]
	// RVA: 0x6EABB7C Offset: 0x6EABB7C VA: 0x6EABB7C
	public string get_RimTexture() { }

	[CompilerGenerated]
	// RVA: 0x6EABB84 Offset: 0x6EABB84 VA: 0x6EABB84
	private void set_RimTexture(string value) { }

	[CompilerGenerated]
	// RVA: 0x6EABB8C Offset: 0x6EABB8C VA: 0x6EABB8C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6EABB94 Offset: 0x6EABB94 VA: 0x6EABB94
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6EABB9C Offset: 0x6EABB9C VA: 0x6EABB9C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6EABDA0 Offset: 0x6EABDA0 VA: 0x6EABDA0
	public void OnDestroy() { }

	// RVA: 0x6EABEC8 Offset: 0x6EABEC8 VA: 0x6EABEC8
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
