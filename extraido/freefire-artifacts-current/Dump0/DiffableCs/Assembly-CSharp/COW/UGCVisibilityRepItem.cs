// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCVisibilityRepItem // TypeDefIndex: 14163
{

	// Fields
	public const int PROP_ID_VISIBLE = -170000;
	public const int PROP_ID_VISIBILITYLAYER = -170001;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnVisibleChangeEvent; // 0x18
	public Action<int> OnVisibilityLayerChangeEvent; // 0x20
	[CompilerGenerated]
	private bool <Visible>k__BackingField; // 0x28
	[CompilerGenerated]
	private int <VisibilityLayer>k__BackingField; // 0x2C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x30

	// Properties
	public bool Visible { get; set; }
	public int VisibilityLayer { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77B2910 Offset: 0x77B2910 VA: 0x77B2910
	public bool get_Visible() { }

	[CompilerGenerated]
	// RVA: 0x77B2918 Offset: 0x77B2918 VA: 0x77B2918
	private void set_Visible(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77B2920 Offset: 0x77B2920 VA: 0x77B2920
	public int get_VisibilityLayer() { }

	[CompilerGenerated]
	// RVA: 0x77B2928 Offset: 0x77B2928 VA: 0x77B2928
	private void set_VisibilityLayer(int value) { }

	[CompilerGenerated]
	// RVA: 0x77B2930 Offset: 0x77B2930 VA: 0x77B2930
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77B2938 Offset: 0x77B2938 VA: 0x77B2938
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77B2940 Offset: 0x77B2940 VA: 0x77B2940
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77B2AD0 Offset: 0x77B2AD0 VA: 0x77B2AD0
	public void OnDestroy() { }

	// RVA: 0x77B2BD8 Offset: 0x77B2BD8 VA: 0x77B2BD8
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
