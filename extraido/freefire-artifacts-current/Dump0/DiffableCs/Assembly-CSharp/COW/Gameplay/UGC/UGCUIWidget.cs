// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
[RequireComponent]
public abstract class UGCUIWidget : UGCUIBehaviour // TypeDefIndex: 33558
{

	// Fields
	[SerializeField]
	protected Vector2 m_AnchorMin; // 0x88
	[SerializeField]
	protected Vector2 m_AnchorMax; // 0x90
	[SerializeField]
	protected Vector2 m_SizeDelta; // 0x98
	protected static readonly Vector2 Vec2Half; // 0x0
	protected static readonly Vector2 Vec2One; // 0x8
	protected UGCUIWidget.AnchorType m_Anchor; // 0xA0
	protected Vector2 m_AnchorOffset; // 0xA4
	[SerializeField]
	protected Vector2 m_AnchorPosition; // 0xAC
	protected UIWidget m_Widget; // 0xB8
	private Vector2 m_Pivot; // 0xC0
	protected int m_Width; // 0xC8
	protected int m_Height; // 0xCC
	public Action beforeAnchorChanged; // 0xD0
	public Action beforeSizeChanged; // 0xD8
	public Action beforePositionChanged; // 0xE0
	public Action beforeRotationChanged; // 0xE8
	private bool m_IsDirty; // 0xF0

	// Properties
	public bool IsDirty { get; set; }
	public UIWidget Widget { get; }
	public Vector2 AnchorMin { get; set; }
	public Vector2 AnchorMax { get; set; }
	public Vector2 SizeDelta { get; set; }
	public string Name { get; set; }
	public int Width { get; set; }
	public int Height { get; set; }
	public Vector3 Position { get; set; }
	public Vector3 LocalPosition { get; set; }
	public int Depth { get; }
	public Vector2 Size { get; set; }
	public Vector2 Pivot { get; set; }
	public Vector3 WorldCenter { get; }
	public Rect Rect { get; }
	public UGCUIWidget.AnchorType Anchor { get; set; }
	public Vector2 AnchorPosition { get; set; }
	public Quaternion Rotation { get; set; }

	// Methods

	// RVA: 0x59C2650 Offset: 0x59C2650 VA: 0x59C2650
	public bool get_IsDirty() { }

	// RVA: 0x59C26B0 Offset: 0x59C26B0 VA: 0x59C26B0
	public void set_IsDirty(bool value) { }

	// RVA: 0x59C2718 Offset: 0x59C2718 VA: 0x59C2718
	public UIWidget get_Widget() { }

	// RVA: 0x59C2834 Offset: 0x59C2834 VA: 0x59C2834
	public Vector2 get_AnchorMin() { }

	// RVA: 0x59C2898 Offset: 0x59C2898 VA: 0x59C2898
	public void set_AnchorMin(Vector2 value) { }

	// RVA: 0x59C2994 Offset: 0x59C2994 VA: 0x59C2994
	public Vector2 get_AnchorMax() { }

	// RVA: 0x59C29F8 Offset: 0x59C29F8 VA: 0x59C29F8
	public void set_AnchorMax(Vector2 value) { }

	// RVA: 0x59C2AF4 Offset: 0x59C2AF4 VA: 0x59C2AF4
	public Vector2 get_SizeDelta() { }

	// RVA: 0x59C2B58 Offset: 0x59C2B58 VA: 0x59C2B58
	public void set_SizeDelta(Vector2 value) { }

	// RVA: 0x59C2C50 Offset: 0x59C2C50 VA: 0x59C2C50
	public string get_Name() { }

	// RVA: 0x59C2CB4 Offset: 0x59C2CB4 VA: 0x59C2CB4
	public void set_Name(string value) { }

	// RVA: 0x59C2D68 Offset: 0x59C2D68 VA: 0x59C2D68
	public int get_Width() { }

	// RVA: 0x59C2DC0 Offset: 0x59C2DC0 VA: 0x59C2DC0
	public void set_Width(int value) { }

	// RVA: 0x59C3250 Offset: 0x59C3250 VA: 0x59C3250
	public int get_Height() { }

