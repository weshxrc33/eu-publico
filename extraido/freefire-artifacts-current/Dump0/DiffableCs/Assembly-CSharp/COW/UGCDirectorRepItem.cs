// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCDirectorRepItem // TypeDefIndex: 13966
{

	// Fields
	public const int PROP_ID_RESOURCE = -511000;
	public const int PROP_ID_AUTOPLAY = -511001;
	public const int PROP_ID_TIMELINE = -511002;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnResourceChangeEvent; // 0x18
	public Action<bool> OnAutoPlayChangeEvent; // 0x20
	public Action<string> OnTimeLineChangeEvent; // 0x28
	[CompilerGenerated]
	private string <Resource>k__BackingField; // 0x30
	[CompilerGenerated]
	private bool <AutoPlay>k__BackingField; // 0x38
	[CompilerGenerated]
	private string <TimeLine>k__BackingField; // 0x40
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x48

	// Properties
	public string Resource { get; set; }
	public bool AutoPlay { get; set; }
	public string TimeLine { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FC84E8 Offset: 0x6FC84E8 VA: 0x6FC84E8
	public string get_Resource() { }

	[CompilerGenerated]
	// RVA: 0x6FC84F0 Offset: 0x6FC84F0 VA: 0x6FC84F0
	private void set_Resource(string value) { }

	[CompilerGenerated]
	// RVA: 0x6FC84F8 Offset: 0x6FC84F8 VA: 0x6FC84F8
	public bool get_AutoPlay() { }

	[CompilerGenerated]
	// RVA: 0x6FC8500 Offset: 0x6FC8500 VA: 0x6FC8500
	private void set_AutoPlay(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6FC8508 Offset: 0x6FC8508 VA: 0x6FC8508
	public string get_TimeLine() { }

	[CompilerGenerated]
	// RVA: 0x6FC8510 Offset: 0x6FC8510 VA: 0x6FC8510
	private void set_TimeLine(string value) { }

	[CompilerGenerated]
	// RVA: 0x6FC8518 Offset: 0x6FC8518 VA: 0x6FC8518
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6FC8520 Offset: 0x6FC8520 VA: 0x6FC8520
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6FC8528 Offset: 0x6FC8528 VA: 0x6FC8528
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6FC8708 Offset: 0x6FC8708 VA: 0x6FC8708
	public void OnDestroy() { }

	// RVA: 0x6FC8820 Offset: 0x6FC8820 VA: 0x6FC8820
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
