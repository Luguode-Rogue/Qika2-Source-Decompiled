using System;
using TaleWorlds.CampaignSystem.Incidents;

namespace SandBox.View.Map
{
	// Token: 0x02000052 RID: 82
	public class MapIncidentView : MapView
	{
		// Token: 0x060002AD RID: 685 RVA: 0x00018189 File Offset: 0x00016389
		public MapIncidentView()
		{
		}

		// Token: 0x060002AE RID: 686 RVA: 0x00018191 File Offset: 0x00016391
		public MapIncidentView(Incident incident)
		{
			this.Incident = incident;
		}

		// Token: 0x04000177 RID: 375
		public readonly Incident Incident;
	}
}
