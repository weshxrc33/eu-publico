// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TweenPositionArc : MonoBehaviour // TypeDefIndex: 14836
{

	// Fields
	protected Vector3 mStartPos; // 0x20
	protected Vector3 mEndPos; // 0x2C
	protected float mF1; // 0x38
	protected float mF2; // 0x3C
	protected float mTime; // 0x40
	protected float mSpeed; // 0x44
	protected int mIndex; // 0x48
	protected float mDelay; // 0x4C
	protected bool mPlay; // 0x50
	protected bool mStop; // 0x51
	private Action<TweenPositionArc> m_EndCall; // 0x58

	// Methods

	// RVA: 0x175EF30 Offset: 0x175EF30 VA: 0x175EF30
	private void Update() { }

	// RVA: 0x175F01C Offset: 0x175F01C VA: 0x175F01C Slot: 4
	protected virtual void Play() { }

	[IDTag(0)]
	// RVA: 0x175F204 Offset: 0x175F204 VA: 0x175F204
	protected void SetFactor() { }

	[IDTag(1)]
	// RVA: 0x175F280 Offset: 0x175F280 VA: 0x175F280
	protected void SetFactor(TweenPositionArc.Quadrant quadrant) { }

	[IDTag(2)]
	// RVA: 0x175F4F4 Offset: 0x175F4F4 VA: 0x175F4F4
	protected void SetFactor(float dis) { }

	// RVA: 0x175F704 Offset: 0x175F704 VA: 0x175F704
	protected void SetFactorPerpendicular(float arcRatio) { }

	// RVA: 0x175F7A4 Offset: 0x175F7A4 VA: 0x175F7A4
	public void SetEndCallBack(Action<TweenPositionArc> endCall) { }

	// RVA: 0x175F80C Offset: 0x175F80C VA: 0x175F80C
	public void StartAnimation(Vector3 startPos, Vector3 endPos, float speed = 1, float dis = 0, TweenPositionArc.Quadrant quadrant = 0, bool randomFactor = true, int index = 0, float delay = 0, bool usePerpendicularVector = false) { }

	// RVA: 0x175FA78 Offset: 0x175FA78 VA: 0x175FA78 Slot: 5
	protected virtual void StopAnimation() { }

	// RVA: 0x175FBD4 Offset: 0x175FBD4 VA: 0x175FBD4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Quadrant // TypeDefIndex: 14835
{

	// Fields
	public int value__; // 0x0
	public const TweenPositionArc.Quadrant None = 0;
	public const TweenPositionArc.Quadrant First = 1;
	public const TweenPositionArc.Quadrant Second = 2;
	public const TweenPositionArc.Quadrant Third = 3;
	public const TweenPositionArc.Quadrant Fourth = 4;
}
