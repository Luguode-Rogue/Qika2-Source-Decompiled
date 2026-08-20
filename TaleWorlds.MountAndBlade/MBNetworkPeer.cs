using System;
using TaleWorlds.DotNet;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x0200031C RID: 796
	internal class MBNetworkPeer : DotNetObject
	{
		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x06002D95 RID: 11669 RVA: 0x000B1753 File Offset: 0x000AF953
		public NetworkCommunicator NetworkPeer { get; }

		// Token: 0x06002D96 RID: 11670 RVA: 0x000B175B File Offset: 0x000AF95B
		internal MBNetworkPeer(NetworkCommunicator networkPeer)
		{
			this.NetworkPeer = networkPeer;
		}
	}
}
