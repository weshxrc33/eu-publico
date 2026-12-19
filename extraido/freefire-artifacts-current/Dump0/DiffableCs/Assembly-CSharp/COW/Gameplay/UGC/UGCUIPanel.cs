// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
[RequireComponent]
public class UGCUIPanel : UGCUIBehaviour // TypeDefIndex: 33603
{

	// Fields
	protected UIPanel m_Panel; // 0x88
	public UISprite m_Bg; // 0x90
	protected bool m_BgFill; // 0x98
	protected float m_BgAlpha; // 0x9C
	protected Color m_BgColor; // 0xA0
	protected Vector2 m_BgSizeDelta; // 0xB0
	protected string m_MaskName; // 0xB8
	protected Vector2 m_Softness; // 0xC0
	protected UIDrawCall.Clipping m_ClipType; // 0xC8
	protected static readonly Vector2 Vec2Half; // 0x0
	protected static readonly Vector2 Vec2One; // 0x8
	private int m_Width; // 0xCC
	private int m_Height; // 0xD0
	private Vector2 m_AnchorPosition; // 0xD4
	private Vector2 m_AnchorMin; // 0xDC
	private Vector2 m_AnchorMax; // 0xE4
	private Vector2 m_SizeDelta; // 0xEC
	private Vector2 m_Pivot; // 0xF4
	public Action beforeAnchorChanged; // 0x100
	public Action beforeSizeChanged; // 0x108
	public Action beforePositionChanged; // 0x110
	public Action beforeRotationChanged; // 0x118

	// Properties
	public UIPanel Panel { get; }
	public UISprite Bg { get; }
	public Vector2 BgSizeDelta { get; set; }
	public bool BgFill { get; set; }
	public float BgAlpha { get; set; }
	public Color BgColor { get; set; }
	public string BgName { get; set; }
	public int ClippingType { get; set; }
	public string MaskName { get; set; }
	public Vector2 Softness { get; set; }
	public Vector2 Size { get; }
	public string Name { get; set; }
	public int Width { get; set; }
	public int Height { get; set; }
	public Vector3 LocalPosition { get; set; }
	public float LocalEulerAngleZ { get; set; }
	public Vector2 Pivot { get; set; }
	public Vector2 AnchorMin { get; set; }
	public Vector2 AnchorMax { get; set; }
	public Vector2 SizeDelta { get; set; }
	public Vector2 AnchorPosition { get; set; }
	public Quaternion Rotation { get; set; }

	// Methods

	// RVA: 0x59E4290 Offset: 0x59E4290 VA: 0x59E4290
	public UIPanel get_Panel() { }

	// RVA: 0x59E52BC Offset: 0x59E52BC VA: 0x59E52BC
	public UISprite get_Bg() { }

	// RVA: 0x59EAEC0 Offset: 0x59EAEC0 VA: 0x59EAEC0
	public Vector2 get_BgSizeDelta() { }

	// RVA: 0x59EAF24 Offset: 0x59EAF24 VA: 0x59EAF24
	public void set_BgSizeDelta(Vector2 value) { }

	// RVA: 0x59EAFA0 Offset: 0x59EAFA0 VA: 0x59EAFA0
	public bool get_BgFill() { }

	// RVA: 0x59EB000 Offset: 0x59EB000 VA: 0x59EB000
	public void set_BgFill(bool value) { }

	// RVA: 0x59EB11C Offset: 0x59EB11C VA: 0x59EB11C
	public float get_BgAlpha() { }

	// RVA: 0x59EB17C Offset: 0x59EB17C VA: 0x59EB17C
	public void set_BgAlpha(float value) { }

	// RVA: 0x59EB24C Offset: 0x59EB24C VA: 0x59EB24C
	public Color get_BgColor() { }

	// RVA: 0x59EB2B4 Offset: 0x59EB2B4 VA: 0x59EB2B4
	public void set_BgColor(Color value) { }

	// RVA: 0x59EB3F8 Offset: 0x59EB3F8 VA: 0x59EB3F8
	public string get_BgName() { }

	// RVA: 0x59EB460 Offset: 0x59EB460 VA: 0x59EB460
	public void set_BgName(string value) { }

	// RVA: 0x59EB578 Offset: 0x59EB578 VA: 0x59EB578
	public int get_ClippingType() { }

	// RVA: 0x59EB5E4 Offset: 0x59EB5E4 VA: 0x59EB5E4
	public void set_ClippingType(int value) { }

	// RVA: 0x59EB710 Offset: 0x59EB710 VA: 0x59EB710
	public string get_MaskName() { }

	// RVA: 0x59EB770 Offset: 0x59EB770 VA: 0x59EB770
	public void set_MaskName(string value) { }

