// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TweenPositionArcWithScaleAndAlpha : TweenPositionArc // TypeDefIndex: 14837
{

	// Fields
	protected float m_StartAlpha; // 0x60
	protected float m_EndAlpha; // 0x64
	protected Vector3 m_StartLocalScale; // 0x68
	protected Vector3 m_EndLocalScale; // 0x74
	protected bool m_CanChangeAlpha; // 0x80
	protected UIWidget m_Widget; // 0x88
	private Action<TweenPositionArcWithScaleAndAlpha> m_StopCall; // 0x90

	// Methods

	// RVA: 0x175FBE4 Offset: 0x175FBE4 VA: 0x175FBE4 Slot: 4
	protected override void Play() { }

	// RVA: 0x175FD6C Offset: 0x175FD6C VA: 0x175FD6C
	public void StartAnimation(Vector3 startPos, Vector3 endPos, float startAlpha, float endAlpha, Vector3 startLocalScale, Vector3 endLocalScale, float speed = 1, float dis = 0, TweenPositionArc.Quadrant quadrant = 0, bool randomFactor = true, int index = 0, float delay = 0, UIWidget widget) { }

	// RVA: 0x175FEFC Offset: 0x175FEFC VA: 0x175FEFC Slot: 5
	protected override void StopAnimation() { }

	// RVA: 0x175FF90 Offset: 0x175FF90 VA: 0x175FF90
	public void SetEndCallBack(Action<TweenPositionArcWithScaleAndAlpha> endCall) { }

	// RVA: 0x175FFF8 Offset: 0x175FFF8 VA: 0x175FFF8
	public void .ctor() { }

	// RVA: 0x1760008 Offset: 0x1760008 VA: 0x1760008
	public void <>iFixBaseProxy_Play() { }

	// RVA: 0x176000C Offset: 0x176000C VA: 0x176000C
	public void <>iFixBaseProxy_StopAnimation() { }
}
