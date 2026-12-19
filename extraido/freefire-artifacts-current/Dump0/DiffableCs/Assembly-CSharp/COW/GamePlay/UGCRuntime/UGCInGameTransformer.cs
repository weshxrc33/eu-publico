// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public sealed class UGCInGameTransformer // TypeDefIndex: 38450
{

	// Fields
	public const string SyncEntityID = "WTR";
	private uint m_ID; // 0x10
	private bool m_Initialized; // 0x14
	private bool m_Confirmed; // 0x15
	private bool m_Pending; // 0x16
	private bool m_EquipmentRequest; // 0x17
	private uint m_RequestedID; // 0x18
	private float m_LastInitialAttempt; // 0x1C
	[CompilerGenerated]
	private Action Changed; // 0x20

	// Properties
	public uint ID { get; }
	public bool IsPending { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FE98CC Offset: 0x6FE98CC VA: 0x6FE98CC
	public void add_Changed(Action value) { }

	[CompilerGenerated]
	// RVA: 0x6FE9970 Offset: 0x6FE9970 VA: 0x6FE9970
	public void remove_Changed(Action value) { }

	// RVA: 0x6FE9A14 Offset: 0x6FE9A14 VA: 0x6FE9A14
	public uint get_ID() { }

	// RVA: 0x6FE9C28 Offset: 0x6FE9C28 VA: 0x6FE9C28
	public bool get_IsPending() { }

	// RVA: 0x6FE9C88 Offset: 0x6FE9C88 VA: 0x6FE9C88
	public static bool IsSupportedInGame(uint id) { }

	// RVA: 0x6FE9D84 Offset: 0x6FE9D84 VA: 0x6FE9D84
	public static bool IsAvailable(uint id) { }

	// RVA: 0x6FE9A7C Offset: 0x6FE9A7C VA: 0x6FE9A7C
	private void Initialize() { }

	// RVA: 0x6FE9EB8 Offset: 0x6FE9EB8 VA: 0x6FE9EB8
	public void EnsureInitialSync() { }

	// RVA: 0x6FEA39C Offset: 0x6FEA39C VA: 0x6FEA39C
	public bool Equip(uint id) { }

	// RVA: 0x6FEA04C Offset: 0x6FEA04C VA: 0x6FEA04C
	private bool Send(uint id, bool equipmentRequest = false) { }

	// RVA: 0x6FEA828 Offset: 0x6FEA828 VA: 0x6FEA828
	public void ApplyConfirmed(List<uint> ids) { }

	// RVA: 0x6FEAAB4 Offset: 0x6FEAAB4 VA: 0x6FEAAB4
	public void Reset() { }

	// RVA: 0x6FEAB24 Offset: 0x6FEAB24 VA: 0x6FEAB24
	public void .ctor() { }
}
