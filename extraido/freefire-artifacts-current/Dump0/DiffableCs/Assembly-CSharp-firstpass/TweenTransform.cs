// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Tween/Tween Transform")]
public class TweenTransform : UITweener // TypeDefIndex: 41693
{

	// Fields
	public Transform from; // 0x88
	public Transform to; // 0x90
	public bool parentWhenFinished; // 0x98
	private Transform mTrans; // 0xA0
	private Vector3 mPos; // 0xA8
	private Quaternion mRot; // 0xB4
	private Vector3 mScale; // 0xC4

	// Methods

	// RVA: 0x14EAD20 Offset: 0x14EAD20 VA: 0x14EAD20 Slot: 5
	protected override void OnUpdate(float factor, bool isFinished) { }

	// RVA: 0x14EB150 Offset: 0x14EB150 VA: 0x14EB150
	public static TweenTransform Begin(GameObject go, float duration, Transform to) { }

	// RVA: 0x14EB15C Offset: 0x14EB15C VA: 0x14EB15C
	public static TweenTransform Begin(GameObject go, float duration, Transform from, Transform to) { }

	// RVA: 0x14EB22C Offset: 0x14EB22C VA: 0x14EB22C
	public void .ctor() { }
}