	// RVA: 0x59C32A8 Offset: 0x59C32A8 VA: 0x59C32A8
	public void set_Height(int value) { }

	// RVA: 0x59C34E4 Offset: 0x59C34E4 VA: 0x59C34E4
	public Vector3 get_Position() { }

	// RVA: 0x59C3554 Offset: 0x59C3554 VA: 0x59C3554
	public void set_Position(Vector3 value) { }

	// RVA: 0x59C3B28 Offset: 0x59C3B28 VA: 0x59C3B28
	public Vector3 get_LocalPosition() { }

	// RVA: 0x59C3EB4 Offset: 0x59C3EB4 VA: 0x59C3EB4
	public void set_LocalPosition(Vector3 value) { }

	// RVA: 0x59C41E0 Offset: 0x59C41E0 VA: 0x59C41E0
	public int get_Depth() { }

	// RVA: 0x59C424C Offset: 0x59C424C VA: 0x59C424C
	public Vector2 get_Size() { }

	// RVA: 0x59C42B0 Offset: 0x59C42B0 VA: 0x59C42B0
	public void set_Size(Vector2 value) { }

	// RVA: 0x59C3664 Offset: 0x59C3664 VA: 0x59C3664
	public Vector2 get_Pivot() { }

	// RVA: 0x59C466C Offset: 0x59C466C VA: 0x59C466C
	public void set_Pivot(Vector2 value) { }

	// RVA: 0x59C4714 Offset: 0x59C4714 VA: 0x59C4714
	public Vector3 get_WorldCenter() { }

	// RVA: 0x59C4780 Offset: 0x59C4780 VA: 0x59C4780
	public Rect get_Rect() { }

	// RVA: 0x59C488C Offset: 0x59C488C VA: 0x59C488C
	public UGCUIWidget.AnchorType get_Anchor() { }

	// RVA: 0x59C48EC Offset: 0x59C48EC VA: 0x59C48EC
	public void set_Anchor(UGCUIWidget.AnchorType value) { }

	// RVA: 0x59C3C28 Offset: 0x59C3C28 VA: 0x59C3C28
	public Vector2 get_AnchorPosition() { }

	// RVA: 0x59C3A10 Offset: 0x59C3A10 VA: 0x59C3A10
	public void set_AnchorPosition(Vector2 value) { }

	// RVA: 0x59C4E7C Offset: 0x59C4E7C VA: 0x59C4E7C
	public Quaternion get_Rotation() { }

	// RVA: 0x59C4EEC Offset: 0x59C4EEC VA: 0x59C4EEC
	public void set_Rotation(Quaternion value) { }

	// RVA: 0x59C4FD8 Offset: 0x59C4FD8 VA: 0x59C4FD8 Slot: 17
	public override Vector2 GetParentSize() { }

	// RVA: 0x59C52F4 Offset: 0x59C52F4 VA: 0x59C52F4
	public Vector2 GetParentPivot() { }

	// RVA: 0x59C36C8 Offset: 0x59C36C8 VA: 0x59C36C8
	public Vector2 GetAnchorPosition(Vector2 pivot) { }

	// RVA: 0x59C4B24 Offset: 0x59C4B24 VA: 0x59C4B24
	public void SetAnchorPosition(Vector2 pivot, Vector2 newAnchorPosition) { }

	// RVA: 0x59C3C8C Offset: 0x59C3C8C VA: 0x59C3C8C
	public Vector3 GetLocalPostion(Vector2 pivot, Vector2 newAnchorPosition) { }

	// RVA: 0x59C55EC Offset: 0x59C55EC VA: 0x59C55EC Slot: 12
	public override void UpdateUGCUISizeByAnchorBox() { }

	// RVA: 0x59C5B94 Offset: 0x59C5B94 VA: 0x59C5B94 Slot: 13
	public override void UpdateUGCUIAnchors() { }

	// RVA: 0x59C5CF0 Offset: 0x59C5CF0 VA: 0x59C5CF0 Slot: 25
	public virtual void MarkAnchorChanged() { }

	// RVA: 0x59C5DE4 Offset: 0x59C5DE4 VA: 0x59C5DE4 Slot: 26
	public virtual void MarkNameChanged() { }

