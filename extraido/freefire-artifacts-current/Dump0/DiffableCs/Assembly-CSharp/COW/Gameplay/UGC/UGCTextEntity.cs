// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCTextEntity : MonoBehaviour // TypeDefIndex: 33018
{

	// Fields
	private UILabel m_label; // 0x20
	private UGCPrettySprite3DSize m_autoSize; // 0x28
	private UGCEntityRepItem m_entityComm; // 0x30
	private UGCPresentTextRepItem m_presentTextComm; // 0x38
	private string m_entityID; // 0x40
	private static Material m_noZMaterial; // 0x0
	private static Material m_zMaterial; // 0x8
	private Transform m_scaleTran; // 0x48

	// Methods

	// RVA: 0x57FE6E0 Offset: 0x57FE6E0 VA: 0x57FE6E0
	public void OnColorChanged(int valueNew) { }

	// RVA: 0x57FE78C Offset: 0x57FE78C VA: 0x57FE78C
	public void OnScaleChanged(float valueNew) { }

	// RVA: 0x57FE808 Offset: 0x57FE808 VA: 0x57FE808
	public void OnOffsetChanged(Vector3 valueNew) { }

	// RVA: 0x57FE8C4 Offset: 0x57FE8C4 VA: 0x57FE8C4
	public Material GetNoZMaterial() { }

	// RVA: 0x57FEAA0 Offset: 0x57FEAA0 VA: 0x57FEAA0
	public void OnIgnoreDepthChanged(bool valueNew) { }

	// RVA: 0x57FEB80 Offset: 0x57FEB80 VA: 0x57FEB80
	public void OnTextKeyChanged(string valueNew) { }

	// RVA: 0x57FEBF4 Offset: 0x57FEBF4 VA: 0x57FEBF4
	public void OnFollowTargetChanged(string valueNew) { }

	// RVA: 0x57FEC7C Offset: 0x57FEC7C VA: 0x57FEC7C
	private void OnIsBillboardChanged(bool valueNew) { }

	// RVA: 0x57FED94 Offset: 0x57FED94 VA: 0x57FED94
	private void OnRotatorChanged(Vector3 valueNew) { }

	// RVA: 0x57FEE60 Offset: 0x57FEE60 VA: 0x57FEE60
	private void OnScaleVectorChanged(Vector3 valueNew) { }

	// RVA: 0x57FEF04 Offset: 0x57FEF04 VA: 0x57FEF04
	private void OnFontSizeChangeEvent(int valueNew) { }

	// RVA: 0x57FEF78 Offset: 0x57FEF78 VA: 0x57FEF78
	private void OnEnableChanged(bool valueNew) { }

	// RVA: 0x57FEFF4 Offset: 0x57FEFF4 VA: 0x57FEFF4
	public static UGCTextEntity Create(UIPanel iconPanel, string entityID) { }

	// RVA: 0x57FFD00 Offset: 0x57FFD00 VA: 0x57FFD00
	private void OnDestroy() { }

	// RVA: 0x5800534 Offset: 0x5800534 VA: 0x5800534
	public void .ctor() { }
}
