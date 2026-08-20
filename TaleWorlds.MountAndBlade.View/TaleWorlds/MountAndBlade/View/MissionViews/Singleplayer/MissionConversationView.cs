using System;

namespace TaleWorlds.MountAndBlade.View.MissionViews.Singleplayer
{
	// Token: 0x02000091 RID: 145
	public class MissionConversationView : MissionView
	{
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000549 RID: 1353 RVA: 0x00026CEC File Offset: 0x00024EEC
		public static MissionConversationView Current
		{
			get
			{
				return Mission.Current.GetMissionBehavior<MissionConversationView>();
			}
		}
	}
}
