// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCHudLayoutRepItem // TypeDefIndex: 14009
{

	// Fields
	public const int PROP_ID_ALPHA = -294000;
	public const int PROP_ID_LAYOUTTYPE = -294001;
	public const int PROP_ID_CONTENTORIGIN = -294002;
	public const int PROP_ID_FILLDIRECTION = -294003;
	public const int PROP_ID_CELLSIZE = -294004;
	public const int PROP_ID_SPACE = -294005;
	public const int PROP_ID_CONSTRAINT = -294006;
	public const int PROP_ID_CONSTRAINTCOUNT = -294007;
	public const int PROP_ID_OFFSETUPDOWN = -294008;
	public const int PROP_ID_OFFSETLEFTRIGHT = -294009;
	public const int PROP_ID_SORTTYPE = -294010;
	public const int PROP_ID_IGNOREINACTIVE = -294011;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnAlphaChangeEvent; // 0x18
	public Action<int> OnLayoutTypeChangeEvent; // 0x20
	public Action<int> OnContentOriginChangeEvent; // 0x28
	public Action<int> OnFillDirectionChangeEvent; // 0x30
	public Action<Vector2> OnCellSizeChangeEvent; // 0x38
	public Action<Vector2> OnSpaceChangeEvent; // 0x40
	public Action<int> OnConstraintChangeEvent; // 0x48
	public Action<int> OnConstraintCountChangeEvent; // 0x50
	public Action<Vector2> OnOffsetUpDownChangeEvent; // 0x58
	public Action<Vector2> OnOffsetLeftRightChangeEvent; // 0x60
	public Action<int> OnSortTypeChangeEvent; // 0x68
	public Action<bool> OnIgnoreInactiveChangeEvent; // 0x70
	[CompilerGenerated]
	private float <Alpha>k__BackingField; // 0x78
	[CompilerGenerated]
	private int <LayoutType>k__BackingField; // 0x7C
	[CompilerGenerated]
	private int <ContentOrigin>k__BackingField; // 0x80
	[CompilerGenerated]
	private int <FillDirection>k__BackingField; // 0x84
	[CompilerGenerated]
	private Vector2 <CellSize>k__BackingField; // 0x88
	[CompilerGenerated]
	private Vector2 <Space>k__BackingField; // 0x90
	[CompilerGenerated]
	private int <Constraint>k__BackingField; // 0x98
	[CompilerGenerated]
	private int <ConstraintCount>k__BackingField; // 0x9C
	[CompilerGenerated]
	private Vector2 <OffsetUpDown>k__BackingField; // 0xA0
	[CompilerGenerated]
	private Vector2 <OffsetLeftRight>k__BackingField; // 0xA8
	[CompilerGenerated]
	private int <SortType>k__BackingField; // 0xB0
	[CompilerGenerated]
	private bool <IgnoreInactive>k__BackingField; // 0xB4
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0xB8

	// Properties
	public float Alpha { get; set; }
	public int LayoutType { get; set; }
	public int ContentOrigin { get; set; }
	public int FillDirection { get; set; }
	public Vector2 CellSize { get; set; }
	public Vector2 Space { get; set; }
	public int Constraint { get; set; }
	public int ConstraintCount { get; set; }
	public Vector2 OffsetUpDown { get; set; }
	public Vector2 OffsetLeftRight { get; set; }
	public int SortType { get; set; }
	public bool IgnoreInactive { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x713057C Offset: 0x713057C VA: 0x713057C
	public float get_Alpha() { }

	[CompilerGenerated]
	// RVA: 0x7130584 Offset: 0x7130584 VA: 0x7130584
	private void set_Alpha(float value) { }

	[CompilerGenerated]
	// RVA: 0x713058C Offset: 0x713058C VA: 0x713058C
	public int get_LayoutType() { }

	[CompilerGenerated]
	// RVA: 0x7130594 Offset: 0x7130594 VA: 0x7130594
	private void set_LayoutType(int value) { }

	[CompilerGenerated]
	// RVA: 0x713059C Offset: 0x713059C VA: 0x713059C
	public int get_ContentOrigin() { }

	[CompilerGenerated]
	// RVA: 0x71305A4 Offset: 0x71305A4 VA: 0x71305A4
	private void set_ContentOrigin(int value) { }

	[CompilerGenerated]
	// RVA: 0x71305AC Offset: 0x71305AC VA: 0x71305AC
	public int get_FillDirection() { }

	[CompilerGenerated]
	// RVA: 0x71305B4 Offset: 0x71305B4 VA: 0x71305B4
	private void set_FillDirection(int value) { }

	[CompilerGenerated]
	// RVA: 0x71305BC Offset: 0x71305BC VA: 0x71305BC
	public Vector2 get_CellSize() { }

	[CompilerGenerated]
	// RVA: 0x71305C4 Offset: 0x71305C4 VA: 0x71305C4
	private void set_CellSize(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x71305CC Offset: 0x71305CC VA: 0x71305CC
	public Vector2 get_Space() { }

	[CompilerGenerated]
	// RVA: 0x71305D4 Offset: 0x71305D4 VA: 0x71305D4
	private void set_Space(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x71305DC Offset: 0x71305DC VA: 0x71305DC
	public int get_Constraint() { }

	[CompilerGenerated]
	// RVA: 0x71305E4 Offset: 0x71305E4 VA: 0x71305E4
	private void set_Constraint(int value) { }

	[CompilerGenerated]
	// RVA: 0x71305EC Offset: 0x71305EC VA: 0x71305EC
	public int get_ConstraintCount() { }

	[CompilerGenerated]
	// RVA: 0x71305F4 Offset: 0x71305F4 VA: 0x71305F4
	private void set_ConstraintCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x71305FC Offset: 0x71305FC VA: 0x71305FC
	public Vector2 get_OffsetUpDown() { }

	[CompilerGenerated]
	// RVA: 0x7130604 Offset: 0x7130604 VA: 0x7130604
	private void set_OffsetUpDown(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x713060C Offset: 0x713060C VA: 0x713060C
	public Vector2 get_OffsetLeftRight() { }

	[CompilerGenerated]
	// RVA: 0x7130614 Offset: 0x7130614 VA: 0x7130614
	private void set_OffsetLeftRight(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x713061C Offset: 0x713061C VA: 0x713061C
	public int get_SortType() { }

	[CompilerGenerated]
	// RVA: 0x7130624 Offset: 0x7130624 VA: 0x7130624
	private void set_SortType(int value) { }

	[CompilerGenerated]
	// RVA: 0x713062C Offset: 0x713062C VA: 0x713062C
	public bool get_IgnoreInactive() { }

	[CompilerGenerated]
	// RVA: 0x7130634 Offset: 0x7130634 VA: 0x7130634
	private void set_IgnoreInactive(bool value) { }

	[CompilerGenerated]
	// RVA: 0x713063C Offset: 0x713063C VA: 0x713063C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7130644 Offset: 0x7130644 VA: 0x7130644
	private void set_UGCEntityID(string value) { }

	// RVA: 0x713064C Offset: 0x713064C VA: 0x713064C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x7130944 Offset: 0x7130944 VA: 0x7130944
	public void OnDestroy() { }

	// RVA: 0x7130AEC Offset: 0x7130AEC VA: 0x7130AEC
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
