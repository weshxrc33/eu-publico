// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class AvatarInvisbleDataManager : SingletonModule<AvatarInvisbleDataManager> // TypeDefIndex: 14637
{

	// Fields
	private Dictionary<uint, AvatarInvisbleData> m_Data; // 0x18
	private Dictionary<uint, AvatarInvisbleData> m_OriginalIPAvatarKeyMap; // 0x20

	// Methods

	// RVA: 0x1676D1C Offset: 0x1676D1C VA: 0x1676D1C Slot: 7
	protected override void OnInit() { }

	// RVA: 0x1676FD0 Offset: 0x1676FD0 VA: 0x1676FD0 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x1677024 Offset: 0x1677024 VA: 0x1677024
	public AvatarInvisbleData GetAvatarInvisbleData(uint id) { }

	// RVA: 0x16770E0 Offset: 0x16770E0 VA: 0x16770E0
	public List<AvatarInvisbleData> GetAllData() { }

	// RVA: 0x1677184 Offset: 0x1677184 VA: 0x1677184
	public Nullable<uint> GetMappedAvatar(uint avatarId) { }

	// RVA: 0x16772C4 Offset: 0x16772C4 VA: 0x16772C4
	public uint GetAvatarChipIDByAvatarId(uint avatarId) { }

	// RVA: 0x16773A4 Offset: 0x16773A4 VA: 0x16773A4
	public void .ctor() { }
}
