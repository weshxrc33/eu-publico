// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCTutorialRestrictionManager // TypeDefIndex: 33240
{

	// Fields
	private static readonly HashSet<string> s_KnownRestrictions; // 0x0
	private HashSet<string> m_HideRestrictions; // 0x10
	private HashSet<string> m_DisableRestrictions; // 0x18
	private bool m_IsActive; // 0x20

	// Properties
	public bool IsActive { get; }

	// Methods

	// RVA: 0x58D2C88 Offset: 0x58D2C88 VA: 0x58D2C88
	public bool get_IsActive() { }

	// RVA: 0x58D2CE8 Offset: 0x58D2CE8 VA: 0x58D2CE8
	public void Init() { }

	// RVA: 0x58D2E54 Offset: 0x58D2E54 VA: 0x58D2E54
	public void Dispose() { }

	// RVA: 0x58D3084 Offset: 0x58D3084 VA: 0x58D3084
	public void ApplyRestrictions(UGCTutorialRestrictionData data) { }

	// RVA: 0x58D2F5C Offset: 0x58D2F5C VA: 0x58D2F5C
	public void ClearRestrictions() { }

	// RVA: 0x58D37C4 Offset: 0x58D37C4 VA: 0x58D37C4
	public bool IsHidden(string type) { }

	// RVA: 0x58D388C Offset: 0x58D388C VA: 0x58D388C
	public bool IsDisabled(string type) { }

	// RVA: 0x58D3954 Offset: 0x58D3954 VA: 0x58D3954
	public static bool IsKnownRestrictionType(string name) { }

	// RVA: 0x58D33CC Offset: 0x58D33CC VA: 0x58D33CC
	private static void ParseRestrictionList(List<string> source, HashSet<string> dest) { }

	// RVA: 0x58D35F8 Offset: 0x58D35F8 VA: 0x58D35F8
	private void NotifyRestrictionChanged() { }

	// RVA: 0x58D3A34 Offset: 0x58D3A34 VA: 0x58D3A34
	public void .ctor() { }

	// RVA: 0x58D3A3C Offset: 0x58D3A3C VA: 0x58D3A3C
	private static void .cctor() { }
}
