// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
internal class UGCModeSettingEditor : IUGCEditor<GOMNMIEHAGH> // TypeDefIndex: 33422
{

	// Fields
	private BNOIPMIBMLF m_OwnerGame; // 0x10

	// Methods

	// RVA: 0x593F624 Offset: 0x593F624 VA: 0x593F624
	public void .ctor(BNOIPMIBMLF ownerGame) { }

	// RVA: 0x593F658 Offset: 0x593F658 VA: 0x593F658 Slot: 4
	public bool LoadProject(byte[] projectDataBytes, OJPNCONCAAP version, EditorEntityData editorEntityData) { }

	// RVA: 0x593FA4C Offset: 0x593FA4C VA: 0x593FA4C Slot: 5
	public bool UnloadProject() { }

	// RVA: 0x593FAAC Offset: 0x593FAAC VA: 0x593FAAC Slot: 6
	public bool Export(out byte[] projectDataBytes, out GOMNMIEHAGH modeSetting, ref EditorMiscData miscData) { }

	// RVA: 0x593FBF0 Offset: 0x593FBF0 VA: 0x593FBF0 Slot: 7
	public bool CheckLegality(ref EditorMiscData miscData) { }

	// RVA: 0x593F940 Offset: 0x593F940 VA: 0x593F940
	private bool UpgradeProject(OJPNCONCAAP version, GOMNMIEHAGH data) { }

	// RVA: 0x593FC58 Offset: 0x593FC58 VA: 0x593FC58
	private bool UpgradeProjectToOB39(GOMNMIEHAGH data) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 33421
{

	// Fields
	public static readonly UGCModeSettingEditor.<>c <>9; // 0x0
	public static Predicate<FBCBHAHEPON> <>9__7_0; // 0x8

	// Methods

	// RVA: 0x593FFBC Offset: 0x593FFBC VA: 0x593FFBC
	private static void .cctor() { }

	// RVA: 0x5940020 Offset: 0x5940020 VA: 0x5940020
	public void .ctor() { }

	// RVA: 0x5940028 Offset: 0x5940028 VA: 0x5940028
	internal bool <UpgradeProjectToOB39>b__7_0(FBCBHAHEPON e) { }
}