	// RVA: 0x59C5E60 Offset: 0x59C5E60 VA: 0x59C5E60 Slot: 27
	public virtual void MarkRotationChanged() { }

	// RVA: 0x59C2FFC Offset: 0x59C2FFC VA: 0x59C2FFC
	private void AdaptSizeChanged(Vector2 lastSize) { }

	// RVA: 0x59C5FB4 Offset: 0x59C5FB4 VA: 0x59C5FB4 Slot: 14
	public override void CalculateSizeDelta() { }

	// RVA: 0x59C6154 Offset: 0x59C6154 VA: 0x59C6154 Slot: 28
	public virtual void MarkSizeChanged() { }

	// RVA: 0x59C3FB4 Offset: 0x59C3FB4 VA: 0x59C3FB4
	private void AdaptPositionChanged(Vector3 newLocalPosition) { }

	// RVA: 0x59C64E0 Offset: 0x59C64E0 VA: 0x59C64E0 Slot: 29
	public virtual void MarkPositionChanged() { }

	// RVA: 0x59C6668 Offset: 0x59C6668 VA: 0x59C6668 Slot: 7
	public override void OnInternalInit() { }

	// RVA: 0x59C6734 Offset: 0x59C6734 VA: 0x59C6734 Slot: 8
	protected override void OnInternalDestroy() { }

	// RVA: 0x59C6818 Offset: 0x59C6818 VA: 0x59C6818 Slot: 11
	protected override void OnParentChanged(Transform parent) { }

	// RVA: 0x59C62DC Offset: 0x59C62DC VA: 0x59C62DC
	protected void ForEachChildren(Func<UGCUIBehaviour, bool> callback) { }

	// RVA: 0x59C691C Offset: 0x59C691C VA: 0x59C691C Slot: 5
	public override void SetParent(Transform parent, bool worldPositionStays = true) { }

	// RVA: 0x59C6CA4 Offset: 0x59C6CA4 VA: 0x59C6CA4 Slot: 18
	public override void SetParentHasChanged() { }

	// RVA: 0x59C6DA4 Offset: 0x59C6DA4 VA: 0x59C6DA4 Slot: 30
	public virtual UGCHudWidgetType GetHudWidgetType() { }

	// RVA: 0x59C6E00 Offset: 0x59C6E00 VA: 0x59C6E00 Slot: 31
	public virtual void RefreshGrid() { }

	// RVA: 0x59C6E5C Offset: 0x59C6E5C VA: 0x59C6E5C Slot: 32
	public virtual void RefreshSprite() { }

	// RVA: 0x59C6EB8 Offset: 0x59C6EB8 VA: 0x59C6EB8 Slot: 21
	public override Vector3 GetActualPosition(UIHUDUGC_CustomHudController hud) { }

	// RVA: 0x59C71B0 Offset: 0x59C71B0 VA: 0x59C71B0 Slot: 22
	public override bool SetActualPosition(UIHUDUGC_CustomHudController hud, Vector3 ap) { }

	// RVA: 0x59C79B8 Offset: 0x59C79B8 VA: 0x59C79B8 Slot: 23
	public override void GetAnchorPositionByActualPosition(UIHUDUGC_CustomHudController hud, Vector3 s, Vector3 d, ref Vector3 src, ref Vector3 dst) { }

	// RVA: 0x59C74B0 Offset: 0x59C74B0 VA: 0x59C74B0
	public Vector2 CalculateAnchorPosition(Transform root, Transform parent, Vector3 actualPosition) { }

	// RVA: 0x59C7CD4 Offset: 0x59C7CD4 VA: 0x59C7CD4 Slot: 24
	public override Vector2 GetSizeDeltaBySize(Vector2 size) { }

	// RVA: 0x59C7E34 Offset: 0x59C7E34 VA: 0x59C7E34
	protected void .ctor() { }

	// RVA: 0x59C7EC0 Offset: 0x59C7EC0 VA: 0x59C7EC0
	private static void .cctor() { }

