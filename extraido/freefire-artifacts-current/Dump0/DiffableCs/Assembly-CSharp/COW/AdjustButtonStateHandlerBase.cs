// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class AdjustButtonStateHandlerBase // TypeDefIndex: 18727
{

	// Fields
	[CompilerGenerated]
	private SceneEditItemAdjust.ButtonState <LogicState>k__BackingField; // 0x10
	protected Dictionary<ulong, UIButton> m_ButtonMaps; // 0x18
	protected Dictionary<int, UISprite> m_ButtonIconMaps; // 0x20
	protected GameObject m_btnRoot; // 0x28
	protected GameObject m_ContainerCoordinate; // 0x30
	protected UIGrid m_BtnGrid; // 0x38
	private SceneEditAgent agent; // 0x40

	// Properties
	public virtual SceneEditItemAdjust.ButtonState LogicState { get; set; }
	public abstract SceneEditItemAdjust.ButtonState ModeState { get; }
	protected SceneEditAgent Agent { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x28B1840 Offset: 0x28B1840 VA: 0x28B1840 Slot: 4
	public virtual SceneEditItemAdjust.ButtonState get_LogicState() { }

	[CompilerGenerated]
	// RVA: 0x28B1848 Offset: 0x28B1848 VA: 0x28B1848 Slot: 5
	protected virtual void set_LogicState(SceneEditItemAdjust.ButtonState value) { }

	//  Slot: 6
	public abstract SceneEditItemAdjust.ButtonState get_ModeState();

	// RVA: 0x28B1850 Offset: 0x28B1850 VA: 0x28B1850
	protected SceneEditAgent get_Agent() { }

	// RVA: 0x28B1960 Offset: 0x28B1960 VA: 0x28B1960 Slot: 7
	public virtual bool GetContainerCoordinateActive() { }

	//  Slot: 8
	public abstract void RefreshResModeChanged(object[] data);

	//  Slot: 9
	public abstract void OnSelectedObjChanged();

	// RVA: 0x28B1A74 Offset: 0x28B1A74 VA: 0x28B1A74 Slot: 10
	public virtual void Init(Dictionary<ulong, UIButton> buttonMaps, Dictionary<int, UISprite> iconMaps, UIGrid BtnGrid, GameObject btnRoot, GameObject containerCoordinate) { }

	// RVA: 0x28B1B5C Offset: 0x28B1B5C VA: 0x28B1B5C Slot: 11
	public virtual void Destroy() { }

	// RVA: 0x28B1BE4 Offset: 0x28B1BE4 VA: 0x28B1BE4 Slot: 12
	public virtual void SetButtonActive(SceneEditItemAdjust.ButtonState flag, bool active) { }

	// RVA: 0x28B1EEC Offset: 0x28B1EEC VA: 0x28B1EEC Slot: 13
	public virtual void SetButtonState(SceneEditItemAdjust.ButtonState buttonIdx, SceneEditItemAdjust.State state) { }

	// RVA: 0x28B21CC Offset: 0x28B21CC VA: 0x28B21CC
	public void RefreshGrid() { }

	// RVA: 0x28B22B4 Offset: 0x28B22B4 VA: 0x28B22B4 Slot: 14
	public virtual void UpdateButtonStatus() { }

	// RVA: 0x28B2834 Offset: 0x28B2834 VA: 0x28B2834 Slot: 15
	public virtual void ForceRefreshAllActive() { }

	// RVA: 0x28B2C60 Offset: 0x28B2C60 VA: 0x28B2C60
	protected void .ctor() { }
}
