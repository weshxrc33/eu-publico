// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCResetableEntityRepItem // TypeDefIndex: 14098
{

	// Fields
	public const int PROP_ID_RESETPERROUND = -28000;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnResetPerRoundChangeEvent; // 0x18
	[CompilerGenerated]
	private bool <ResetPerRound>k__BackingField; // 0x20
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x28

	// Properties
	public bool ResetPerRound { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77984D4 Offset: 0x77984D4 VA: 0x77984D4
	public bool get_ResetPerRound() { }

	[CompilerGenerated]
	// RVA: 0x77984DC Offset: 0x77984DC VA: 0x77984DC
	private void set_ResetPerRound(bool value) { }

	[CompilerGenerated]
	// RVA: 0x77984E4 Offset: 0x77984E4 VA: 0x77984E4
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x77984EC Offset: 0x77984EC VA: 0x77984EC
	private void set_UGCEntityID(string value) { }

	// RVA: 0x77984F4 Offset: 0x77984F4 VA: 0x77984F4
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7798650 Offset: 0x7798650 VA: 0x7798650
	public void OnDestroy() { }

	// RVA: 0x7798748 Offset: 0x7798748 VA: 0x7798748
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
