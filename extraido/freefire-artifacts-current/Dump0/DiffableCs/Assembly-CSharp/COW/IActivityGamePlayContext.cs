// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IActivityGamePlayContext // TypeDefIndex: 15345
{

	// Properties
	public abstract ELimitedEvent.EventID EventId { get; }
	public abstract uint TabId { get; }
	public abstract uint SubTabId { get; }

	// Methods

	//  Slot: 0
	public abstract ELimitedEvent.EventID get_EventId();

	//  Slot: 1
	public abstract uint get_TabId();

	//  Slot: 2
	public abstract uint get_SubTabId();

	//  Slot: 3
	public abstract void OnClickMainTabItem(uint tabId);

	//  Slot: 4
	public abstract void OnClickSubTabItem(BigEventGameplayTipsSettingDesc desc);

	//  Slot: 5
	public abstract void OnClickListItem(BigEventGameplayTipsSettingDesc desc, Vector3 itemPos);

	//  Slot: 6
	public abstract void OnClickVideoBtn(BigEventGameplayTipsSettingDesc desc);

	//  Slot: 7
	public abstract void OnClickGoposBtn(BigEventGameplayTipsSettingDesc desc);

	//  Slot: 8
	public abstract bool IsLastSubTabItem(uint subTabId);
}
