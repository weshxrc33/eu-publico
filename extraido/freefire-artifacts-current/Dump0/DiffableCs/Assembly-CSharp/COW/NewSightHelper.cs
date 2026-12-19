// Dll : Assembly-CSharp.dll
// Namespace: COW
public class NewSightHelper : MonoBehaviour // TypeDefIndex: 18129
{

	// Fields
	public UISprite m_SightSpriteUp; // 0x20
	public UISprite m_SightSpriteDown; // 0x28
	public UISprite m_SightSpriteLeft; // 0x30
	public UISprite m_SightSpriteRight; // 0x38
	private float m_BaseDiffusionDistance; // 0x40
	private Vector3 m_SightSpriteUpOriginalPos; // 0x44
	private Vector3 m_SightSpriteDownOriginalPos; // 0x50
	private Vector3 m_SightSpriteLeftOriginalPos; // 0x5C
	private Vector3 m_SightSpriteRightOriginalPos; // 0x68

	// Methods

	// RVA: 0x264C484 Offset: 0x264C484 VA: 0x264C484
	private void Awake() { }

	// RVA: 0x264C570 Offset: 0x264C570 VA: 0x264C570
	public void SetSightBaseDiffusionDistance(float baseDiffusionDistance) { }

	// RVA: 0x264C5E4 Offset: 0x264C5E4 VA: 0x264C5E4
	public void SetSightDiffusionIcon(ResourceID depressIcon) { }

	// RVA: 0x264C6E0 Offset: 0x264C6E0 VA: 0x264C6E0
	public void SetSightDiffusionRate(float diffusionRate) { }

	// RVA: 0x264C9C8 Offset: 0x264C9C8 VA: 0x264C9C8
	public void .ctor() { }
}
