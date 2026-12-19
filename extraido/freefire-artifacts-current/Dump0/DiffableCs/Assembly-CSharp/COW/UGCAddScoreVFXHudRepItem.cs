// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCAddScoreVFXHudRepItem // TypeDefIndex: 13917
{

	// Fields
	public const int PROP_ID_OPENSTATE = -1037000;
	public const int PROP_ID_SCORENUM = -1037001;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnOpenStateChangeEvent; // 0x18
	public Action<int> OnScoreNumChangeEvent; // 0x20
	[CompilerGenerated]
	private bool <OpenState>k__BackingField; // 0x28
	[CompilerGenerated]
	private int <ScoreNum>k__BackingField; // 0x2C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x30

	// Properties
	public bool OpenState { get; set; }
	public int ScoreNum { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6DA23FC Offset: 0x6DA23FC VA: 0x6DA23FC
	public bool get_OpenState() { }

	[CompilerGenerated]
	// RVA: 0x6DA2404 Offset: 0x6DA2404 VA: 0x6DA2404
	private void set_OpenState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x6DA240C Offset: 0x6DA240C VA: 0x6DA240C
	public int get_ScoreNum() { }

	[CompilerGenerated]
	// RVA: 0x6DA2414 Offset: 0x6DA2414 VA: 0x6DA2414
	private void set_ScoreNum(int value) { }

	[CompilerGenerated]
	// RVA: 0x6DA241C Offset: 0x6DA241C VA: 0x6DA241C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6DA2424 Offset: 0x6DA2424 VA: 0x6DA2424
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6DA242C Offset: 0x6DA242C VA: 0x6DA242C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6DA25BC Offset: 0x6DA25BC VA: 0x6DA25BC
	public void OnDestroy() { }

	// RVA: 0x6DA26C4 Offset: 0x6DA26C4 VA: 0x6DA26C4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
