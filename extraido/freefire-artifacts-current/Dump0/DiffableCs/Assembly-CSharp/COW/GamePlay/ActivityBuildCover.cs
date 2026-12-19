// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
[DisallowMultipleComponent]
public class ActivityBuildCover : MonoBehaviour // TypeDefIndex: 35217
{

	// Fields
	[Min(0)]
	[Tooltip("World-space distance from the activity building root that starts fading out the cover.")]
	public float FadeOutRange; // 0x20
	[Min(0)]
	[Tooltip("Distance that starts fading in the cover. Must be greater than FadeOutRange.")]
	public float FadeInRange; // 0x24
	[Min(0)]
	[Tooltip("Seconds for a full alpha transition between 0 and 1. Zero switches immediately.")]
	public float FadeDuration; // 0x28
	private static readonly int ICNLOFGIDKC; // 0x0
	private static readonly int INGKAOHLEHH; // 0x4
	private static readonly int GEAFKGPALBB; // 0x8
	private static readonly int NAPMPHMLMCB; // 0xC
	private static readonly int JIIEEHLIHPP; // 0x10
	private readonly List<Material> NJNKNCHPHCB; // 0x30
	private Renderer[] AEDMONAKKAA; // 0x38
	private MaterialPropertyBlock DEEJLHKILFO; // 0x40

	// Methods

	// RVA: 0x61D7B50 Offset: 0x61D7B50 VA: 0x61D7B50
	public void SetAlpha(float NFFDEDHADGN) { }

	// RVA: 0x61D81AC Offset: 0x61D81AC VA: 0x61D81AC
	private void OnDestroy() { }

	// RVA: 0x61D83BC Offset: 0x61D83BC VA: 0x61D83BC
	public void .ctor() { }

	// RVA: 0x61D845C Offset: 0x61D845C VA: 0x61D845C
	private static void .cctor() { }
}