	// RVA: 0x59EB8C8 Offset: 0x59EB8C8 VA: 0x59EB8C8
	public Vector2 get_Softness() { }

	// RVA: 0x59EB92C Offset: 0x59EB92C VA: 0x59EB92C
	public void set_Softness(Vector2 value) { }

	// RVA: 0x59E58C0 Offset: 0x59E58C0 VA: 0x59E58C0 Slot: 25
	public virtual UGCHudWidgetType GetHudWidgetType() { }

	// RVA: 0x59E4B98 Offset: 0x59E4B98 VA: 0x59E4B98 Slot: 9
	protected override void OnInternalEnable() { }

	// RVA: 0x59EB9DC Offset: 0x59EB9DC VA: 0x59EB9DC
	public Vector2 get_Size() { }

	// RVA: 0x59EBA40 Offset: 0x59EBA40 VA: 0x59EBA40
	public string get_Name() { }

	// RVA: 0x59EBAA4 Offset: 0x59EBAA4 VA: 0x59EBAA4
	public void set_Name(string value) { }

	// RVA: 0x59E0030 Offset: 0x59E0030 VA: 0x59E0030
	public int get_Width() { }

	// RVA: 0x59E00F0 Offset: 0x59E00F0 VA: 0x59E00F0
	public void set_Width(int value) { }

	// RVA: 0x59E0090 Offset: 0x59E0090 VA: 0x59E0090
	public int get_Height() { }

	// RVA: 0x59E068C Offset: 0x59E068C VA: 0x59E068C
	public void set_Height(int value) { }

	// RVA: 0x59EBB58 Offset: 0x59EBB58 VA: 0x59EBB58
	public Vector3 get_LocalPosition() { }

	// RVA: 0x59E0C28 Offset: 0x59E0C28 VA: 0x59E0C28
	public void set_LocalPosition(Vector3 value) { }

	// RVA: 0x59EC5EC Offset: 0x59EC5EC VA: 0x59EC5EC
	public float get_LocalEulerAngleZ() { }

	// RVA: 0x59EC664 Offset: 0x59EC664 VA: 0x59EC664
	public void set_LocalEulerAngleZ(float value) { }

	// RVA: 0x59EBC58 Offset: 0x59EBC58 VA: 0x59EBC58
	public Vector2 get_Pivot() { }

	// RVA: 0x59EC754 Offset: 0x59EC754 VA: 0x59EC754
	public void set_Pivot(Vector2 value) { }

	// RVA: 0x59EC7FC Offset: 0x59EC7FC VA: 0x59EC7FC
	public Vector2 get_AnchorMin() { }

	// RVA: 0x59EC860 Offset: 0x59EC860 VA: 0x59EC860
	public void set_AnchorMin(Vector2 value) { }

	// RVA: 0x59EC930 Offset: 0x59EC930 VA: 0x59EC930
	public Vector2 get_AnchorMax() { }

	// RVA: 0x59EC994 Offset: 0x59EC994 VA: 0x59EC994
	public void set_AnchorMax(Vector2 value) { }

	// RVA: 0x59ECA64 Offset: 0x59ECA64 VA: 0x59ECA64
	public Vector2 get_SizeDelta() { }

	// RVA: 0x59ECAC8 Offset: 0x59ECAC8 VA: 0x59ECAC8
	public void set_SizeDelta(Vector2 value) { }

	// RVA: 0x59EBCBC Offset: 0x59EBCBC VA: 0x59EBCBC
	public Vector2 get_AnchorPosition() { }

	// RVA: 0x59EC510 Offset: 0x59EC510 VA: 0x59EC510
	public void set_AnchorPosition(Vector2 value) { }

	// RVA: 0x59ECF40 Offset: 0x59ECF40 VA: 0x59ECF40
	public Quaternion get_Rotation() { }

	// RVA: 0x59ECFB0 Offset: 0x59ECFB0 VA: 0x59ECFB0
	public void set_Rotation(Quaternion value) { }

	// RVA: 0x59ED09C Offset: 0x59ED09C VA: 0x59ED09C Slot: 26
	public virtual void MarkSizeChanged() { }

	// RVA: 0x59ED428 Offset: 0x59ED428 VA: 0x59ED428 Slot: 27
	public virtual void MarkPositionChanged() { }

	// RVA: 0x59ED5B0 Offset: 0x59ED5B0 VA: 0x59ED5B0 Slot: 28
	public virtual void MarkRotationChanged() { }

	// RVA: 0x59ED224 Offset: 0x59ED224 VA: 0x59ED224
	protected void ForEachChildren(Func<UGCUIBehaviour, bool> callback) { }

