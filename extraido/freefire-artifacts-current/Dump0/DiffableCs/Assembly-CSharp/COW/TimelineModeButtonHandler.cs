// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TimelineModeButtonHandler : AdjustButtonStateHandlerBase // TypeDefIndex: 18729
{

	// Fields
	public Vector3 AdjustNormalPosition; // 0x48
	public Vector3 AdjustExpandPosition; // 0x54
	[CompilerGenerated]
	private UIButton <ScaleBtn>k__BackingField; // 0x60
	[CompilerGenerated]
	private UIButton <MoveBtn>k__BackingField; // 0x68
	[CompilerGenerated]
	private UIButton <RotateBtn>k__BackingField; // 0x70
	[CompilerGenerated]
	private UISprite <ScaleIcon>k__BackingField; // 0x78
	[CompilerGenerated]
	private UISprite <MoveIcon>k__BackingField; // 0x80
	[CompilerGenerated]
	private UISprite <RotateIcon>k__BackingField; // 0x88

	// Properties
	public UIButton ScaleBtn { get; set; }
	public UIButton MoveBtn { get; set; }
	public UIButton RotateBtn { get; set; }
	public UISprite ScaleIcon { get; set; }
	public UISprite MoveIcon { get; set; }
	public UISprite RotateIcon { get; set; }
	public override SceneEditItemAdjust.ButtonState ModeState { get; }
	public override SceneEditItemAdjust.ButtonState LogicState { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x28B36C4 Offset: 0x28B36C4 VA: 0x28B36C4
	public UIButton get_ScaleBtn() { }

	[CompilerGenerated]
	// RVA: 0x28B36CC Offset: 0x28B36CC VA: 0x28B36CC
	public void set_ScaleBtn(UIButton value) { }

	[CompilerGenerated]
	// RVA: 0x28B36D4 Offset: 0x28B36D4 VA: 0x28B36D4
	public UIButton get_MoveBtn() { }

	[CompilerGenerated]
	// RVA: 0x28B36DC Offset: 0x28B36DC VA: 0x28B36DC
	public void set_MoveBtn(UIButton value) { }

	[CompilerGenerated]
	// RVA: 0x28B36E4 Offset: 0x28B36E4 VA: 0x28B36E4
	public UIButton get_RotateBtn() { }

	[CompilerGenerated]
	// RVA: 0x28B36EC Offset: 0x28B36EC VA: 0x28B36EC
	public void set_RotateBtn(UIButton value) { }

	[CompilerGenerated]
	// RVA: 0x28B36F4 Offset: 0x28B36F4 VA: 0x28B36F4
	public UISprite get_ScaleIcon() { }

	[CompilerGenerated]
	// RVA: 0x28B36FC Offset: 0x28B36FC VA: 0x28B36FC
	public void set_ScaleIcon(UISprite value) { }

	[CompilerGenerated]
	// RVA: 0x28B3704 Offset: 0x28B3704 VA: 0x28B3704
	public UISprite get_MoveIcon() { }

	[CompilerGenerated]
	// RVA: 0x28B370C Offset: 0x28B370C VA: 0x28B370C
	public void set_MoveIcon(UISprite value) { }

	[CompilerGenerated]
	// RVA: 0x28B3714 Offset: 0x28B3714 VA: 0x28B3714
	public UISprite get_RotateIcon() { }

	[CompilerGenerated]
	// RVA: 0x28B371C Offset: 0x28B371C VA: 0x28B371C
	public void set_RotateIcon(UISprite value) { }

	// RVA: 0x28B3724 Offset: 0x28B3724 VA: 0x28B3724 Slot: 7
	public override bool GetContainerCoordinateActive() { }

	// RVA: 0x28B3834 Offset: 0x28B3834 VA: 0x28B3834 Slot: 6
	public override SceneEditItemAdjust.ButtonState get_ModeState() { }

	// RVA: 0x28B3898 Offset: 0x28B3898 VA: 0x28B3898 Slot: 4
	public override SceneEditItemAdjust.ButtonState get_LogicState() { }

	// RVA: 0x28B3910 Offset: 0x28B3910 VA: 0x28B3910 Slot: 11
	public override void Destroy() { }

	// RVA: 0x28B3A54 Offset: 0x28B3A54 VA: 0x28B3A54 Slot: 10
	public override void Init(Dictionary<ulong, UIButton> buttonMaps, Dictionary<int, UISprite> iconMaps, UIGrid BtnGrid, GameObject btnRoot, GameObject containerCoordinate) { }

	// RVA: 0x28B3F04 Offset: 0x28B3F04 VA: 0x28B3F04
	public void SetTimelineExpand(bool expand) { }

	// RVA: 0x28B4038 Offset: 0x28B4038 VA: 0x28B4038
	public void SetTimelineSettingIcon(bool highlight) { }

	// RVA: 0x28B40C0 Offset: 0x28B40C0 VA: 0x28B40C0
	public void SetAddSutTrackIcon(bool highlight) { }

	// RVA: 0x28B4148 Offset: 0x28B4148 VA: 0x28B4148
	private bool HasPropTrackAndKeyFrame(EAdjustType type) { }

	// RVA: 0x28B3B1C Offset: 0x28B3B1C VA: 0x28B3B1C
	public void RefreshTransformToolsState() { }

	// RVA: 0x28B42D4 Offset: 0x28B42D4 VA: 0x28B42D4 Slot: 8
	public override void RefreshResModeChanged(object[] data) { }

	// RVA: 0x28B4338 Offset: 0x28B4338 VA: 0x28B4338 Slot: 9
	public override void OnSelectedObjChanged() { }

	// RVA: 0x28B4764 Offset: 0x28B4764 VA: 0x28B4764
	public void .ctor() { }

	// RVA: 0x28B4784 Offset: 0x28B4784 VA: 0x28B4784
	public bool <>iFixBaseProxy_GetContainerCoordinateActive() { }

	// RVA: 0x28B4788 Offset: 0x28B4788 VA: 0x28B4788
	public SceneEditItemAdjust.ButtonState <>iFixBaseProxy_get_LogicState() { }

	// RVA: 0x28B4790 Offset: 0x28B4790 VA: 0x28B4790
	public void <>iFixBaseProxy_Destroy() { }

	// RVA: 0x28B4794 Offset: 0x28B4794 VA: 0x28B4794
	public void <>iFixBaseProxy_Init(Dictionary<ulong, UIButton> P0, Dictionary<int, UISprite> P1, UIGrid P2, GameObject P3, GameObject P4) { }
}
