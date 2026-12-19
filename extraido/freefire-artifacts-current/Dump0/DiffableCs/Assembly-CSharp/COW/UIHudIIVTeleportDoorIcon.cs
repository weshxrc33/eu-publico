// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudIIVTeleportDoorIcon : MonoBehaviour // TypeDefIndex: 17161
{

	// Fields
	public UILabel TimeLabel; // 0x20
	public GameObject Countdown; // 0x28
	public UIGrid TagGrid; // 0x30
	public UILabel Destination; // 0x38
	public int EndTime; // 0x40
	public uint DoorConfigId; // 0x44
	public uint TargetDoorConfigId; // 0x48
	public OEHLIDJOLCA Action; // 0x4C
	private MutableString m_CountStr; // 0x50
	private byte m_CurPlayerTeamId; // 0x58
	private Dictionary<HMGPJFPFGNN, uint> m_TeammateTag; // 0x60

	// Methods

	// RVA: 0x21105FC Offset: 0x21105FC VA: 0x21105FC
	private void Start() { }

	// RVA: 0x21107C0 Offset: 0x21107C0 VA: 0x21107C0
	private void OnDestroy() { }

	// RVA: 0x2110900 Offset: 0x2110900 VA: 0x2110900
	private void OnEnable() { }

	// RVA: 0x2110978 Offset: 0x2110978 VA: 0x2110978
	private void Update() { }

	// RVA: 0x2110C40 Offset: 0x2110C40 VA: 0x2110C40
	public void SetData(uint doorConfigId, int endTime, uint targetDoorConfigId, OEHLIDJOLCA action) { }

	// RVA: 0x2110DA0 Offset: 0x2110DA0 VA: 0x2110DA0
	private void RefreshTeammateTag(LeaveIIVFloatingLandDoorChangeContext ctx) { }

	// RVA: 0x21113D8 Offset: 0x21113D8 VA: 0x21113D8
	private void RefreshTagPos() { }

	// RVA: 0x211167C Offset: 0x211167C VA: 0x211167C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17159
{

	// Fields
	public static readonly UIHudIIVTeleportDoorIcon.<>c <>9; // 0x0
	public static Comparison<UIHudIIVTeleportDoorIconTeammateTag> <>9__17_0; // 0x8

	// Methods

	// RVA: 0x2111708 Offset: 0x2111708 VA: 0x2111708
	private static void .cctor() { }

	// RVA: 0x211176C Offset: 0x211176C VA: 0x211176C
	public void .ctor() { }

	// RVA: 0x2111774 Offset: 0x2111774 VA: 0x2111774
	internal int <RefreshTagPos>b__17_0(UIHudIIVTeleportDoorIconTeammateTag a, UIHudIIVTeleportDoorIconTeammateTag b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 17160
{

	// Fields
	public HMGPJFPFGNN playerID; // 0x10
	public UIHudIIVTeleportDoorIcon <>4__this; // 0x28

	// Methods

	// RVA: 0x2111390 Offset: 0x2111390 VA: 0x2111390
	public void .ctor() { }

	// RVA: 0x21117A0 Offset: 0x21117A0 VA: 0x21117A0
	internal void <RefreshTeammateTag>b__0(uint uniqueID, ResourceID vfxResID, GameObject instance) { }
}
