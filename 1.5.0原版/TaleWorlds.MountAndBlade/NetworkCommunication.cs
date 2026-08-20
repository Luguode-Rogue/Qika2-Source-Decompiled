using System;
using TaleWorlds.Core;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000322 RID: 802
	public class NetworkCommunication : INetworkCommunication
	{
		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x06002DE8 RID: 11752 RVA: 0x000B2107 File Offset: 0x000B0307
		VirtualPlayer INetworkCommunication.MyPeer
		{
			get
			{
				NetworkCommunicator myPeer = GameNetwork.MyPeer;
				if (myPeer == null)
				{
					return null;
				}
				return myPeer.VirtualPlayer;
			}
		}
	}
}
