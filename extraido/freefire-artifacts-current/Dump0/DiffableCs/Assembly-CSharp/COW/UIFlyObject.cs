// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIFlyObject : MonoBehaviour // TypeDefIndex: 24594
{

	// Fields
	public Transform ShowNode; // 0x20
	public TweenPositionArcWithScaleAndAlpha AnimCtrl; // 0x28
	private Action endCallBackCache; // 0x30
	private GameObject m_FlyVfxObj; // 0x38
	private float m_EndHoldTime; // 0x40

	// Methods

	[IDTag(1)]
	// RVA: 0x44618A0 Offset: 0x44618A0 VA: 0x44618A0
	public bool StartFly(string startUIName, string startViewPoint, string endUIName, string endViewPoint, ResourceID flyFx, Action endCallBack, float speed = 1, float fromAlpha = 1, float toAlpha = 1, float fromScale = 1, float toScale = 1, float delay = 0) { }

	[IDTag(0)]
	// RVA: 0x4461ED4 Offset: 0x4461ED4 VA: 0x4461ED4
	public bool StartFly(Vector3 fromPoint, Vector3 toPoint, ResourceID flyFx, Action endCallBack, float speed = 1, float fromAlpha = 1, float toAlpha = 1, float fromScale = 1, float toScale = 1, float delay = 0) { }

	// RVA: 0x4461A60 Offset: 0x4461A60 VA: 0x4461A60
	public bool FindPosFromUINameAndViewPoint(string uiName, string viewPoint, out Vector3 point) { }

	// RVA: 0x44624E4 Offset: 0x44624E4 VA: 0x44624E4
	private void OnAnimEnd(TweenPositionArc flyObj) { }

	[IteratorStateMachine]
	// RVA: 0x4462590 Offset: 0x4462590 VA: 0x4462590
	private IEnumerator DelayRecycle(float delay) { }

	// RVA: 0x4462658 Offset: 0x4462658 VA: 0x4462658
	private void Recycle() { }

	// RVA: 0x4462820 Offset: 0x4462820 VA: 0x4462820
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass6_0 // TypeDefIndex: 24592
{

	// Fields
	public UIFlyObject <>4__this; // 0x10
	public Vector3 fromPoint; // 0x18
	public Vector3 toPoint; // 0x24
	public float fromAlpha; // 0x30
	public float toAlpha; // 0x34
	public Vector3 fromScaleV; // 0x38
	public Vector3 toScaleV; // 0x44
	public float speed; // 0x50
	public float delay; // 0x54

	// Methods

	// RVA: 0x4462388 Offset: 0x4462388 VA: 0x4462388
	public void .ctor() { }

	// RVA: 0x4462828 Offset: 0x4462828 VA: 0x4462828
	internal void <StartFly>b__0(uint ticket, bool succeeded, Object obj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayRecycle>d__9 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 24593
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float delay; // 0x20
	public UIFlyObject <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x44627F4 Offset: 0x44627F4 VA: 0x44627F4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4462B00 Offset: 0x4462B00 VA: 0x4462B00 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4462B04 Offset: 0x4462B04 VA: 0x4462B04 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4462BC8 Offset: 0x4462BC8 VA: 0x4462BC8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4462BD0 Offset: 0x4462BD0 VA: 0x4462BD0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4462C10 Offset: 0x4462C10 VA: 0x4462C10 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