	// RVA: 0x59C7F20 Offset: 0x59C7F20 VA: 0x59C7F20
	public void <>iFixBaseProxy_OnInternalInit() { }

	// RVA: 0x59C7F28 Offset: 0x59C7F28 VA: 0x59C7F28
	public Vector2 <>iFixBaseProxy_GetParentSize() { }

	// RVA: 0x59C7F30 Offset: 0x59C7F30 VA: 0x59C7F30
	public void <>iFixBaseProxy_UpdateUGCUISizeByAnchorBox() { }

	// RVA: 0x59C7F38 Offset: 0x59C7F38 VA: 0x59C7F38
	public void <>iFixBaseProxy_UpdateUGCUIAnchors() { }

	// RVA: 0x59C7F40 Offset: 0x59C7F40 VA: 0x59C7F40
	public void <>iFixBaseProxy_CalculateSizeDelta() { }

	// RVA: 0x59C7F48 Offset: 0x59C7F48 VA: 0x59C7F48
	public void <>iFixBaseProxy_OnInternalDestroy() { }

	// RVA: 0x59C7F50 Offset: 0x59C7F50 VA: 0x59C7F50
	public void <>iFixBaseProxy_OnParentChanged(Transform P0) { }

	// RVA: 0x59C7F58 Offset: 0x59C7F58 VA: 0x59C7F58
	public void <>iFixBaseProxy_SetParent(Transform P0, bool P1) { }

	// RVA: 0x59C7F60 Offset: 0x59C7F60 VA: 0x59C7F60
	public void <>iFixBaseProxy_SetParentHasChanged() { }

	// RVA: 0x59C7F68 Offset: 0x59C7F68 VA: 0x59C7F68
	public Vector3 <>iFixBaseProxy_GetActualPosition(UIHUDUGC_CustomHudController P0) { }

	// RVA: 0x59C7F70 Offset: 0x59C7F70 VA: 0x59C7F70
	public bool <>iFixBaseProxy_SetActualPosition(UIHUDUGC_CustomHudController P0, Vector3 P1) { }

	// RVA: 0x59C7F78 Offset: 0x59C7F78 VA: 0x59C7F78
	public void <>iFixBaseProxy_GetAnchorPositionByActualPosition(UIHUDUGC_CustomHudController P0, Vector3 P1, Vector3 P2, ref Vector3 P3, ref Vector3 P4) { }

	// RVA: 0x59C7F80 Offset: 0x59C7F80 VA: 0x59C7F80
	public Vector2 <>iFixBaseProxy_GetSizeDeltaBySize(Vector2 P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum AnchorType // TypeDefIndex: 33556
{

	// Fields
	public int value__; // 0x0
	public const UGCUIWidget.AnchorType TopLeft = 0;
	public const UGCUIWidget.AnchorType Top = 1;
	public const UGCUIWidget.AnchorType TopRight = 2;
	public const UGCUIWidget.AnchorType Left = 3;
	public const UGCUIWidget.AnchorType Center = 4;
	public const UGCUIWidget.AnchorType Right = 5;
	public const UGCUIWidget.AnchorType BottomLeft = 6;
	public const UGCUIWidget.AnchorType Bottom = 7;
	public const UGCUIWidget.AnchorType BottomRight = 8;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 33557
{

	// Fields
	public static readonly UGCUIWidget.<>c <>9; // 0x0
	public static Func<UGCUIBehaviour, bool> <>9__80_0; // 0x8
	public static Func<UGCUIBehaviour, bool> <>9__82_0; // 0x10

	// Methods

	// RVA: 0x59C7F88 Offset: 0x59C7F88 VA: 0x59C7F88
	private static void .cctor() { }

	// RVA: 0x59C7FEC Offset: 0x59C7FEC VA: 0x59C7FEC
	public void .ctor() { }

	// RVA: 0x59C7FF4 Offset: 0x59C7FF4 VA: 0x59C7FF4
	internal bool <MarkSizeChanged>b__80_0(UGCUIBehaviour child) { }

	// RVA: 0x59C8034 Offset: 0x59C8034 VA: 0x59C8034
	internal bool <MarkPositionChanged>b__82_0(UGCUIBehaviour child) { }
}
