using System;
using TaleWorlds.Library;

namespace SandBox.ViewModelCollection.Missions.MainAgentDetection
{
	// Token: 0x02000043 RID: 67
	public class MissionDisguiseMarkersVM : ViewModel
	{
		// Token: 0x06000468 RID: 1128 RVA: 0x00011E60 File Offset: 0x00010060
		public MissionDisguiseMarkersVM()
		{
			this.HostileAgents = new MBBindingList<MissionDisguiseMarkerItemVM>();
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x00011E73 File Offset: 0x00010073
		// (set) Token: 0x0600046A RID: 1130 RVA: 0x00011E7B File Offset: 0x0001007B
		[DataSourceProperty]
		public MissionDisguiseMarkerItemVM TargetAgent
		{
			get
			{
				return this._targetAgent;
			}
			set
			{
				if (value != this._targetAgent)
				{
					this._targetAgent = value;
					base.OnPropertyChangedWithValue<MissionDisguiseMarkerItemVM>(value, "TargetAgent");
				}
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x0600046B RID: 1131 RVA: 0x00011E99 File Offset: 0x00010099
		// (set) Token: 0x0600046C RID: 1132 RVA: 0x00011EA1 File Offset: 0x000100A1
		[DataSourceProperty]
		public MBBindingList<MissionDisguiseMarkerItemVM> HostileAgents
		{
			get
			{
				return this._hostileAgents;
			}
			set
			{
				if (value != this._hostileAgents)
				{
					this._hostileAgents = value;
					base.OnPropertyChangedWithValue<MBBindingList<MissionDisguiseMarkerItemVM>>(value, "HostileAgents");
				}
			}
		}

		// Token: 0x04000241 RID: 577
		private MissionDisguiseMarkerItemVM _targetAgent;

		// Token: 0x04000242 RID: 578
		private MBBindingList<MissionDisguiseMarkerItemVM> _hostileAgents;
	}
}
