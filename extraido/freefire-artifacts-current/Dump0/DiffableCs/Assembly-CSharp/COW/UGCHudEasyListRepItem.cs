// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCHudEasyListRepItem // TypeDefIndex: 14002
{

	// Fields
	public const int PROP_ID_FILLDIRECTION = -498000;
	public const int PROP_ID_CELLSIZE = -498001;
	public const int PROP_ID_SPACE = -498002;
	public const int PROP_ID_CONSTRAINT = -498003;
	public const int PROP_ID_CONSTRAINTCOUNT = -498004;
	public const int PROP_ID_OFFSETUPDOWN = -498005;
	public const int PROP_ID_OFFSETLEFTRIGHT = -498006;
	public const int PROP_ID_CELLPREFAB = -498007;
	public const int PROP_ID_EXTRACACHELINECOUNT = -498008;
	public const int PROP_ID_ALLOWMULTIPLESELECTIONS = -498009;
	public const int PROP_ID_DATALIST = -498010;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnFillDirectionChangeEvent; // 0x18
	public Action<Vector2> OnCellSizeChangeEvent; // 0x20
	public Action<Vector2> OnSpaceChangeEvent; // 0x28
	public Action<int> OnConstraintChangeEvent; // 0x30
	public Action<int> OnConstraintCountChangeEvent; // 0x38
	public Action<Vector2> OnOffsetUpDownChangeEvent; // 0x40
	public Action<Vector2> OnOffsetLeftRightChangeEvent; // 0x48
	public Action<string> OnCellPrefabChangeEvent; // 0x50
	public Action<int> OnExtraCacheLineCountChangeEvent; // 0x58
	public Action<bool> OnAllowMultipleSelectionsChangeEvent; // 0x60
	public Action<List<object>> OnDataListChangeEvent; // 0x68
	[CompilerGenerated]
	private int <FillDirection>k__BackingField; // 0x70
	[CompilerGenerated]
	private Vector2 <CellSize>k__BackingField; // 0x74
	[CompilerGenerated]
	private Vector2 <Space>k__BackingField; // 0x7C
	[CompilerGenerated]
	private int <Constraint>k__BackingField; // 0x84
	[CompilerGenerated]
	private int <ConstraintCount>k__BackingField; // 0x88
	[CompilerGenerated]
	private Vector2 <OffsetUpDown>k__BackingField; // 0x8C
	[CompilerGenerated]
	private Vector2 <OffsetLeftRight>k__BackingField; // 0x94
	[CompilerGenerated]
	private string <CellPrefab>k__BackingField; // 0xA0
	[CompilerGenerated]
	private int <ExtraCacheLineCount>k__BackingField; // 0xA8
	[CompilerGenerated]
	private bool <AllowMultipleSelections>k__BackingField; // 0xAC
	[CompilerGenerated]
	private List<object> <DataList>k__BackingField; // 0xB0
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0xB8

	// Properties
	public int FillDirection { get; set; }
	public Vector2 CellSize { get; set; }
	public Vector2 Space { get; set; }
	public int Constraint { get; set; }
	public int ConstraintCount { get; set; }
	public Vector2 OffsetUpDown { get; set; }
	public Vector2 OffsetLeftRight { get; set; }
	public string CellPrefab { get; set; }
	public int ExtraCacheLineCount { get; set; }
	public bool AllowMultipleSelections { get; set; }
	public List<object> DataList { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x712C604 Offset: 0x712C604 VA: 0x712C604
	public int get_FillDirection() { }

	[CompilerGenerated]
	// RVA: 0x712C60C Offset: 0x712C60C VA: 0x712C60C
	private void set_FillDirection(int value) { }

	[CompilerGenerated]
	// RVA: 0x712C614 Offset: 0x712C614 VA: 0x712C614
	public Vector2 get_CellSize() { }

	[CompilerGenerated]
	// RVA: 0x712C61C Offset: 0x712C61C VA: 0x712C61C
	private void set_CellSize(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x712C624 Offset: 0x712C624 VA: 0x712C624
	public Vector2 get_Space() { }

	[CompilerGenerated]
	// RVA: 0x712C62C Offset: 0x712C62C VA: 0x712C62C
	private void set_Space(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x712C634 Offset: 0x712C634 VA: 0x712C634
	public int get_Constraint() { }

	[CompilerGenerated]
	// RVA: 0x712C63C Offset: 0x712C63C VA: 0x712C63C
	private void set_Constraint(int value) { }

	[CompilerGenerated]
	// RVA: 0x712C644 Offset: 0x712C644 VA: 0x712C644
	public int get_ConstraintCount() { }

	[CompilerGenerated]
	// RVA: 0x712C64C Offset: 0x712C64C VA: 0x712C64C
	private void set_ConstraintCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x712C654 Offset: 0x712C654 VA: 0x712C654
	public Vector2 get_OffsetUpDown() { }

	[CompilerGenerated]
	// RVA: 0x712C65C Offset: 0x712C65C VA: 0x712C65C
	private void set_OffsetUpDown(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x712C664 Offset: 0x712C664 VA: 0x712C664
	public Vector2 get_OffsetLeftRight() { }

	[CompilerGenerated]
	// RVA: 0x712C66C Offset: 0x712C66C VA: 0x712C66C
	private void set_OffsetLeftRight(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x712C674 Offset: 0x712C674 VA: 0x712C674
	public string get_CellPrefab() { }

	[CompilerGenerated]
	// RVA: 0x712C67C Offset: 0x712C67C VA: 0x712C67C
	private void set_CellPrefab(string value) { }

	[CompilerGenerated]
	// RVA: 0x712C684 Offset: 0x712C684 VA: 0x712C684
	public int get_ExtraCacheLineCount() { }

	[CompilerGenerated]
	// RVA: 0x712C68C Offset: 0x712C68C VA: 0x712C68C
	private void set_ExtraCacheLineCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x712C694 Offset: 0x712C694 VA: 0x712C694
	public bool get_AllowMultipleSelections() { }

	[CompilerGenerated]
	// RVA: 0x712C69C Offset: 0x712C69C VA: 0x712C69C
	private void set_AllowMultipleSelections(bool value) { }

	[CompilerGenerated]
	// RVA: 0x712C6A4 Offset: 0x712C6A4 VA: 0x712C6A4
	public List<object> get_DataList() { }

	[CompilerGenerated]
	// RVA: 0x712C6AC Offset: 0x712C6AC VA: 0x712C6AC
	private void set_DataList(List<object> value) { }

	[CompilerGenerated]
	// RVA: 0x712C6B4 Offset: 0x712C6B4 VA: 0x712C6B4
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x712C6BC Offset: 0x712C6BC VA: 0x712C6BC
	private void set_UGCEntityID(string value) { }

	// RVA: 0x712C6C4 Offset: 0x712C6C4 VA: 0x712C6C4
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x712C9C4 Offset: 0x712C9C4 VA: 0x712C9C4
	public void OnDestroy() { }

	// RVA: 0x712CB5C Offset: 0x712CB5C VA: 0x712CB5C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
