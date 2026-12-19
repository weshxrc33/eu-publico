// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class MapContentAreaNameItem : MonoBehaviour // TypeDefIndex: 18006
{

	// Fields
	private static readonly Color m_FontColorLight; // 0x0
	private static readonly Color m_FontOutlineLight; // 0x10
	private static readonly Color m_FontColorDark; // 0x20
	private static readonly Color m_FontOutlineDark; // 0x30
	public string MapNameID; // 0x20
	public UILabel NameLabel; // 0x28
	public UISprite MainBgSprite; // 0x30
	public UISprite SideBgSprite; // 0x38
	public GameObject BgContainer; // 0x40
	public UISprite CoinSprite; // 0x48
	public UILabel CoinCountLabel; // 0x50
	public UISprite BgSprite; // 0x58
	private Vector3 m_MapLocalPos; // 0x60
	private byte m_FontColor; // 0x6C
	private int m_OriginBGRightAnchorAbs; // 0x70
	private UIHudMapContentAreaNamesView m_OwnerView; // 0x78

	// Methods

	// RVA: 0x254C8D4 Offset: 0x254C8D4 VA: 0x254C8D4
	public void Init(UIHudMapContentAreaNamesView view) { }

	// RVA: 0x254C9D4 Offset: 0x254C9D4 VA: 0x254C9D4
	private void BindFFIngameHudSprites() { }

	// RVA: 0x254CD84 Offset: 0x254CD84 VA: 0x254CD84
	public void RefreshPOIDisplayInfo() { }

	// RVA: 0x254CCFC Offset: 0x254CCFC VA: 0x254CCFC
	public void HidePOIDisplayInfo() { }

	// RVA: 0x254CFEC Offset: 0x254CFEC VA: 0x254CFEC
	public void SetFontColorBySafeZone(SafeZone safeZone) { }

	// RVA: 0x254D2E8 Offset: 0x254D2E8 VA: 0x254D2E8
	public void .ctor() { }

	// RVA: 0x254D2F0 Offset: 0x254D2F0 VA: 0x254D2F0
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum FontColor // TypeDefIndex: 18005
{

	// Fields
	public byte value__; // 0x0
	public const MapContentAreaNameItem.FontColor None = 0;
	public const MapContentAreaNameItem.FontColor Normal = 1;
	public const MapContentAreaNameItem.FontColor OnWhiteBg = 2;
	public const MapContentAreaNameItem.FontColor OnBlueBg = 3;
}
