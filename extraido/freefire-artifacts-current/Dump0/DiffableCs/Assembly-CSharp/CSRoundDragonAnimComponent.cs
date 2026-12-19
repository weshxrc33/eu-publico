// Dll : Assembly-CSharp.dll
// Namespace: 
public class CSRoundDragonAnimComponent : MonoBehaviour // TypeDefIndex: 39
{

	// Fields
	public Animation BodyAnimation; // 0x20
	public Animation AirDropAnimation; // 0x28
	public AnimationClip BodyAnimation_Idle; // 0x30
	public AnimationClip AirDropAnimation_Idle; // 0x38
	public AnimationClip BodyAnimation_Dead; // 0x40
	public AnimationClip AirDropAnimation_Dead; // 0x48
	public GameObject TeleportContainer; // 0x50
	public SkinnedMeshRenderer m_BodyRenderer; // 0x58
	public Material m_BodyOriginalMaterial; // 0x60
	public Material m_BodyDissolveMaterial; // 0x68
	public GameObject FireCollider; // 0x70
	public bool End; // 0x78
	private bool m_KeepBody; // 0x79
	private float m_ShowDelayTime; // 0x7C
	private float m_HideDelayTime; // 0x80
	private uint m_VFXUniqueID; // 0x84
	private int _DissolveAmountID; // 0x88

	// Properties
	private int DissolveAmountID { get; }

	// Methods

	// RVA: 0x153E10C Offset: 0x153E10C VA: 0x153E10C
	public void OnDragonStarted() { }

	// RVA: 0x153E4E8 Offset: 0x153E4E8 VA: 0x153E4E8
	public void OnDragonDead() { }

	// RVA: 0x153E7A8 Offset: 0x153E7A8 VA: 0x153E7A8
	private int get_DissolveAmountID() { }

	// RVA: 0x153E818 Offset: 0x153E818 VA: 0x153E818
	private void Update() { }

	// RVA: 0x153EFCC Offset: 0x153EFCC VA: 0x153EFCC
	public void .ctor() { }
}
