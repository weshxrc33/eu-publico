// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelPlayGamesService : UIBaseModel // TypeDefIndex: 26775
{

	// Fields
	[CompilerGenerated]
	private string <PGSPlayerId>k__BackingField; // 0x20

	// Properties
	public string PGSPlayerId { get; set; }

	// Methods

	// RVA: 0x4BD75D8 Offset: 0x4BD75D8 VA: 0x4BD75D8 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4BD7638 Offset: 0x4BD7638 VA: 0x4BD7638 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x4BD76A8 Offset: 0x4BD76A8 VA: 0x4BD76A8 Slot: 9
	public override void Logout(object[] data) { }

	[CompilerGenerated]
	// RVA: 0x4BD7718 Offset: 0x4BD7718 VA: 0x4BD7718
	public string get_PGSPlayerId() { }

	[CompilerGenerated]
	// RVA: 0x4BD7720 Offset: 0x4BD7720 VA: 0x4BD7720
	private void set_PGSPlayerId(string value) { }

	// RVA: 0x4BD7728 Offset: 0x4BD7728 VA: 0x4BD7728
	public string GetPGSPlayerId() { }

	// RVA: 0x4BD77D0 Offset: 0x4BD77D0 VA: 0x4BD77D0
	public void AfterPlayerLogin() { }

	// RVA: 0x4BD782C Offset: 0x4BD782C VA: 0x4BD782C
	public void AfterPGSManualSignIn() { }

	// RVA: 0x4BD7888 Offset: 0x4BD7888 VA: 0x4BD7888
	public void OnAchievementsUpdate(GooglePlayAchievementUpdateNtf ntf) { }

	// RVA: 0x4BD78E4 Offset: 0x4BD78E4 VA: 0x4BD78E4
	public void WriteSessionToPGS(Action onFinish) { }

	// RVA: 0x4BD7AC0 Offset: 0x4BD7AC0 VA: 0x4BD7AC0
	public void .ctor() { }

	// RVA: 0x4BD7AC8 Offset: 0x4BD7AC8 VA: 0x4BD7AC8
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x4BD7AD0 Offset: 0x4BD7AD0 VA: 0x4BD7AD0
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_0 // TypeDefIndex: 26774
{

	// Fields
	public UIModelLogin modelLogin; // 0x10
	public Action onFinish; // 0x18

	// Methods

	// RVA: 0x4BD7AB8 Offset: 0x4BD7AB8 VA: 0x4BD7AB8
	public void .ctor() { }

	// RVA: 0x4BD7AD8 Offset: 0x4BD7AD8 VA: 0x4BD7AD8
	internal void <WriteSessionToPGS>b__0(string str) { }
}
