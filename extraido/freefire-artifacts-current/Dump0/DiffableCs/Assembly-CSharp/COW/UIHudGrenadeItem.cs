// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudGrenadeItem : MonoBehaviour // TypeDefIndex: 24449
{

	// Fields
	public UISprite ItemNormalBG; // 0x20
	public UISprite ItemSelectBG; // 0x28
	public UISprite ItemTxtBG; // 0x30
	public UILabel ItemTxt; // 0x38
	public UISprite ItemInfinityIcon; // 0x40
	public UISprite ItemDisable; // 0x48
	public GameObject ItemDisableUse; // 0x50
	public float StartAngle1; // 0x58
	public float EndAngle1; // 0x5C
	public float StartAngle2; // 0x60
	public float EndAngle2; // 0x64
	private Color m_SelectedColor; // 0x68
	private Color m_EmptyColor; // 0x78
	private GrenadeTypeSettingData m_ConfigData; // 0x88
	private MedkitRouletteEnum m_CurState; // 0x90
	private bool m_IsSelect; // 0x94
	private uint m_ItemID; // 0x98
	private uint m_FixedItemID; // 0x9C
	private int m_Index; // 0xA0

	// Methods

	// RVA: 0x43BD2F0 Offset: 0x43BD2F0 VA: 0x43BD2F0
	public void OnInitUI(int index) { }

	// RVA: 0x43BD67C Offset: 0x43BD67C VA: 0x43BD67C
	private void SetGameObjectActive(GameObject go, bool flag) { }

	// RVA: 0x43BD720 Offset: 0x43BD720 VA: 0x43BD720
	public void SetConfigData(uint itemID, ResourceID overrideIcon, bool isFixed = false) { }

	// RVA: 0x43BE018 Offset: 0x43BE018 VA: 0x43BE018
	public string GetCountTxtByItemTypeAndCount(uint itemID, int count) { }

	// RVA: 0x43BD3C8 Offset: 0x43BD3C8 VA: 0x43BD3C8
	public void SetState(MedkitRouletteEnum state) { }

	// RVA: 0x43BE280 Offset: 0x43BE280 VA: 0x43BE280
	public void SetSelectState(bool isSelect) { }

	// RVA: 0x43BE380 Offset: 0x43BE380 VA: 0x43BE380
	public void SendGrenadeRequest() { }

	// RVA: 0x43BE710 Offset: 0x43BE710 VA: 0x43BE710
	public bool isHasItem() { }

	// RVA: 0x43BE168 Offset: 0x43BE168 VA: 0x43BE168
	private void RefreshInfinityIcon() { }

	// RVA: 0x43BEB68 Offset: 0x43BEB68 VA: 0x43BEB68
	public void ForceRefreshInfityIcon() { }

	// RVA: 0x43BE828 Offset: 0x43BE828 VA: 0x43BE828
	protected bool IsInfiniteIceWall() { }

	// RVA: 0x43BE9E4 Offset: 0x43BE9E4 VA: 0x43BE9E4
	private bool IsUnlimitedThrowables() { }

	// RVA: 0x43BEC30 Offset: 0x43BEC30 VA: 0x43BEC30
	private void Update() { }

	// RVA: 0x43BECCC Offset: 0x43BECCC VA: 0x43BECCC
	private void UpdateDisableUseState() { }

	// RVA: 0x43BED40 Offset: 0x43BED40 VA: 0x43BED40
	public bool IsDisableUse() { }

	// RVA: 0x43BEED8 Offset: 0x43BEED8 VA: 0x43BEED8
	public void .ctor() { }
}
