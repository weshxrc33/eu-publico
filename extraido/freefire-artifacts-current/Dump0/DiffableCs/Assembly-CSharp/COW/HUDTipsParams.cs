// Dll : Assembly-CSharp.dll
// Namespace: COW
public class HUDTipsParams : GEvent // TypeDefIndex: 16596
{

	// Fields
	private ResourceID m_IconResID; // 0x10
	private string m_ShowString; // 0x18
	private float m_ShowDuration; // 0x20
	private int m_Depth; // 0x24
	private bool m_UseDepth; // 0x28

	// Properties
	public ResourceID IconResID { get; }
	public string ShowString { get; }
	public float ShowDuration { get; }
	public int Depth { get; }
	public bool UseDepth { get; }

	// Methods

	// RVA: 0x1E4C7D4 Offset: 0x1E4C7D4 VA: 0x1E4C7D4
	public ResourceID get_IconResID() { }

	// RVA: 0x1E4C77C Offset: 0x1E4C77C VA: 0x1E4C77C
	public string get_ShowString() { }

	// RVA: 0x1E4C8DC Offset: 0x1E4C8DC VA: 0x1E4C8DC
	public float get_ShowDuration() { }

	// RVA: 0x1E4C884 Offset: 0x1E4C884 VA: 0x1E4C884
	public int get_Depth() { }

	// RVA: 0x1E4C82C Offset: 0x1E4C82C VA: 0x1E4C82C
	public bool get_UseDepth() { }

	[IDTag(0)]
	// RVA: 0x1E4F370 Offset: 0x1E4F370 VA: 0x1E4F370
	public GEvent Reset(string showString, string iconName = "", float showDuration = 2, int depth = 50, bool useDepth = false) { }

	[IDTag(1)]
	// RVA: 0x1E4F4EC Offset: 0x1E4F4EC VA: 0x1E4F4EC
	public GEvent Reset(string showString, ResourceID iconResID, float showDuration = 2, int depth = 50, bool useDepth = false) { }

	// RVA: 0x1E4F5B0 Offset: 0x1E4F5B0 VA: 0x1E4F5B0
	public void .ctor() { }
}
