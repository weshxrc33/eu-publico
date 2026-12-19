// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIWL26SYSBoardGridObject : UIModelWL26SYS.IWL26SYSBoardGridUnity // TypeDefIndex: 15556
{

	// Fields
	protected UIButton m_ClickBtn; // 0x10
	protected Transform m_UIFXTrans; // 0x18
	protected Transform m_PassUIFXTrans; // 0x20
	protected Transform m_ReachUIFXTrans; // 0x28
	protected EWL26SYSChessmanMovementDirection m_Direction; // 0x30
	protected UIModelWL26SYS.IWL26SYSContext m_Context; // 0x38
	protected GameObject m_GameObject; // 0x40
	protected Transform m_Transform; // 0x48
	protected int m_Index; // 0x50
	protected int m_SubIndex; // 0x54
	private ResourceID m_PassUIFXResId; // 0x58
	private ResourceID m_ReachUIFXResId; // 0x5C
	protected UIModelWL26SYS.EffectGo m_LoopEffectGo; // 0x60

	// Properties
	public EWL26SYSChessmanMovementDirection Direction { get; }
	public Vector3 Position { get; }

	// Methods

	// RVA: 0x19FC0AC Offset: 0x19FC0AC VA: 0x19FC0AC Slot: 4
	public EWL26SYSChessmanMovementDirection get_Direction() { }

	// RVA: 0x19FC104 Offset: 0x19FC104 VA: 0x19FC104 Slot: 5
	public Vector3 get_Position() { }

	// RVA: 0x19FC20C Offset: 0x19FC20C VA: 0x19FC20C
	public void .ctor(GameObject gameObject, WL26SYSBoardGridView view, UIModelWL26SYS.IWL26SYSContext context) { }

	// RVA: 0x19FC4A4 Offset: 0x19FC4A4 VA: 0x19FC4A4 Slot: 6
	public virtual void Init(IWL26SYSBoardGridData data) { }

	// RVA: 0x19FC628 Offset: 0x19FC628 VA: 0x19FC628 Slot: 7
	public virtual void Reset(IWL26SYSBoardGridData data) { }

	// RVA: 0x19FC7AC Offset: 0x19FC7AC VA: 0x19FC7AC Slot: 8
	public virtual void Update(float deltaTime) { }

	// RVA: 0x19FC814 Offset: 0x19FC814 VA: 0x19FC814 Slot: 9
	public virtual void CancelPresentation() { }

	// RVA: 0x19FC868 Offset: 0x19FC868 VA: 0x19FC868
	protected ResourceID GetPassUIFXResId() { }

	// RVA: 0x19FCA40 Offset: 0x19FCA40 VA: 0x19FCA40
	protected ResourceID GetReachUIFXResId() { }

	// RVA: 0x19FCC18 Offset: 0x19FCC18 VA: 0x19FCC18 Slot: 10
	public virtual void PlayPassEffect(bool isFastMoving) { }

	// RVA: 0x19FCE68 Offset: 0x19FCE68 VA: 0x19FCE68 Slot: 11
	protected virtual float PlayReachEffect() { }

	// RVA: 0x19FD0C0 Offset: 0x19FD0C0 VA: 0x19FD0C0 Slot: 12
	public virtual float PlayFlow(IWL26SYSBoardFlowData flow) { }

	// RVA: 0x19FD144 Offset: 0x19FD144 VA: 0x19FD144 Slot: 13
	protected virtual void OnClick() { }

	// RVA: 0x19FD198 Offset: 0x19FD198 VA: 0x19FD198
	protected void SetSpriteName(UISprite sprite, string spriteName, UIUtils.SpriteScaleType scaleType = 2, bool makePixelPerfect = true) { }

	// RVA: 0x19FD374 Offset: 0x19FD374 VA: 0x19FD374 Slot: 14
	public virtual void OnDestroy() { }
}
