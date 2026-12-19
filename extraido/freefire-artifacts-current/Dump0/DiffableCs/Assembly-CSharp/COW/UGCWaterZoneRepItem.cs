// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCWaterZoneRepItem // TypeDefIndex: 14167
{

	// Fields
	public const int PROP_ID_DECELERATIONRATIO = -201000;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnDecelerationRatioChangeEvent; // 0x18
	[CompilerGenerated]
	private int <DecelerationRatio>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public int DecelerationRatio { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77B39AC Offset: 0x77B39AC VA: 0x77B39AC
	public int get_DecelerationRatio() { }

	[CompilerGenerated]
	// RVA: 0x77B39B4 Offset: 0x77B39B4 VA: 0x77B39B4
	private void set_DecelerationRatio(int value) { }

	[CompilerGenerated]
	// RVA: 0x77B39BC Offset: 0x77B39BC VA: 0x77B39BC
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77B39C4 Offset: 0x77B39C4 VA: 0x77B39C4
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77B39CC Offset: 0x77B39CC VA: 0x77B39CC
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x77B3B2C Offset: 0x77B3B2C VA: 0x77B3B2C
	public void OnDestroy() { }

	// RVA: 0x77B3C24 Offset: 0x77B3C24 VA: 0x77B3C24
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
