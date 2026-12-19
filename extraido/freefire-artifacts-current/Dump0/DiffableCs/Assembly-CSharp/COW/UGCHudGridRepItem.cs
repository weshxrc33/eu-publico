// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCHudGridRepItem // TypeDefIndex: 14004
{

	// Fields
	public const int PROP_ID_LAYOUTTYPE = -266000;
	public const int PROP_ID_CONTENTORIGIN = -266001;
	public const int PROP_ID_FILLDIRECTION = -266002;
	public const int PROP_ID_CELLSIZE = -266003;
	public const int PROP_ID_SPACE = -266004;
	public const int PROP_ID_CONSTRAINT = -266005;
	public const int PROP_ID_CONSTRAINTCOUNT = -266006;
	public const int PROP_ID_OFFSETUPDOWN = -266007;
	public const int PROP_ID_OFFSETLEFTRIGHT = -266008;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnLayoutTypeChangeEvent; // 0x18
	public Action<int> OnContentOriginChangeEvent; // 0x20
	public Action<int> OnFillDirectionChangeEvent; // 0x28
	public Action<Vector2> OnCellSizeChangeEvent; // 0x30
	public Action<Vector2> OnSpaceChangeEvent; // 0x38
	public Action<int> OnConstraintChangeEvent; // 0x40
	public Action<int> OnConstraintCountChangeEvent; // 0x48
	public Action<Vector2> OnOffsetUpDownChangeEvent; // 0x50
	public Action<Vector2> OnOffsetLeftRightChangeEvent; // 0x58
	[CompilerGenerated]
	private int <LayoutType>k__BackingField; // 0x60
	[CompilerGenerated]
	private int <ContentOrigin>k__BackingField; // 0x64
	[CompilerGenerated]
	private int <FillDirection>k__BackingField; // 0x68
	[CompilerGenerated]
	private Vector2 <CellSize>k__BackingField; // 0x6C
	[CompilerGenerated]
	private Vector2 <Space>k__BackingField; // 0x74
	[CompilerGenerated]
	private int <Constraint>k__BackingField; // 0x7C
	[CompilerGenerated]
	private int <ConstraintCount>k__BackingField; // 0x80
	[CompilerGenerated]
	private Vector2 <OffsetUpDown>k__BackingField; // 0x84
	[CompilerGenerated]
	private Vector2 <OffsetLeftRight>k__BackingField; // 0x8C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x98

	// Properties
	public int LayoutType { get; set; }
	public int ContentOrigin { get; set; }
	public int FillDirection { get; set; }
	public Vector2 CellSize { get; set; }
	public Vector2 Space { get; set; }
	public int Constraint { get; set; }
	public int ConstraintCount { get; set; }
	public Vector2 OffsetUpDown { get; set; }
	public Vector2 OffsetLeftRight { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x712D1C4 Offset: 0x712D1C4 VA: 0x712D1C4
	public int get_LayoutType() { }

	[CompilerGenerated]
	// RVA: 0x712D1CC Offset: 0x712D1CC VA: 0x712D1CC
	private void set_LayoutType(int value) { }

	[CompilerGenerated]
	// RVA: 0x712D1D4 Offset: 0x712D1D4 VA: 0x712D1D4
	public int get_ContentOrigin() { }

	[CompilerGenerated]
	// RVA: 0x712D1DC Offset: 0x712D1DC VA: 0x712D1DC
	private void set_ContentOrigin(int value) { }

	[CompilerGenerated]
	// RVA: 0x712D1E4 Offset: 0x712D1E4 VA: 0x712D1E4
	public int get_FillDirection() { }

	[CompilerGenerated]
	// RVA: 0x712D1EC Offset: 0x712D1EC VA: 0x712D1EC
	private void set_FillDirection(int value) { }

	[CompilerGenerated]
	// RVA: 0x712D1F4 Offset: 0x712D1F4 VA: 0x712D1F4
	public Vector2 get_CellSize() { }

	[CompilerGenerated]
	// RVA: 0x712D1FC Offset: 0x712D1FC VA: 0x712D1FC
	private void set_CellSize(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x712D204 Offset: 0x712D204 VA: 0x712D204
	public Vector2 get_Space() { }

	[CompilerGenerated]
	// RVA: 0x712D20C Offset: 0x712D20C VA: 0x712D20C
	private void set_Space(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x712D214 Offset: 0x712D214 VA: 0x712D214
	public int get_Constraint() { }

	[CompilerGenerated]
	// RVA: 0x712D21C Offset: 0x712D21C VA: 0x712D21C
	private void set_Constraint(int value) { }

	[CompilerGenerated]
	// RVA: 0x712D224 Offset: 0x712D224 VA: 0x712D224
	public int get_ConstraintCount() { }

	[CompilerGenerated]
	// RVA: 0x712D22C Offset: 0x712D22C VA: 0x712D22C
	private void set_ConstraintCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x712D234 Offset: 0x712D234 VA: 0x712D234
	public Vector2 get_OffsetUpDown() { }

	[CompilerGenerated]
	// RVA: 0x712D23C Offset: 0x712D23C VA: 0x712D23C
	private void set_OffsetUpDown(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x712D244 Offset: 0x712D244 VA: 0x712D244
	public Vector2 get_OffsetLeftRight() { }

	[CompilerGenerated]
	// RVA: 0x712D24C Offset: 0x712D24C VA: 0x712D24C
	private void set_OffsetLeftRight(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x712D254 Offset: 0x712D254 VA: 0x712D254
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x712D25C Offset: 0x712D25C VA: 0x712D25C
	private void set_UGCEntityID(string value) { }

	// RVA: 0x712D264 Offset: 0x712D264 VA: 0x712D264
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x712D4F0 Offset: 0x712D4F0 VA: 0x712D4F0
	public void OnDestroy() { }

	// RVA: 0x712D668 Offset: 0x712D668 VA: 0x712D668
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
