// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCHudScrollViewRepItem // TypeDefIndex: 14012
{

	// Fields
	public const int PROP_ID_CONTENTORIGIN = -267000;
	public const int PROP_ID_SCROLLDIRECTION = -267001;
	public const int PROP_ID_CUSTOMXY = -267002;
	public const int PROP_ID_DRAGEFFECT = -267003;
	public const int PROP_ID_SCROLLWHEELFACTOR = -267004;
	public const int PROP_ID_MOMENTUMAMOUNT = -267005;
	public const int PROP_ID_RESTRICTWITHINPANEL = -267006;
	public const int PROP_ID_SMOOTHDRAGSTART = -267007;
	public const int PROP_ID_CANCELDRAGIFFITS = -267008;
	public const int PROP_ID_VERTICALBAR = -267009;
	public const int PROP_ID_HORIZONTALBAR = -267010;
	public const int PROP_ID_SHOWPOSITION = -267011;
	public const int PROP_ID_DISABLECOLLIDER = -267012;
	public const int PROP_ID_VERTICALSCROLLAMOUNT = -267013;
	public const int PROP_ID_HORIZONTALSCROLLAMOUNT = -267014;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<int> OnContentOriginChangeEvent; // 0x18
	public Action<int> OnScrollDirectionChangeEvent; // 0x20
	public Action<Vector2> OnCustomXYChangeEvent; // 0x28
	public Action<int> OnDragEffectChangeEvent; // 0x30
	public Action<float> OnScrollWheelFactorChangeEvent; // 0x38
	public Action<float> OnMomentumAmountChangeEvent; // 0x40
	public Action<bool> OnRestrictWithinPanelChangeEvent; // 0x48
	public Action<bool> OnSmoothDragStartChangeEvent; // 0x50
	public Action<bool> OnCancelDragIfFitsChangeEvent; // 0x58
	public Action<int> OnVerticalBarChangeEvent; // 0x60
	public Action<int> OnHorizontalBarChangeEvent; // 0x68
	public Action<Vector2> OnShowPositionChangeEvent; // 0x70
	public Action<bool> OnDisableColliderChangeEvent; // 0x78
	public Action<float> OnVerticalScrollAmountChangeEvent; // 0x80
	public Action<float> OnHorizontalScrollAmountChangeEvent; // 0x88
	[CompilerGenerated]
	private int <ContentOrigin>k__BackingField; // 0x90
	[CompilerGenerated]
	private int <ScrollDirection>k__BackingField; // 0x94
	[CompilerGenerated]
	private Vector2 <CustomXY>k__BackingField; // 0x98
	[CompilerGenerated]
	private int <DragEffect>k__BackingField; // 0xA0
	[CompilerGenerated]
	private float <ScrollWheelFactor>k__BackingField; // 0xA4
	[CompilerGenerated]
	private float <MomentumAmount>k__BackingField; // 0xA8
	[CompilerGenerated]
	private bool <RestrictWithinPanel>k__BackingField; // 0xAC
	[CompilerGenerated]
	private bool <SmoothDragStart>k__BackingField; // 0xAD
	[CompilerGenerated]
	private bool <CancelDragIfFits>k__BackingField; // 0xAE
	[CompilerGenerated]
	private int <VerticalBar>k__BackingField; // 0xB0
	[CompilerGenerated]
	private int <HorizontalBar>k__BackingField; // 0xB4
	[CompilerGenerated]
	private Vector2 <ShowPosition>k__BackingField; // 0xB8
	[CompilerGenerated]
	private bool <DisableCollider>k__BackingField; // 0xC0
	[CompilerGenerated]
	private float <VerticalScrollAmount>k__BackingField; // 0xC4
	[CompilerGenerated]
	private float <HorizontalScrollAmount>k__BackingField; // 0xC8
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0xD0

	// Properties
	public int ContentOrigin { get; set; }
	public int ScrollDirection { get; set; }
	public Vector2 CustomXY { get; set; }
	public int DragEffect { get; set; }
	public float ScrollWheelFactor { get; set; }
	public float MomentumAmount { get; set; }
	public bool RestrictWithinPanel { get; set; }
	public bool SmoothDragStart { get; set; }
	public bool CancelDragIfFits { get; set; }
	public int VerticalBar { get; set; }
	public int HorizontalBar { get; set; }
	public Vector2 ShowPosition { get; set; }
	public bool DisableCollider { get; set; }
	public float VerticalScrollAmount { get; set; }
	public float HorizontalScrollAmount { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x724A45C Offset: 0x724A45C VA: 0x724A45C
	public int get_ContentOrigin() { }

	[CompilerGenerated]
	// RVA: 0x724A464 Offset: 0x724A464 VA: 0x724A464
	private void set_ContentOrigin(int value) { }

	[CompilerGenerated]
	// RVA: 0x724A46C Offset: 0x724A46C VA: 0x724A46C
	public int get_ScrollDirection() { }

	[CompilerGenerated]
	// RVA: 0x724A474 Offset: 0x724A474 VA: 0x724A474
	private void set_ScrollDirection(int value) { }

	[CompilerGenerated]
	// RVA: 0x724A47C Offset: 0x724A47C VA: 0x724A47C
	public Vector2 get_CustomXY() { }

	[CompilerGenerated]
	// RVA: 0x724A484 Offset: 0x724A484 VA: 0x724A484
	private void set_CustomXY(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x724A48C Offset: 0x724A48C VA: 0x724A48C
	public int get_DragEffect() { }

	[CompilerGenerated]
	// RVA: 0x724A494 Offset: 0x724A494 VA: 0x724A494
	private void set_DragEffect(int value) { }

	[CompilerGenerated]
	// RVA: 0x724A49C Offset: 0x724A49C VA: 0x724A49C
	public float get_ScrollWheelFactor() { }

	[CompilerGenerated]
	// RVA: 0x724A4A4 Offset: 0x724A4A4 VA: 0x724A4A4
	private void set_ScrollWheelFactor(float value) { }

	[CompilerGenerated]
	// RVA: 0x724A4AC Offset: 0x724A4AC VA: 0x724A4AC
	public float get_MomentumAmount() { }

	[CompilerGenerated]
	// RVA: 0x724A4B4 Offset: 0x724A4B4 VA: 0x724A4B4
	private void set_MomentumAmount(float value) { }

	[CompilerGenerated]
	// RVA: 0x724A4BC Offset: 0x724A4BC VA: 0x724A4BC
	public bool get_RestrictWithinPanel() { }

	[CompilerGenerated]
	// RVA: 0x724A4C4 Offset: 0x724A4C4 VA: 0x724A4C4
	private void set_RestrictWithinPanel(bool value) { }

	[CompilerGenerated]
	// RVA: 0x724A4CC Offset: 0x724A4CC VA: 0x724A4CC
	public bool get_SmoothDragStart() { }

	[CompilerGenerated]
	// RVA: 0x724A4D4 Offset: 0x724A4D4 VA: 0x724A4D4
	private void set_SmoothDragStart(bool value) { }

	[CompilerGenerated]
	// RVA: 0x724A4DC Offset: 0x724A4DC VA: 0x724A4DC
	public bool get_CancelDragIfFits() { }

	[CompilerGenerated]
	// RVA: 0x724A4E4 Offset: 0x724A4E4 VA: 0x724A4E4
	private void set_CancelDragIfFits(bool value) { }

	[CompilerGenerated]
	// RVA: 0x724A4EC Offset: 0x724A4EC VA: 0x724A4EC
	public int get_VerticalBar() { }

	[CompilerGenerated]
	// RVA: 0x724A4F4 Offset: 0x724A4F4 VA: 0x724A4F4
	private void set_VerticalBar(int value) { }

	[CompilerGenerated]
	// RVA: 0x724A4FC Offset: 0x724A4FC VA: 0x724A4FC
	public int get_HorizontalBar() { }

	[CompilerGenerated]
	// RVA: 0x724A504 Offset: 0x724A504 VA: 0x724A504
	private void set_HorizontalBar(int value) { }

	[CompilerGenerated]
	// RVA: 0x724A50C Offset: 0x724A50C VA: 0x724A50C
	public Vector2 get_ShowPosition() { }

	[CompilerGenerated]
	// RVA: 0x724A514 Offset: 0x724A514 VA: 0x724A514
	private void set_ShowPosition(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x724A51C Offset: 0x724A51C VA: 0x724A51C
	public bool get_DisableCollider() { }

	[CompilerGenerated]
	// RVA: 0x724A524 Offset: 0x724A524 VA: 0x724A524
	private void set_DisableCollider(bool value) { }

	[CompilerGenerated]
	// RVA: 0x724A52C Offset: 0x724A52C VA: 0x724A52C
	public float get_VerticalScrollAmount() { }

	[CompilerGenerated]
	// RVA: 0x724A534 Offset: 0x724A534 VA: 0x724A534
	private void set_VerticalScrollAmount(float value) { }

	[CompilerGenerated]
	// RVA: 0x724A53C Offset: 0x724A53C VA: 0x724A53C
	public float get_HorizontalScrollAmount() { }

	[CompilerGenerated]
	// RVA: 0x724A544 Offset: 0x724A544 VA: 0x724A544
	private void set_HorizontalScrollAmount(float value) { }

	[CompilerGenerated]
	// RVA: 0x724A54C Offset: 0x724A54C VA: 0x724A54C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x724A554 Offset: 0x724A554 VA: 0x724A554
	private void set_UGCEntityID(string value) { }

	// RVA: 0x724A55C Offset: 0x724A55C VA: 0x724A55C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x724A8C0 Offset: 0x724A8C0 VA: 0x724A8C0
	public void OnDestroy() { }

	// RVA: 0x724AA98 Offset: 0x724AA98 VA: 0x724AA98
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
