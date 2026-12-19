// Dll : UnityEngine.GameCenterModule.dll
// Namespace: UnityEngine.SocialPlatforms.Impl
public class AchievementDescription : IAchievementDescription // TypeDefIndex: 44310
{

	// Fields
	private string m_Title; // 0x10
	private Texture2D m_Image; // 0x18
	private string m_AchievedDescription; // 0x20
	private string m_UnachievedDescription; // 0x28
	private bool m_Hidden; // 0x30
	private int m_Points; // 0x34
	[CompilerGenerated]
	[DebuggerBrowsable]
	private string <id>k__BackingField; // 0x38

	// Properties
	public string id { get; set; }
	public string title { get; }
	public string achievedDescription { get; }
	public string unachievedDescription { get; }
	public bool hidden { get; }
	public int points { get; }

	// Methods

	// RVA: 0x8DD13B4 Offset: 0x8DD13B4 VA: 0x8DD13B4
	public void .ctor(string id, string title, Texture2D image, string achievedDescription, string unachievedDescription, bool hidden, int points) { }

	// RVA: 0x8DD1464 Offset: 0x8DD1464 VA: 0x8DD1464 Slot: 3
	public override string ToString() { }

	// RVA: 0x8DD16C4 Offset: 0x8DD16C4 VA: 0x8DD16C4
	public void SetImage(Texture2D image) { }

	[CompilerGenerated]
	// RVA: 0x8DD16CC Offset: 0x8DD16CC VA: 0x8DD16CC Slot: 4
	public string get_id() { }

	[CompilerGenerated]
	// RVA: 0x8DD16D4 Offset: 0x8DD16D4 VA: 0x8DD16D4 Slot: 5
	public void set_id(string value) { }

	// RVA: 0x8DD169C Offset: 0x8DD169C VA: 0x8DD169C Slot: 6
	public string get_title() { }

	// RVA: 0x8DD16A4 Offset: 0x8DD16A4 VA: 0x8DD16A4 Slot: 7
	public string get_achievedDescription() { }

	// RVA: 0x8DD16AC Offset: 0x8DD16AC VA: 0x8DD16AC Slot: 8
	public string get_unachievedDescription() { }

	// RVA: 0x8DD16BC Offset: 0x8DD16BC VA: 0x8DD16BC Slot: 9
	public bool get_hidden() { }

	// RVA: 0x8DD16B4 Offset: 0x8DD16B4 VA: 0x8DD16B4 Slot: 10
	public int get_points() { }
}
