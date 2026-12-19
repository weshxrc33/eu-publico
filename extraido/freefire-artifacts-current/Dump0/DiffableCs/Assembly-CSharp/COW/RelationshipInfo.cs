// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RelationshipInfo // TypeDefIndex: 26908
{

	// Fields
	public int OldIntimacy; // 0x10
	[CompilerGenerated]
	private IntimacyState <IntimcyState>k__BackingField; // 0x18
	private uint m_DelayCall; // 0x20

	// Properties
	public EFriend.SpecialFriendState CurrentRelationshipState { get; set; }
	public bool Visible { get; set; }
	public IntimacyState IntimcyState { get; set; }
	public FriendAccountInfo CurrentTargetFriend { get; set; }

	// Methods

	// RVA: 0x4C38E48 Offset: 0x4C38E48 VA: 0x4C38E48
	public EFriend.SpecialFriendState get_CurrentRelationshipState() { }

	// RVA: 0x4C38EB8 Offset: 0x4C38EB8 VA: 0x4C38EB8
	public void set_CurrentRelationshipState(EFriend.SpecialFriendState value) { }

	// RVA: 0x4C38F20 Offset: 0x4C38F20 VA: 0x4C38F20
	public bool get_Visible() { }

	// RVA: 0x4C38F8C Offset: 0x4C38F8C VA: 0x4C38F8C
	public void set_Visible(bool value) { }

	[CompilerGenerated]
	// RVA: 0x4C38FFC Offset: 0x4C38FFC VA: 0x4C38FFC
	public IntimacyState get_IntimcyState() { }

	[CompilerGenerated]
	// RVA: 0x4C39004 Offset: 0x4C39004 VA: 0x4C39004
	private void set_IntimcyState(IntimacyState value) { }

	// RVA: 0x4C3900C Offset: 0x4C3900C VA: 0x4C3900C
	public FriendAccountInfo get_CurrentTargetFriend() { }

	// RVA: 0x4C390DC Offset: 0x4C390DC VA: 0x4C390DC
	private void set_CurrentTargetFriend(FriendAccountInfo value) { }

	// RVA: 0x4C39140 Offset: 0x4C39140 VA: 0x4C39140
	public static RelationshipInfo Createrelationship(IntimacyState state) { }

	// RVA: 0x4C3951C Offset: 0x4C3951C VA: 0x4C3951C
	public void UpdateRelationshipState(EFriend.SpecialFriendState state) { }

	// RVA: 0x4C395C8 Offset: 0x4C395C8 VA: 0x4C395C8 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x4C396B8 Offset: 0x4C396B8 VA: 0x4C396B8
	private void SetStateCountDown(float validTime) { }

	// RVA: 0x4C39204 Offset: 0x4C39204 VA: 0x4C39204
	private void InitRelationshipState() { }

	// RVA: 0x4C391F4 Offset: 0x4C391F4 VA: 0x4C391F4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26907
{

	// Fields
	public static readonly RelationshipInfo.<>c <>9; // 0x0
	public static Action <>9__18_0; // 0x8

	// Methods

	// RVA: 0x4C39B08 Offset: 0x4C39B08 VA: 0x4C39B08
	private static void .cctor() { }

	// RVA: 0x4C39B6C Offset: 0x4C39B6C VA: 0x4C39B6C
	public void .ctor() { }

	// RVA: 0x4C39B74 Offset: 0x4C39B74 VA: 0x4C39B74
	internal void <SetStateCountDown>b__18_0() { }
}
