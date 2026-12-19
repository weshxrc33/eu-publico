// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudSelfHurtHint : MonoBehaviour // TypeDefIndex: 27791
{

	// Fields
	public UISprite HitImg; // 0x20
	public UISprite IconImg; // 0x28
	[SerializeField]
	private Transform m_HightPosHint; // 0x30
	[SerializeField]
	private UILabel m_HightPosHintTxt; // 0x38
	private TweenAlpha hitImgTween; // 0x40
	private TweenAlpha iconImgTween; // 0x48
	private Transform CachedTransform; // 0x50

	// Methods

	// RVA: 0x4F872A0 Offset: 0x4F872A0 VA: 0x4F872A0
	private void Awake() { }

	// RVA: 0x4F87430 Offset: 0x4F87430 VA: 0x4F87430
	private void LateUpdate() { }

	// RVA: 0x4F875E8 Offset: 0x4F875E8 VA: 0x4F875E8
	public void SetHitColor(Color color) { }

	// RVA: 0x4F8778C Offset: 0x4F8778C VA: 0x4F8778C
	public void SetLocalRotation(Quaternion quaternion) { }

	// RVA: 0x4F8791C Offset: 0x4F8791C VA: 0x4F8791C
	public void ResetToPlay(Vector3 scale) { }

	// RVA: 0x4F87C44 Offset: 0x4F87C44 VA: 0x4F87C44
	public void ShowHighPosHint(Nullable<Vector3> enemyPos) { }

	// RVA: 0x4F87490 Offset: 0x4F87490 VA: 0x4F87490
	private void KeepHighPosHintRotation() { }

	// RVA: 0x4F87F54 Offset: 0x4F87F54 VA: 0x4F87F54
	public void .ctor() { }
}
