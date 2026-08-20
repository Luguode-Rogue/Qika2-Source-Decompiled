using System;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x020002CD RID: 717
	public class PeerVisualsHolder
	{
		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x060029A4 RID: 10660 RVA: 0x0009CE24 File Offset: 0x0009B024
		// (set) Token: 0x060029A5 RID: 10661 RVA: 0x0009CE2C File Offset: 0x0009B02C
		public MissionPeer Peer { get; private set; }

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x060029A6 RID: 10662 RVA: 0x0009CE35 File Offset: 0x0009B035
		// (set) Token: 0x060029A7 RID: 10663 RVA: 0x0009CE3D File Offset: 0x0009B03D
		public int VisualsIndex { get; private set; }

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x060029A8 RID: 10664 RVA: 0x0009CE46 File Offset: 0x0009B046
		// (set) Token: 0x060029A9 RID: 10665 RVA: 0x0009CE4E File Offset: 0x0009B04E
		public IAgentVisual AgentVisuals { get; private set; }

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x060029AA RID: 10666 RVA: 0x0009CE57 File Offset: 0x0009B057
		// (set) Token: 0x060029AB RID: 10667 RVA: 0x0009CE5F File Offset: 0x0009B05F
		public IAgentVisual MountAgentVisuals { get; private set; }

		// Token: 0x060029AC RID: 10668 RVA: 0x0009CE68 File Offset: 0x0009B068
		public PeerVisualsHolder(MissionPeer peer, int index, IAgentVisual agentVisuals, IAgentVisual mountVisuals)
		{
			this.Peer = peer;
			this.VisualsIndex = index;
			this.AgentVisuals = agentVisuals;
			this.MountAgentVisuals = mountVisuals;
		}

		// Token: 0x060029AD RID: 10669 RVA: 0x0009CE8D File Offset: 0x0009B08D
		public void SetMountVisuals(IAgentVisual mountAgentVisuals)
		{
			this.MountAgentVisuals = mountAgentVisuals;
		}
	}
}
