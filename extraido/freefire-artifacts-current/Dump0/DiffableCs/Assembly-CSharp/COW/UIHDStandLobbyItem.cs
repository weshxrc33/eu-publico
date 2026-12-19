// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHDStandLobbyItem : MonoBehaviour // TypeDefIndex: 16878
{

	// Fields
	[SerializeField]
	private UIHDStandLobbyItem.EHDStandLobbyItemType m_Type; // 0x20
	private bool m_IsInTeam; // 0x24
	private bool m_IsClickSelf; // 0x25
	private float m_DeltaTime; // 0x28
	private Vector2 m_ClickPos; // 0x2C
	private float m_DpiFactor; // 0x34
	private const float IPHONE_DPI = 326;
	private UIHDStandLobbyManager m_Manager; // 0x38

	// Methods

	// RVA: 0x1F7C964 Offset: 0x1F7C964 VA: 0x1F7C964
	private void Start() { }

	// RVA: 0x1F7CC60 Offset: 0x1F7CC60 VA: 0x1F7CC60
	private void OnDestroy() { }

	// RVA: 0x1F7CDFC Offset: 0x1F7CDFC VA: 0x1F7CDFC
	private void Update() { }

	// RVA: 0x1F7D09C Offset: 0x1F7D09C VA: 0x1F7D09C
	public static bool IsOverGUIElements(Vector2 screenPosition) { }

	// RVA: 0x1F7D1A8 Offset: 0x1F7D1A8 VA: 0x1F7D1A8
	private bool CheckIsTouchSelf(Vector2 touchPos) { }

	// RVA: 0x1F7D54C Offset: 0x1F7D54C VA: 0x1F7D54C
	private void OnClickItem() { }

	// RVA: 0x1F7DC0C Offset: 0x1F7DC0C VA: 0x1F7DC0C
	private void OnLobbyGroupEnter(bool flag) { }

	// RVA: 0x1F7DC78 Offset: 0x1F7DC78 VA: 0x1F7DC78
	private void OnGroupQuit() { }

	// RVA: 0x1F7DCD8 Offset: 0x1F7DCD8 VA: 0x1F7DCD8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EHDStandLobbyItemType // TypeDefIndex: 16877
{

	// Fields
	public int value__; // 0x0
	public const UIHDStandLobbyItem.EHDStandLobbyItemType None = 0;
	public const UIHDStandLobbyItem.EHDStandLobbyItemType EP = 1;
	public const UIHDStandLobbyItem.EHDStandLobbyItemType WeaponRack = 2;
	public const UIHDStandLobbyItem.EHDStandLobbyItemType Vehicle = 3;
	public const UIHDStandLobbyItem.EHDStandLobbyItemType IceWall = 4;
	public const UIHDStandLobbyItem.EHDStandLobbyItemType Skyboard = 5;
	public const UIHDStandLobbyItem.EHDStandLobbyItemType IPMusic = 6;
}
