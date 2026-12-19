// Dll : Assembly-CSharp.dll
// Namespace: ReactUI
[AddComponentMenu("ReactUI/UI/Bind/Variable Bind Color")]
public sealed class UIVariableBindColor : UIVariableBindBool // TypeDefIndex: 2498
{

	// Fields
	[SerializeField]
	private Color enabledColor; // 0x54
	[SerializeField]
	private Color disabledColor; // 0x64
	private UISprite m_image; // 0x78
	private UITexture m_rawImage; // 0x80
	private Color m_currentColor; // 0x88

	// Methods

	// RVA: 0x231DC24 Offset: 0x231DC24 VA: 0x231DC24 Slot: 10
	protected override void OnValueChanged() { }

	// RVA: 0x231E010 Offset: 0x231E010 VA: 0x231E010
	public void .ctor() { }
}
