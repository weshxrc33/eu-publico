// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCFootballRepItem // TypeDefIndex: 13982
{

	// Fields
	public const int PROP_ID_RADIUS = -99000;
	public const int PROP_ID_ROLLINGFRICTIONCOEFF = -99001;
	public const int PROP_ID_ROLLINGFRICTIONCOEFF_RUSHING = -99002;
	public const int PROP_ID_SHOOTANGLEMIN = -99003;
	public const int PROP_ID_HIGHSHOOTANGLEMIN = -99004;
	public const int PROP_ID_HIDETIME = -99005;
	public const int PROP_ID_SHOOTANGLEMAX = -99006;
	public const int PROP_ID_INITPOS = -99007;
	private UGCEntityDataStore _repDataMgr; // 0x10
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x18

	// Properties
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FCDF7C Offset: 0x6FCDF7C VA: 0x6FCDF7C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6FCDF84 Offset: 0x6FCDF84 VA: 0x6FCDF84
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6FCDF8C Offset: 0x6FCDF8C VA: 0x6FCDF8C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6FCE0A0 Offset: 0x6FCE0A0 VA: 0x6FCE0A0
	public void OnDestroy() { }

	// RVA: 0x6FCE184 Offset: 0x6FCE184 VA: 0x6FCE184
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
