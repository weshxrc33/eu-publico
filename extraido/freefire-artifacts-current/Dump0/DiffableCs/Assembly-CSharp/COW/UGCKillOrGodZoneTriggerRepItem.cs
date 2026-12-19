// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCKillOrGodZoneTriggerRepItem // TypeDefIndex: 14027
{

	// Fields
	public const int PROP_ID_ISKILLZONE = -2502000;
	public const int PROP_ID_SHOWORHIDE = -2502001;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnIsKillZoneChangeEvent; // 0x18
	public Action<bool> OnShowOrHideChangeEvent; // 0x20
	[CompilerGenerated]
	private bool <IsKillZone>k__BackingField; // 0x28
	[CompilerGenerated]
	private bool <ShowOrHide>k__BackingField; // 0x29
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x30

	// Properties
	public bool IsKillZone { get; set; }
	public bool ShowOrHide { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x72502E4 Offset: 0x72502E4 VA: 0x72502E4
	public bool get_IsKillZone() { }

	[CompilerGenerated]
	// RVA: 0x72502EC Offset: 0x72502EC VA: 0x72502EC
	private void set_IsKillZone(bool value) { }

	[CompilerGenerated]
	// RVA: 0x72502F4 Offset: 0x72502F4 VA: 0x72502F4
	public bool get_ShowOrHide() { }

	[CompilerGenerated]
	// RVA: 0x72502FC Offset: 0x72502FC VA: 0x72502FC
	private void set_ShowOrHide(bool value) { }

	[CompilerGenerated]
	// RVA: 0x7250304 Offset: 0x7250304 VA: 0x7250304
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x725030C Offset: 0x725030C VA: 0x725030C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x7250314 Offset: 0x7250314 VA: 0x7250314
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x72504A4 Offset: 0x72504A4 VA: 0x72504A4
	public void OnDestroy() { }

	// RVA: 0x72505AC Offset: 0x72505AC VA: 0x72505AC
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
