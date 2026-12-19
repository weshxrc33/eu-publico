// Dll : Assembly-CSharp.dll
// Namespace: ReactUI
[AddComponentMenu("ReactUI/UI/Bind/Variable Bind UISprite By Format")]
public sealed class UIVariableBindImageByFormat : UIVariableBind // TypeDefIndex: 2508
{

	// Fields
	private static ResourceManager m_Res; // 0x0
	[TextArea(2, 10)]
	[Delayed]
	[SerializeField]
	private string format; // 0x40
	[SerializeField]
	[VariableName]
	private string spriteBind; // 0x48
	[SerializeField]
	private bool autoFitNativeSize; // 0x50
	[SerializeField]
	private bool autoDisable; // 0x51
	private bool refreshImageOnInitial; // 0x52
	private UISprite m_image; // 0x58
	private UITexture m_rawImage; // 0x60
	private UIVariable imageVariable; // 0x68

	// Methods

	// RVA: 0x2323768 Offset: 0x2323768 VA: 0x2323768 Slot: 6
	protected override void BindVariables() { }

	// RVA: 0x2323F6C Offset: 0x2323F6C VA: 0x2323F6C Slot: 7
	protected override void UnbindVariables() { }

	// RVA: 0x2323A04 Offset: 0x2323A04 VA: 0x2323A04
	private void RefreshImage() { }

	// RVA: 0x2324188 Offset: 0x2324188 VA: 0x2324188
	private void RefreshDisableStatus(UISprite img) { }

	// RVA: 0x2324288 Offset: 0x2324288 VA: 0x2324288
	private void Awake() { }

	// RVA: 0x2324374 Offset: 0x2324374 VA: 0x2324374
	public void .ctor() { }

	// RVA: 0x232440C Offset: 0x232440C VA: 0x232440C
	private static void .cctor() { }
}
