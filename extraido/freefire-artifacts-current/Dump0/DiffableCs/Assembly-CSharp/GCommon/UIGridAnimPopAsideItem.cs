// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UIGridAnimPopAsideItem : MonoBehaviour // TypeDefIndex: 39375
{

	// Fields
	[SerializeField]
	[Tooltip("In Animation")]
	public ItemAniamtionRef InAnimation; // 0x20
	[Tooltip("Out Animation")]
	[SerializeField]
	public ItemAniamtionRef OutAnimation; // 0x28
	public float AnimationTotalTime; // 0x30
	public float Delay; // 0x34
	private bool m_Played; // 0x38
	private float m_LastPlayTime; // 0x3C

	// Methods

	// RVA: 0x72E9B6C Offset: 0x72E9B6C VA: 0x72E9B6C
	public void AnimationEnd() { }

	// RVA: 0x72E9E58 Offset: 0x72E9E58 VA: 0x72E9E58
	public void DisableAnim() { }

	// RVA: 0x72EB278 Offset: 0x72EB278 VA: 0x72EB278
	private void PlayAnim() { }

	// RVA: 0x72EB288 Offset: 0x72EB288 VA: 0x72EB288
	private void ResetToBegining() { }

	// RVA: 0x72EB2C4 Offset: 0x72EB2C4 VA: 0x72EB2C4
	public void ResetToEnd() { }

	// RVA: 0x72EB2D4 Offset: 0x72EB2D4 VA: 0x72EB2D4
	private void Update() { }

	// RVA: 0x72EB3D4 Offset: 0x72EB3D4 VA: 0x72EB3D4
	private void OnEnable() { }

	// RVA: 0x72E9E44 Offset: 0x72E9E44 VA: 0x72E9E44
	public void SetShowIndex(int value) { }

	// RVA: 0x72EB404 Offset: 0x72EB404 VA: 0x72EB404
	public void InitPlayedState() { }

	// RVA: 0x72EB444 Offset: 0x72EB444 VA: 0x72EB444
	public void .ctor() { }
}
