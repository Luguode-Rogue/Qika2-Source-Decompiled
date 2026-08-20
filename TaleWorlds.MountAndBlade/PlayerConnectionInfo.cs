using System;
using System.Collections.Generic;
using TaleWorlds.PlayerServices;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000324 RID: 804
	public class PlayerConnectionInfo
	{
		// Token: 0x06002DF1 RID: 11761 RVA: 0x000B2171 File Offset: 0x000B0371
		public PlayerConnectionInfo(PlayerId playerID)
		{
			this.PlayerID = playerID;
			this._parameters = new Dictionary<string, object>();
		}

		// Token: 0x06002DF2 RID: 11762 RVA: 0x000B218B File Offset: 0x000B038B
		public void AddParameter(string name, object parameter)
		{
			if (!this._parameters.ContainsKey(name))
			{
				this._parameters.Add(name, parameter);
			}
		}

		// Token: 0x06002DF3 RID: 11763 RVA: 0x000B21A8 File Offset: 0x000B03A8
		public T GetParameter<T>(string name) where T : class
		{
			if (this._parameters.ContainsKey(name))
			{
				return this._parameters[name] as T;
			}
			return default(T);
		}

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x06002DF4 RID: 11764 RVA: 0x000B21E3 File Offset: 0x000B03E3
		// (set) Token: 0x06002DF5 RID: 11765 RVA: 0x000B21EB File Offset: 0x000B03EB
		public int SessionKey { get; set; }

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x06002DF6 RID: 11766 RVA: 0x000B21F4 File Offset: 0x000B03F4
		// (set) Token: 0x06002DF7 RID: 11767 RVA: 0x000B21FC File Offset: 0x000B03FC
		public string Name { get; set; }

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x06002DF8 RID: 11768 RVA: 0x000B2205 File Offset: 0x000B0405
		// (set) Token: 0x06002DF9 RID: 11769 RVA: 0x000B220D File Offset: 0x000B040D
		public NetworkCommunicator NetworkPeer { get; set; }

		// Token: 0x04001217 RID: 4631
		private Dictionary<string, object> _parameters;

		// Token: 0x0400121B RID: 4635
		public readonly PlayerId PlayerID;
	}
}