	// RVA: 0x59ED704 Offset: 0x59ED704 VA: 0x59ED704 Slot: 7
	public override void OnInternalInit() { }

	// RVA: 0x59ED814 Offset: 0x59ED814 VA: 0x59ED814 Slot: 8
	protected override void OnInternalDestroy() { }

	// RVA: 0x59ED8F8 Offset: 0x59ED8F8 VA: 0x59ED8F8 Slot: 17
	public override Vector2 GetParentSize() { }

	// RVA: 0x59EDC10 Offset: 0x59EDC10 VA: 0x59EDC10
	public Vector2 GetParentPivot() { }

	// RVA: 0x59EBD20 Offset: 0x59EBD20 VA: 0x59EBD20
	public Vector3 GetLocalPostion(Vector2 pivot, Vector2 newAnchorPosition) { }

	// RVA: 0x59EDF04 Offset: 0x59EDF04 VA: 0x59EDF04 Slot: 12
	public override void UpdateUGCUISizeByAnchorBox() { }

	// RVA: 0x59EC1C8 Offset: 0x59EC1C8 VA: 0x59EC1C8
	public Vector2 GetAnchorPosition(Vector2 pivot) { }

	// RVA: 0x59ECB94 Offset: 0x59ECB94 VA: 0x59ECB94
	public void SetAnchorPosition(Vector2 pivot, Vector2 newAnchorPosition) { }

	// RVA: 0x59EE470 Offset: 0x59EE470 VA: 0x59EE470 Slot: 13
	public override void UpdateUGCUIAnchors() { }

	// RVA: 0x59EE5CC Offset: 0x59EE5CC VA: 0x59EE5CC Slot: 14
	public override void CalculateSizeDelta() { }

	// RVA: 0x59EE76C Offset: 0x59EE76C VA: 0x59EE76C Slot: 29
	public virtual void MarkAnchorChanged() { }

	// RVA: 0x59EE860 Offset: 0x59EE860 VA: 0x59EE860 Slot: 30
	public virtual void MarkNameChanged() { }

	// RVA: 0x59EBF48 Offset: 0x59EBF48 VA: 0x59EBF48
	private void AdaptPositionChanged(Vector3 newLocalPosition) { }

	// RVA: 0x59EE8DC Offset: 0x59EE8DC VA: 0x59EE8DC Slot: 11
	protected override void OnParentChanged(Transform parent) { }

	// RVA: 0x59EE9E0 Offset: 0x59EE9E0 VA: 0x59EE9E0 Slot: 31
	public virtual void RefreshGrid() { }

	// RVA: 0x59E597C Offset: 0x59E597C VA: 0x59E597C Slot: 32
	public virtual void SetSVClipType() { }

	// RVA: 0x59EEA3C Offset: 0x59EEA3C VA: 0x59EEA3C Slot: 18
	public override void SetParentHasChanged() { }

	// RVA: 0x59EEB28 Offset: 0x59EEB28 VA: 0x59EEB28 Slot: 5
	public override void SetParent(Transform parent, bool worldPositionStays = true) { }

	// RVA: 0x59E59E0 Offset: 0x59E59E0 VA: 0x59E59E0 Slot: 19
	public override void SetLayer(int layer) { }

	// RVA: 0x59E5B98 Offset: 0x59E5B98 VA: 0x59E5B98 Slot: 20
	public override Vector2Int SetDepth(Vector2Int depth, int stepDepth) { }

	// RVA: 0x59EEDCC Offset: 0x59EEDCC VA: 0x59EEDCC Slot: 21
	public override Vector3 GetActualPosition(UIHUDUGC_CustomHudController hud) { }

	// RVA: 0x59EF0C4 Offset: 0x59EF0C4 VA: 0x59EF0C4 Slot: 22
	public override bool SetActualPosition(UIHUDUGC_CustomHudController hud, Vector3 ap) { }

	// RVA: 0x59EF8CC Offset: 0x59EF8CC VA: 0x59EF8CC Slot: 23
	public override void GetAnchorPositionByActualPosition(UIHUDUGC_CustomHudController hud, Vector3 s, Vector3 d, ref Vector3 src, ref Vector3 dst) { }

	// RVA: 0x59EF3C4 Offset: 0x59EF3C4 VA: 0x59EF3C4
	public Vector2 CalculateAnchorPosition(Transform root, Transform parent, Vector3 actualPosition) { }

	// RVA: 0x59EFBE8 Offset: 0x59EFBE8 VA: 0x59EFBE8 Slot: 24
	public override Vector2 GetSizeDeltaBySize(Vector2 size) { }

	// RVA: 0x59E5748 Offset: 0x59E5748 VA: 0x59E5748
	public void .ctor() { }

