// Dll : Assembly-CSharp.dll
// Namespace: ReactUI
[AddComponentMenu("ReactUI/UI/Bind/Variable Bind Sprite With Resource Name")]
public sealed class UIVariableBindSpriteResource : UIVariableBind // TypeDefIndex: 2519
{

	// Fields
	[VariableName]
	[SerializeField()]
	private string spriteBind; // 0x40
	[SerializeField]
	[VariableName]
	private string fillAmountBind; // 0x48
	[SerializeField]
	private UIVariableBindSpriteResource.EFitSizeType autoFitSizeType; // 0x50
	[SerializeField]
	private int autoFitMaxWidth; // 0x54
	[SerializeField]
	private int autoFitMaxHeight; // 0x58
	[SerializeField]
	private bool autoDisable; // 0x5C
	private bool refreshImageOnInitial; // 0x5D
	private UISprite m_image; // 0x60
	private UIVariable imageVariable; // 0x68
	private UIVariable fillAmountVariable; // 0x70
	private UIAtlas m_defaultAtlas; // 0x78

	// Methods

	// RVA: 0x2328E40 Offset: 0x2328E40 VA: 0x2328E40 Slot: 6
	protected override void BindVariables() { }

	// RVA: 0x2329718 Offset: 0x2329718 VA: 0x2329718 Slot: 7
	protected override void UnbindVariables() { }

	// RVA: 0x23292C0 Offset: 0x23292C0 VA: 0x23292C0
	private void RefreshImage() { }

	// RVA: 0x2329620 Offset: 0x2329620 VA: 0x2329620
	private void RefreshFillAmount() { }

	// RVA: 0x2329ACC Offset: 0x2329ACC VA: 0x2329ACC
	private void RefreshDisableStatus(UISprite img) { }

	// RVA: 0x2329BCC Offset: 0x2329BCC VA: 0x2329BCC
	private void Awake() { }

	// RVA: 0x2329CB8 Offset: 0x2329CB8 VA: 0x2329CB8
	private void OnEnable() { }

	// RVA: 0x2329D8C Offset: 0x2329D8C VA: 0x2329D8C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EFitSizeType // TypeDefIndex: 2518
{

	// Fields
	public int value__; // 0x0
	public const UIVariableBindSpriteResource.EFitSizeType none = 0;
	public const UIVariableBindSpriteResource.EFitSizeType nativeSize = 1;
	public const UIVariableBindSpriteResource.EFitSizeType widthHeight = 2;
}
