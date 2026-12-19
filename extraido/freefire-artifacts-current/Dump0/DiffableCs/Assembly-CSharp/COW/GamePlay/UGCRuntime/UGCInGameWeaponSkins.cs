// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public sealed class UGCInGameWeaponSkins // TypeDefIndex: 38451
{

	// Fields
	public const string SyncEntityID = "WSK";
	private readonly Dictionary<uint, uint> m_Skins; // 0x10
	private int m_Revision; // 0x18
	private int m_RequestRevision; // 0x1C
	private int m_RequestID; // 0x20
	private uint m_RequestWeapon; // 0x24
	private int m_RequestSkin; // 0x28
	private int m_EquipmentRequestID; // 0x2C
	private uint m_EquipmentWeapon; // 0x30
	private float m_RequestTime; // 0x34
	private float m_NextSendTime; // 0x38
	private const float RequestTimeout = 5;
	[CompilerGenerated]
	private Action Changed; // 0x40

	// Properties
	private bool IsRequestPending { get; }
	public bool IsPending { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FEAB34 Offset: 0x6FEAB34 VA: 0x6FEAB34
	public void add_Changed(Action value) { }

	[CompilerGenerated]
	// RVA: 0x6FEABD8 Offset: 0x6FEABD8 VA: 0x6FEABD8
	public void remove_Changed(Action value) { }

	// RVA: 0x6FEAC7C Offset: 0x6FEAC7C VA: 0x6FEAC7C
	private bool get_IsRequestPending() { }

	// RVA: 0x6FEAD10 Offset: 0x6FEAD10 VA: 0x6FEAD10
	public bool get_IsPending() { }

	// RVA: 0x6FEADE4 Offset: 0x6FEADE4 VA: 0x6FEADE4
	public bool IsConfirmed(uint weaponID) { }

	// RVA: 0x6FEAE8C Offset: 0x6FEAE8C VA: 0x6FEAE8C
	public uint Get(uint weaponID) { }

	// RVA: 0x6FEAF58 Offset: 0x6FEAF58 VA: 0x6FEAF58
	public void InvalidateConfirmed() { }

	// RVA: 0x6FEB018 Offset: 0x6FEB018 VA: 0x6FEB018
	public static bool IsAvailable(uint weaponID, uint skinID) { }

	// RVA: 0x6FEB18C Offset: 0x6FEB18C VA: 0x6FEB18C
	public void EnsureConfirmed(uint weaponID, bool refresh = false) { }

	// RVA: 0x6FEB2C4 Offset: 0x6FEB2C4 VA: 0x6FEB2C4
	private void ExpireRequest() { }

	// RVA: 0x6FEB7B0 Offset: 0x6FEB7B0 VA: 0x6FEB7B0
	public bool Equip(uint weaponID, uint skinID) { }

	// RVA: 0x6FEB364 Offset: 0x6FEB364 VA: 0x6FEB364
	private bool Send(uint weaponID, int skinID) { }

	// RVA: 0x6FEB920 Offset: 0x6FEB920 VA: 0x6FEB920
	private static FGKOEGNKFBE IntParam(int value) { }

	// RVA: 0x6FEB9CC Offset: 0x6FEB9CC VA: 0x6FEB9CC
	public void ApplyConfirmed(List<FGKOEGNKFBE> values) { }

	// RVA: 0x6FEBE68 Offset: 0x6FEBE68 VA: 0x6FEBE68
	public void Reset() { }

	// RVA: 0x6FEBF2C Offset: 0x6FEBF2C VA: 0x6FEBF2C
	public void .ctor() { }
}