	// RVA: 0x59EFD48 Offset: 0x59EFD48 VA: 0x59EFD48
	private static void .cctor() { }

	// RVA: 0x59EFDA8 Offset: 0x59EFDA8 VA: 0x59EFDA8
	public void <>iFixBaseProxy_OnInternalInit() { }

	// RVA: 0x59EFDB0 Offset: 0x59EFDB0 VA: 0x59EFDB0
	public void <>iFixBaseProxy_OnInternalDestroy() { }

	// RVA: 0x59EFDB8 Offset: 0x59EFDB8 VA: 0x59EFDB8
	public void <>iFixBaseProxy_OnInternalEnable() { }

	// RVA: 0x59EFDC0 Offset: 0x59EFDC0 VA: 0x59EFDC0
	public Vector2 <>iFixBaseProxy_GetParentSize() { }

	// RVA: 0x59EFDC8 Offset: 0x59EFDC8 VA: 0x59EFDC8
	public void <>iFixBaseProxy_UpdateUGCUISizeByAnchorBox() { }

	// RVA: 0x59EFDD0 Offset: 0x59EFDD0 VA: 0x59EFDD0
	public void <>iFixBaseProxy_UpdateUGCUIAnchors() { }

	// RVA: 0x59EFDD8 Offset: 0x59EFDD8 VA: 0x59EFDD8
	public void <>iFixBaseProxy_CalculateSizeDelta() { }

	// RVA: 0x59EFDE0 Offset: 0x59EFDE0 VA: 0x59EFDE0
	public void <>iFixBaseProxy_OnParentChanged(Transform P0) { }

	// RVA: 0x59EFDE8 Offset: 0x59EFDE8 VA: 0x59EFDE8
	public void <>iFixBaseProxy_SetParentHasChanged() { }

	// RVA: 0x59EFDF0 Offset: 0x59EFDF0 VA: 0x59EFDF0
	public void <>iFixBaseProxy_SetParent(Transform P0, bool P1) { }

	// RVA: 0x59EFDF8 Offset: 0x59EFDF8 VA: 0x59EFDF8
	public void <>iFixBaseProxy_SetLayer(int P0) { }

	// RVA: 0x59EFE00 Offset: 0x59EFE00 VA: 0x59EFE00
	public Vector2Int <>iFixBaseProxy_SetDepth(Vector2Int P0, int P1) { }

	// RVA: 0x59EFE08 Offset: 0x59EFE08 VA: 0x59EFE08
	public Vector3 <>iFixBaseProxy_GetActualPosition(UIHUDUGC_CustomHudController P0) { }

	// RVA: 0x59EFE10 Offset: 0x59EFE10 VA: 0x59EFE10
	public bool <>iFixBaseProxy_SetActualPosition(UIHUDUGC_CustomHudController P0, Vector3 P1) { }

	// RVA: 0x59EFE18 Offset: 0x59EFE18 VA: 0x59EFE18
	public void <>iFixBaseProxy_GetAnchorPositionByActualPosition(UIHUDUGC_CustomHudController P0, Vector3 P1, Vector3 P2, ref Vector3 P3, ref Vector3 P4) { }

	// RVA: 0x59EFE20 Offset: 0x59EFE20 VA: 0x59EFE20
	public Vector2 <>iFixBaseProxy_GetSizeDeltaBySize(Vector2 P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 33601
{

	// Fields
	public static readonly UGCUIPanel.<>c <>9; // 0x0
	public static Func<UGCUIBehaviour, bool> <>9__87_0; // 0x8
	public static Func<UGCUIBehaviour, bool> <>9__88_0; // 0x10

	// Methods

	// RVA: 0x59EFE28 Offset: 0x59EFE28 VA: 0x59EFE28
	private static void .cctor() { }

	// RVA: 0x59EFE8C Offset: 0x59EFE8C VA: 0x59EFE8C
	public void .ctor() { }

	// RVA: 0x59EFE94 Offset: 0x59EFE94 VA: 0x59EFE94
	internal bool <MarkSizeChanged>b__87_0(UGCUIBehaviour child) { }

	// RVA: 0x59EFED4 Offset: 0x59EFED4 VA: 0x59EFED4
	internal bool <MarkPositionChanged>b__88_0(UGCUIBehaviour child) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass46_0 // TypeDefIndex: 33602
{

	// Fields
	public UGCUIPanel <>4__this; // 0x10
	public string value; // 0x18

	// Methods

	// RVA: 0x59EFF18 Offset: 0x59EFF18 VA: 0x59EFF18
	public void .ctor() { }

	// RVA: 0x59EFF20 Offset: 0x59EFF20 VA: 0x59EFF20
	internal void <set_MaskName>b__0(bool succ, bool isReloaded, Texture2D tex) { }
}
