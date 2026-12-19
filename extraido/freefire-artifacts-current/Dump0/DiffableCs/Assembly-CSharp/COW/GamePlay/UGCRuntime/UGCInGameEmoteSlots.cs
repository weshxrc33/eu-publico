// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public sealed class UGCInGameEmoteSlots // TypeDefIndex: 38449
{

	// Fields
	public const string SyncEntityID = "WEM";
	public const int TotalSlots = 12;
	private readonly Dictionary<uint, uint> m_Slots; // 0x10
	private bool m_Initialized; // 0x18
	private bool m_HasConfirmedSnapshot; // 0x19
	private float m_InitialSyncAttemptTime; // 0x1C
	private float m_RequestTime; // 0x20
	private const float RequestTimeout = 5;
	private readonly Queue<UGCInGameEmoteSlots.EquipmentRequest> m_Requests; // 0x28
	[CompilerGenerated]
	private Action Changed; // 0x30

	// Properties
	public static UGCModuleCollection CurrentModule { get; }
	public static bool HasBPSlots { get; }
	private bool IsRequestPending { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FE7418 Offset: 0x6FE7418 VA: 0x6FE7418
	public void add_Changed(Action value) { }

	[CompilerGenerated]
	// RVA: 0x6FE74BC Offset: 0x6FE74BC VA: 0x6FE74BC
	public void remove_Changed(Action value) { }

	// RVA: 0x6FE7560 Offset: 0x6FE7560 VA: 0x6FE7560
	public static UGCModuleCollection get_CurrentModule() { }

	// RVA: 0x6FE773C Offset: 0x6FE773C VA: 0x6FE773C
	public static Dictionary<uint, uint> GetCurrentSlots() { }

	// RVA: 0x6FE7A88 Offset: 0x6FE7A88 VA: 0x6FE7A88
	public static bool get_HasBPSlots() { }

	// RVA: 0x6FE7C80 Offset: 0x6FE7C80 VA: 0x6FE7C80
	public static bool IsSlotUnlocked(uint slot) { }

	// RVA: 0x6FE7D60 Offset: 0x6FE7D60 VA: 0x6FE7D60
	public static bool IsSupportedInGame(uint id) { }

	// RVA: 0x6FE7F64 Offset: 0x6FE7F64 VA: 0x6FE7F64
	public static bool IsOwned(uint id) { }

	// RVA: 0x6FE8088 Offset: 0x6FE8088 VA: 0x6FE8088
	public static bool IsAvailable(uint id) { }

	// RVA: 0x6FE8158 Offset: 0x6FE8158 VA: 0x6FE8158
	private void Initialize() { }

	// RVA: 0x6FE8410 Offset: 0x6FE8410 VA: 0x6FE8410
	public Dictionary<uint, uint> Snapshot() { }

	// RVA: 0x6FE84DC Offset: 0x6FE84DC VA: 0x6FE84DC
	public uint Get(uint slot) { }

	// RVA: 0x6FE85A8 Offset: 0x6FE85A8 VA: 0x6FE85A8
	public uint Find(uint id) { }

	// RVA: 0x6FE781C Offset: 0x6FE781C VA: 0x6FE781C
	public void EnsureInitialSync() { }

	// RVA: 0x6FE8AF0 Offset: 0x6FE8AF0 VA: 0x6FE8AF0
	private bool get_IsRequestPending() { }

	// RVA: 0x6FE8B84 Offset: 0x6FE8B84 VA: 0x6FE8B84
	public bool Equip(uint slot, uint id, bool fromDrag = false) { }

	// RVA: 0x6FE8774 Offset: 0x6FE8774 VA: 0x6FE8774
	private bool SendSnapshot(Dictionary<uint, uint> slots, UGCInGameEmoteSlots.EquipmentRequest request) { }

	// RVA: 0x6FE917C Offset: 0x6FE917C VA: 0x6FE917C
	public void ApplyConfirmed(List<uint> slots, List<uint> ids) { }

	// RVA: 0x6FE970C Offset: 0x6FE970C VA: 0x6FE970C
	public void Reset() { }

	// RVA: 0x6FE97DC Offset: 0x6FE97DC VA: 0x6FE97DC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class EquipmentRequest // TypeDefIndex: 38448
{

	// Fields
	public uint Slot; // 0x10
	public uint ID; // 0x14
	public bool FromDrag; // 0x18

	// Methods

	// RVA: 0x6FE98C4 Offset: 0x6FE98C4 VA: 0x6FE98C4
	public void .ctor() { }
}
