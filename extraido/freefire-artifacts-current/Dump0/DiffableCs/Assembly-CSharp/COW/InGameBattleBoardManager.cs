// Dll : Assembly-CSharp.dll
// Namespace: COW
public class InGameBattleBoardManager : SingletonModule<InGameBattleBoardManager> // TypeDefIndex: 11554
{

	// Fields
	public ResourceID BATTLEBOARD_ANIM_FEMALE_LEFT; // 0x14
	public ResourceID BATTLEBOARD_ANIM_MALE_LEFT; // 0x18
	public ResourceID BATTLEBOARD_ANIM_FEMALE_RIGHT; // 0x1C
	public ResourceID BATTLEBOARD_ANIM_MALE_RIGHT; // 0x20
	private string m_CurMapName; // 0x28
	private Dictionary<int, List<InGameBattleBoardManager.InGameBattleBoardPathConfigDataItem>> m_InGameBattleBoardPosConfigDataDict; // 0x30

	// Methods

	// RVA: 0x49C5854 Offset: 0x49C5854 VA: 0x49C5854 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x49C590C Offset: 0x49C590C VA: 0x49C590C Slot: 7
	protected override void OnInit() { }

	// RVA: 0x49C5960 Offset: 0x49C5960 VA: 0x49C5960
	public bool CheckBattleBoardMatchMode() { }

	// RVA: 0x49C5AD8 Offset: 0x49C5AD8 VA: 0x49C5AD8
	private void InitInGameBattleBoardConfig(string mapName) { }

	// RVA: 0x49C682C Offset: 0x49C682C VA: 0x49C682C
	private Vector3 JsonData2Vector3(JsonData jsonArray) { }

	// RVA: 0x49C6CE4 Offset: 0x49C6CE4 VA: 0x49C6CE4
	private float JsonData2Float(JsonData jsonValue, float defaultValue = 0.004) { }

	// RVA: 0x49C6D9C Offset: 0x49C6D9C VA: 0x49C6D9C
	public bool GetBattleBoardTransformData(int zoneIndex, int teamIndex, out Vector3 position, out Vector3 rotation, out float boardScale) { }

	// RVA: 0x49C75F0 Offset: 0x49C75F0 VA: 0x49C75F0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum BoardShowType // TypeDefIndex: 11550
{

	// Fields
	public int value__; // 0x0
	public const InGameBattleBoardManager.BoardShowType BoardShowTypeNone = 0;
	public const InGameBattleBoardManager.BoardShowType BoardShowTypeSelf = 1;
	public const InGameBattleBoardManager.BoardShowType BoardShowTypeCompare = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum BoardShowCDNType // TypeDefIndex: 11551
{

	// Fields
	public int value__; // 0x0
	public const InGameBattleBoardManager.BoardShowCDNType SelfMvpBG = 1;
	public const InGameBattleBoardManager.BoardShowCDNType CompareMvpBG = 2;
	public const InGameBattleBoardManager.BoardShowCDNType AvatarCDNMaleLeft = 3;
	public const InGameBattleBoardManager.BoardShowCDNType AvatarCDNMaleRight = 4;
	public const InGameBattleBoardManager.BoardShowCDNType AvatarCDNFemaleLeft = 5;
	public const InGameBattleBoardManager.BoardShowCDNType AvatarCDNFemaleRight = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MVPContentType // TypeDefIndex: 11552
{

	// Fields
	public int value__; // 0x0
	public const InGameBattleBoardManager.MVPContentType MVP_CONTENT_KILL = 1;
	public const InGameBattleBoardManager.MVPContentType MVP_CONTENT_DAMAGE = 2;
	public const InGameBattleBoardManager.MVPContentType MVP_CONTENT_ASSIST = 3;
	public const InGameBattleBoardManager.MVPContentType MVP_CONTENT_REVIVE = 4;
	public const InGameBattleBoardManager.MVPContentType MVP_CONTENT_HEAL = 5;
	public const InGameBattleBoardManager.MVPContentType MVP_CONTENT_HEADSHOT = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class InGameBattleBoardPathConfigDataItem // TypeDefIndex: 11553
{

	// Fields
	public int ZoneIndex; // 0x10
	public int TeamIndex; // 0x14
	public Vector3 Position; // 0x18
	public Vector3 EulerAngles; // 0x24
	public float BoardScale; // 0x30

	// Methods

	// RVA: 0x49C6818 Offset: 0x49C6818 VA: 0x49C6818
	public void .ctor() { }
}
