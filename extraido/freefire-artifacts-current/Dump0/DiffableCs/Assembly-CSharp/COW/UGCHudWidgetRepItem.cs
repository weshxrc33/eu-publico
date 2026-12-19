// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCHudWidgetRepItem // TypeDefIndex: 14017
{

	// Fields
	public const int PROP_ID_HUDACTIVESELF = -13000;
	public const int PROP_ID_ANCHORPOSITION = -13001;
	public const int PROP_ID_WIDTH = -13002;
	public const int PROP_ID_HEIGHT = -13003;
	public const int PROP_ID_ANGLE = -13004;
	public const int PROP_ID_HOSTHUDENTITYID = -13005;
	public const int PROP_ID_FILEID = -13006;
	public const int PROP_ID_HOSTHUDENTITY = -13007;
	public const int PROP_ID_ANCHORMIN = -13008;
	public const int PROP_ID_ANCHORMAX = -13009;
	public const int PROP_ID_SIZEDELTA = -13010;
	public const int PROP_ID_PIVOT = -13011;
	public const int PROP_ID_DEPTH = -13012;
	public const int PROP_ID_PARENTWIDGETFILEID = -13013;
	public const int PROP_ID_CHILDINDEX = -13014;
	public const int PROP_ID_PARENTENTITYID = -13015;
	public const int PROP_ID_UNIQUEID = -13016;
	public const int PROP_ID_PRIORITY = -13017;
	public const int PROP_ID_ACTUALPOSITION = -13018;
	public const int PROP_ID_SIZE = -13019;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<bool> OnHudActiveSelfChangeEvent; // 0x18
	public Action<Vector3> OnAnchorPositionChangeEvent; // 0x20
	public Action<float> OnAngleChangeEvent; // 0x28
	public Action<string> OnHostHudEntityIDChangeEvent; // 0x30
	public Action<int> OnFileIDChangeEvent; // 0x38
	public Action<string> OnHostHudEntityChangeEvent; // 0x40
	public Action<Vector2> OnAnchorMinChangeEvent; // 0x48
	public Action<Vector2> OnAnchorMaxChangeEvent; // 0x50
	public Action<Vector2> OnSizeDeltaChangeEvent; // 0x58
	public Action<Vector2> OnPivotChangeEvent; // 0x60
	public Action<int> OnDepthChangeEvent; // 0x68
	public Action<int> OnParentWidgetFileIDChangeEvent; // 0x70
	public Action<int> OnChildIndexChangeEvent; // 0x78
	public Action<string> OnParentEntityIDChangeEvent; // 0x80
	public Action<string> OnUniqueIDChangeEvent; // 0x88
	public Action<int> OnPriorityChangeEvent; // 0x90
	public Action<Vector3> OnActualPositionChangeEvent; // 0x98
	public Action<Vector2> OnSizeChangeEvent; // 0xA0
	[CompilerGenerated]
	private bool <HudActiveSelf>k__BackingField; // 0xA8
	[CompilerGenerated]
	private Vector3 <AnchorPosition>k__BackingField; // 0xAC
	[CompilerGenerated]
	private float <Angle>k__BackingField; // 0xB8
	[CompilerGenerated]
	private string <HostHudEntityID>k__BackingField; // 0xC0
	[CompilerGenerated]
	private int <FileID>k__BackingField; // 0xC8
	[CompilerGenerated]
	private string <HostHudEntity>k__BackingField; // 0xD0
	[CompilerGenerated]
	private Vector2 <AnchorMin>k__BackingField; // 0xD8
	[CompilerGenerated]
	private Vector2 <AnchorMax>k__BackingField; // 0xE0
	[CompilerGenerated]
	private Vector2 <SizeDelta>k__BackingField; // 0xE8
	[CompilerGenerated]
	private Vector2 <Pivot>k__BackingField; // 0xF0
	[CompilerGenerated]
	private int <Depth>k__BackingField; // 0xF8
	[CompilerGenerated]
	private int <ParentWidgetFileID>k__BackingField; // 0xFC
	[CompilerGenerated]
	private int <ChildIndex>k__BackingField; // 0x100
	[CompilerGenerated]
	private string <ParentEntityID>k__BackingField; // 0x108
	[CompilerGenerated]
	private string <UniqueID>k__BackingField; // 0x110
	[CompilerGenerated]
	private int <Priority>k__BackingField; // 0x118
	[CompilerGenerated]
	private Vector3 <ActualPosition>k__BackingField; // 0x11C
	[CompilerGenerated]
	private Vector2 <Size>k__BackingField; // 0x128
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x130

	// Properties
	public bool HudActiveSelf { get; set; }
	public Vector3 AnchorPosition { get; set; }
	public float Angle { get; set; }
	public string HostHudEntityID { get; set; }
	public int FileID { get; set; }
	public string HostHudEntity { get; set; }
	public Vector2 AnchorMin { get; set; }
	public Vector2 AnchorMax { get; set; }
	public Vector2 SizeDelta { get; set; }
	public Vector2 Pivot { get; set; }
	public int Depth { get; set; }
	public int ParentWidgetFileID { get; set; }
	public int ChildIndex { get; set; }
	public string ParentEntityID { get; set; }
	public string UniqueID { get; set; }
	public int Priority { get; set; }
	public Vector3 ActualPosition { get; set; }
	public Vector2 Size { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x724CA00 Offset: 0x724CA00 VA: 0x724CA00
	public bool get_HudActiveSelf() { }

	[CompilerGenerated]
	// RVA: 0x724CA08 Offset: 0x724CA08 VA: 0x724CA08
	private void set_HudActiveSelf(bool value) { }

	[CompilerGenerated]
	// RVA: 0x724CA10 Offset: 0x724CA10 VA: 0x724CA10
	public Vector3 get_AnchorPosition() { }

	[CompilerGenerated]
	// RVA: 0x724CA1C Offset: 0x724CA1C VA: 0x724CA1C
	private void set_AnchorPosition(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x724CA28 Offset: 0x724CA28 VA: 0x724CA28
	public float get_Angle() { }

	[CompilerGenerated]
	// RVA: 0x724CA30 Offset: 0x724CA30 VA: 0x724CA30
	private void set_Angle(float value) { }

	[CompilerGenerated]
	// RVA: 0x724CA38 Offset: 0x724CA38 VA: 0x724CA38
	public string get_HostHudEntityID() { }

	[CompilerGenerated]
	// RVA: 0x724CA40 Offset: 0x724CA40 VA: 0x724CA40
	private void set_HostHudEntityID(string value) { }

	[CompilerGenerated]
	// RVA: 0x724CA48 Offset: 0x724CA48 VA: 0x724CA48
	public int get_FileID() { }

	[CompilerGenerated]
	// RVA: 0x724CA50 Offset: 0x724CA50 VA: 0x724CA50
	private void set_FileID(int value) { }

	[CompilerGenerated]
	// RVA: 0x724CA58 Offset: 0x724CA58 VA: 0x724CA58
	public string get_HostHudEntity() { }

	[CompilerGenerated]
	// RVA: 0x724CA60 Offset: 0x724CA60 VA: 0x724CA60
	private void set_HostHudEntity(string value) { }

	[CompilerGenerated]
	// RVA: 0x724CA68 Offset: 0x724CA68 VA: 0x724CA68
	public Vector2 get_AnchorMin() { }

	[CompilerGenerated]
	// RVA: 0x724CA70 Offset: 0x724CA70 VA: 0x724CA70
	private void set_AnchorMin(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x724CA78 Offset: 0x724CA78 VA: 0x724CA78
	public Vector2 get_AnchorMax() { }

	[CompilerGenerated]
	// RVA: 0x724CA80 Offset: 0x724CA80 VA: 0x724CA80
	private void set_AnchorMax(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x724CA88 Offset: 0x724CA88 VA: 0x724CA88
	public Vector2 get_SizeDelta() { }

	[CompilerGenerated]
	// RVA: 0x724CA90 Offset: 0x724CA90 VA: 0x724CA90
	private void set_SizeDelta(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x724CA98 Offset: 0x724CA98 VA: 0x724CA98
	public Vector2 get_Pivot() { }

	[CompilerGenerated]
	// RVA: 0x724CAA0 Offset: 0x724CAA0 VA: 0x724CAA0
	private void set_Pivot(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x724CAA8 Offset: 0x724CAA8 VA: 0x724CAA8
	public int get_Depth() { }

	[CompilerGenerated]
	// RVA: 0x724CAB0 Offset: 0x724CAB0 VA: 0x724CAB0
	private void set_Depth(int value) { }

	[CompilerGenerated]
	// RVA: 0x724CAB8 Offset: 0x724CAB8 VA: 0x724CAB8
	public int get_ParentWidgetFileID() { }

	[CompilerGenerated]
	// RVA: 0x724CAC0 Offset: 0x724CAC0 VA: 0x724CAC0
	private void set_ParentWidgetFileID(int value) { }

	[CompilerGenerated]
	// RVA: 0x724CAC8 Offset: 0x724CAC8 VA: 0x724CAC8
	public int get_ChildIndex() { }

	[CompilerGenerated]
	// RVA: 0x724CAD0 Offset: 0x724CAD0 VA: 0x724CAD0
	private void set_ChildIndex(int value) { }

	[CompilerGenerated]
	// RVA: 0x724CAD8 Offset: 0x724CAD8 VA: 0x724CAD8
	public string get_ParentEntityID() { }

	[CompilerGenerated]
	// RVA: 0x724CAE0 Offset: 0x724CAE0 VA: 0x724CAE0
	private void set_ParentEntityID(string value) { }

	[CompilerGenerated]
	// RVA: 0x724CAEC Offset: 0x724CAEC VA: 0x724CAEC
	public string get_UniqueID() { }

	[CompilerGenerated]
	// RVA: 0x724CAF4 Offset: 0x724CAF4 VA: 0x724CAF4
	private void set_UniqueID(string value) { }

	[CompilerGenerated]
	// RVA: 0x724CB00 Offset: 0x724CB00 VA: 0x724CB00
	public int get_Priority() { }

	[CompilerGenerated]
	// RVA: 0x724CB08 Offset: 0x724CB08 VA: 0x724CB08
	private void set_Priority(int value) { }

	[CompilerGenerated]
	// RVA: 0x724CB10 Offset: 0x724CB10 VA: 0x724CB10
	public Vector3 get_ActualPosition() { }

	[CompilerGenerated]
	// RVA: 0x724CB20 Offset: 0x724CB20 VA: 0x724CB20
	private void set_ActualPosition(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x724CB30 Offset: 0x724CB30 VA: 0x724CB30
	public Vector2 get_Size() { }

	[CompilerGenerated]
	// RVA: 0x724CB3C Offset: 0x724CB3C VA: 0x724CB3C
	private void set_Size(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x724CB48 Offset: 0x724CB48 VA: 0x724CB48
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x724CB50 Offset: 0x724CB50 VA: 0x724CB50
	private void set_UGCEntityID(string value) { }

	// RVA: 0x724CB5C Offset: 0x724CB5C VA: 0x724CB5C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x724CF64 Offset: 0x724CF64 VA: 0x724CF64
	public void OnDestroy() { }

	// RVA: 0x724D16C Offset: 0x724D16C VA: 0x724D16C
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
