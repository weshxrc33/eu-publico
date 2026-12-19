// Dll : Assembly-CSharp.dll
// Namespace: COW
public class OpenTweenTipsEvent : GEvent // TypeDefIndex: 27698
{

	// Fields
	public string message; // 0x10
	public string BroadcastKey; // 0x18
	public float duration; // 0x20
	public ResourceID iconRes; // 0x24
	public ResourceID effectRes; // 0x28
	public string textureRes; // 0x30
	public int customId; // 0x38
	public bool useUpIcon; // 0x3C
	public string activitySys; // 0x40
	public int depth; // 0x48
	public int YOffset; // 0x4C
	public bool useNewEffect; // 0x50
	public Vector2 uvInfo; // 0x54
	public bool hideIconIfInvalid; // 0x5C

	// Methods

	// RVA: 0x4EFA578 Offset: 0x4EFA578 VA: 0x4EFA578
	public void .ctor(string message, float duration, ResourceID iconRes, ResourceID effectRes, string textureRes, int customId = 0, bool useUpIcon = false, string actSys = "", int depth = 0, int yOffset = 0, bool useNewEffect = false, float uvx = 0, float uvy = 0) { }

	// RVA: 0x4EFA6DC Offset: 0x4EFA6DC VA: 0x4EFA6DC
	public void .ctor(string message, ResourceID iconRes, string actSys = "", int depth = 0, float dduration = 4) { }
}
