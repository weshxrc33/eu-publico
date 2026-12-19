// Dll : Assembly-CSharp.dll
// Namespace: ReactUI
[AddComponentMenu("ReactUI/UI/Bind/Variable Bind Image")]
public sealed class UIVariableBindImage : UIVariableBind // TypeDefIndex: 2507
{

	// Fields
	public List<UIAtlas> MultiUIAtlas; // 0x40
	[SerializeField]
	[VariableName]
	private string spriteBind; // 0x48
	[SerializeField]
	[VariableName]
	private string fillAmountBind; // 0x50
	[SerializeField]
	private UIVariableBindImage.EFitSizeType autoFitSizeType; // 0x58
	[SerializeField]
	private int autoFitMaxWidth; // 0x5C
	[SerializeField]
	private int autoFitMaxHeight; // 0x60
	[SerializeField]
	private bool autoDisable; // 0x64
	private bool refreshImageOnInitial; // 0x65
	private UISprite m_image; // 0x68
	private UITexture m_rawImage; // 0x70
	private UINetworkTexture m_networkTexture; // 0x78
	private UIVariable imageVariable; // 0x80
	private UIVariable fillAmountVariable; // 0x88
	private UIAtlas m_defaultAtlas; // 0x90
	private Action m_spriteLoadedCallback; // 0x98
	private Action<UIAtlas, string> m_spriteNameLoadedCallback; // 0xA0
	private bool m_lastSpriteIsResourceID; // 0xA8
	private string m_lastSpriteName; // 0xB0
	private ResourceID m_lastSpriteResourceID; // 0xB8
	private static string S_ItemIconPrefix; // 0x0

	// Methods

	// RVA: 0x2321828 Offset: 0x2321828 VA: 0x2321828 Slot: 6
	protected override void BindVariables() { }

	// RVA: 0x2322898 Offset: 0x2322898 VA: 0x2322898 Slot: 7
	protected override void UnbindVariables() { }

	// RVA: 0x2322C4C Offset: 0x2322C4C VA: 0x2322C4C
	private void autoSize() { }

	// RVA: 0x2322EF4 Offset: 0x2322EF4 VA: 0x2322EF4
	private void onSpriteLoaded() { }

	// RVA: 0x23230A8 Offset: 0x23230A8 VA: 0x23230A8
	private void onSpriteNameLoaded(UIAtlas atlasData, string spriteName) { }

	// RVA: 0x2321CA8 Offset: 0x2321CA8 VA: 0x2321CA8
	private void RefreshImage() { }

	// RVA: 0x23227A0 Offset: 0x23227A0 VA: 0x23227A0
	private void RefreshFillAmount() { }

	// RVA: 0x2322FA8 Offset: 0x2322FA8 VA: 0x2322FA8
	private void RefreshDisableStatus(UISprite img) { }

	// RVA: 0x23232B8 Offset: 0x23232B8 VA: 0x23232B8
	private void Awake() { }

	// RVA: 0x23233B0 Offset: 0x23233B0 VA: 0x23233B0
	private void OnEnable() { }

	// RVA: 0x2323490 Offset: 0x2323490 VA: 0x2323490
	public void .ctor() { }

	// RVA: 0x232358C Offset: 0x232358C VA: 0x232358C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x23235F8 Offset: 0x23235F8 VA: 0x23235F8
	private void <RefreshImage>b__26_0(bool succ, bool isReloaded, Texture2D tex) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EFitSizeType // TypeDefIndex: 2506
{

	// Fields
	public int value__; // 0x0
	public const UIVariableBindImage.EFitSizeType none = 0;
	public const UIVariableBindImage.EFitSizeType nativeSize = 1;
	public const UIVariableBindImage.EFitSizeType widthHeight = 2;
	public const UIVariableBindImage.EFitSizeType UGCIconAdapt = 3;
}
