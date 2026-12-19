// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/UI/Image Button")]
public class UIImageButton : MonoBehaviour // TypeDefIndex: 41551
{

	// Fields
	public UISprite target; // 0x20
	public string normalSprite; // 0x28
	public string hoverSprite; // 0x30
	public string pressedSprite; // 0x38
	public string disabledSprite; // 0x40
	public bool pixelSnap; // 0x48

	// Properties
	public bool isEnabled { get; set; }

	// Methods

	// RVA: 0x13E968C Offset: 0x13E968C VA: 0x13E968C
	public bool get_isEnabled() { }

	// RVA: 0x13E9750 Offset: 0x13E9750 VA: 0x13E9750
	public void set_isEnabled(bool value) { }

	// RVA: 0x13E9970 Offset: 0x13E9970 VA: 0x13E9970
	private void OnEnable() { }

	// RVA: 0x13E9A58 Offset: 0x13E9A58 VA: 0x13E9A58
	private void OnValidate() { }

	// RVA: 0x13E9844 Offset: 0x13E9844 VA: 0x13E9844
	private void UpdateImage() { }

	// RVA: 0x13E9CC0 Offset: 0x13E9CC0 VA: 0x13E9CC0
	private void OnHover(bool isOver) { }

	// RVA: 0x13E9D80 Offset: 0x13E9D80 VA: 0x13E9D80
	private void OnPress(bool pressed) { }

	// RVA: 0x13E9BB4 Offset: 0x13E9BB4 VA: 0x13E9BB4
	private void SetSprite(string sprite) { }

	// RVA: 0x13E9D90 Offset: 0x13E9D90 VA: 0x13E9D90
	public void .ctor() { }
}
