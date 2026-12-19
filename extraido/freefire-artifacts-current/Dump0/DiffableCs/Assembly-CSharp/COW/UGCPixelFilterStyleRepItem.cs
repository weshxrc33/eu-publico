// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCPixelFilterStyleRepItem // TypeDefIndex: 14071
{

	// Fields
	public const int PROP_ID_PIXELISATION = -483000;
	public const int PROP_ID_COLOROFFSET = -483001;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnPixelisationChangeEvent; // 0x18
	public Action<int> OnColorOffsetChangeEvent; // 0x20
	[CompilerGenerated]
	private float <Pixelisation>k__BackingField; // 0x28
	[CompilerGenerated]
	private int <ColorOffset>k__BackingField; // 0x2C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x30

	// Properties
	public float Pixelisation { get; set; }
	public int ColorOffset { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x777A704 Offset: 0x777A704 VA: 0x777A704
	public float get_Pixelisation() { }

	[CompilerGenerated]
	// RVA: 0x777A70C Offset: 0x777A70C VA: 0x777A70C
	private void set_Pixelisation(float value) { }

	[CompilerGenerated]
	// RVA: 0x777A714 Offset: 0x777A714 VA: 0x777A714
	public int get_ColorOffset() { }

	[CompilerGenerated]
	// RVA: 0x777A71C Offset: 0x777A71C VA: 0x777A71C
	private void set_ColorOffset(int value) { }

	[CompilerGenerated]
	// RVA: 0x777A724 Offset: 0x777A724 VA: 0x777A724
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x777A72C Offset: 0x777A72C VA: 0x777A72C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x777A734 Offset: 0x777A734 VA: 0x777A734
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x777A8C4 Offset: 0x777A8C4 VA: 0x777A8C4
	public void OnDestroy() { }

	// RVA: 0x777A9CC Offset: 0x777A9CC VA: 0x777A9CC
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
