// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay
public class BlueTearsWhale : MonoBehaviour // TypeDefIndex: 32710
{

	// Fields
	public TweenPosition tweenPosAnim; // 0x20
	public float EndPortalStayTime; // 0x28
	private bool IsPlayEndEffect; // 0x2C
	public List<Renderer> RenderList; // 0x30
	private List<Material> m_MatList; // 0x38
	private int m_Custom_PlaneNormalID; // 0x40
	private int m_Custom_PlanePosID; // 0x44
	private Vector3 mPortalStartPos; // 0x48
	private Vector3 mPortalEndPos; // 0x54
	private Vector3 mMoveDir; // 0x60
	private uint mEndPortalTicketID; // 0x6C
	private uint mDelayCallTicket; // 0x70
	private uint mWhaleID; // 0x74
	private EventDelegate mOnTweenFinished; // 0x78

	// Methods

	// RVA: 0x56DECA0 Offset: 0x56DECA0 VA: 0x56DECA0
	private void Awake() { }

	// RVA: 0x56DEE0C Offset: 0x56DEE0C VA: 0x56DEE0C
	private void Start() { }

	// RVA: 0x56DF044 Offset: 0x56DF044 VA: 0x56DF044
	private void Update() { }

	// RVA: 0x56DF27C Offset: 0x56DF27C VA: 0x56DF27C
	private void ProcessMatEnter() { }

	// RVA: 0x56DF0BC Offset: 0x56DF0BC VA: 0x56DF0BC
	private void ProcessMatLeave() { }

	// RVA: 0x56DF440 Offset: 0x56DF440 VA: 0x56DF440
	public void OnRecycle() { }

	// RVA: 0x56DF510 Offset: 0x56DF510 VA: 0x56DF510
	public void SetData(uint id, float progress, Vector3 startPos, Vector3 endPos, float moveSpeed) { }

	// RVA: 0x56DFB28 Offset: 0x56DFB28 VA: 0x56DFB28
	private void OnTweenPlayEnd() { }

	// RVA: 0x56DFB84 Offset: 0x56DFB84 VA: 0x56DFB84
	private void OnPlayEnd(uint id) { }

	// RVA: 0x56DFC58 Offset: 0x56DFC58 VA: 0x56DFC58
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_0 // TypeDefIndex: 32709
{

	// Fields
	public BlueTearsWhale <>4__this; // 0x10
	public Vector3 endPos; // 0x18

	// Methods

	// RVA: 0x56DFB20 Offset: 0x56DFB20 VA: 0x56DFB20
	public void .ctor() { }

	// RVA: 0x56DFD3C Offset: 0x56DFD3C VA: 0x56DFD3C
	internal void <SetData>b__0() { }
}
