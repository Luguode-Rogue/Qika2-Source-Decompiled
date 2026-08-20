using System;
using TaleWorlds.Library.EventSystem;

namespace SandBox.ViewModelCollection.Missions.NameMarker
{
	// Token: 0x02000035 RID: 53
	public class MissionNameMarkerToggleEvent : EventBase
	{
		// Token: 0x1700013F RID: 319
		// (get) Token: 0x0600040E RID: 1038 RVA: 0x00010E98 File Offset: 0x0000F098
		// (set) Token: 0x0600040F RID: 1039 RVA: 0x00010EA0 File Offset: 0x0000F0A0
		public bool NewState { get; private set; }

		// Token: 0x06000410 RID: 1040 RVA: 0x00010EA9 File Offset: 0x0000F0A9
		public MissionNameMarkerToggleEvent(bool newState)
		{
			this.NewState = newState;
		}
	}
}
