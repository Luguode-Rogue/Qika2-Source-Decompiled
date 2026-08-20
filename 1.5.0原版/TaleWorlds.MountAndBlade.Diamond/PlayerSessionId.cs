using System;
using Newtonsoft.Json;
using TaleWorlds.Diamond;

namespace TaleWorlds.MountAndBlade.Diamond
{
	// Token: 0x02000145 RID: 325
	[Serializable]
	public struct PlayerSessionId
	{
		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x060008AB RID: 2219 RVA: 0x0000CE5A File Offset: 0x0000B05A
		// (set) Token: 0x060008AC RID: 2220 RVA: 0x0000CE62 File Offset: 0x0000B062
		[JsonProperty]
		public Guid Guid
		{
			get
			{
				return this._guid;
			}
			private set
			{
				this._guid = value;
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x060008AD RID: 2221 RVA: 0x0000CE6B File Offset: 0x0000B06B
		public SessionKey SessionKey
		{
			get
			{
				return new SessionKey(this._guid);
			}
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x0000CE78 File Offset: 0x0000B078
		public PlayerSessionId(Guid guid)
		{
			this._guid = guid;
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x0000CE81 File Offset: 0x0000B081
		public PlayerSessionId(SessionKey sessionKey)
		{
			this._guid = sessionKey.Guid;
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x0000CE90 File Offset: 0x0000B090
		public static PlayerSessionId NewGuid()
		{
			return new PlayerSessionId(Guid.NewGuid());
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x0000CE9C File Offset: 0x0000B09C
		public override string ToString()
		{
			return this._guid.ToString();
		}

		// Token: 0x060008B2 RID: 2226 RVA: 0x0000CEAF File Offset: 0x0000B0AF
		public byte[] ToByteArray()
		{
			return this._guid.ToByteArray();
		}

		// Token: 0x060008B3 RID: 2227 RVA: 0x0000CEBC File Offset: 0x0000B0BC
		public static bool operator ==(PlayerSessionId a, PlayerSessionId b)
		{
			return a._guid == b._guid;
		}

		// Token: 0x060008B4 RID: 2228 RVA: 0x0000CECF File Offset: 0x0000B0CF
		public static bool operator !=(PlayerSessionId a, PlayerSessionId b)
		{
			return a._guid != b._guid;
		}

		// Token: 0x060008B5 RID: 2229 RVA: 0x0000CEE4 File Offset: 0x0000B0E4
		public override bool Equals(object o)
		{
			return o != null && o is PlayerSessionId && this._guid.Equals(((PlayerSessionId)o).Guid);
		}

		// Token: 0x060008B6 RID: 2230 RVA: 0x0000CF17 File Offset: 0x0000B117
		public override int GetHashCode()
		{
			return this._guid.GetHashCode();
		}

		// Token: 0x040003C5 RID: 965
		private Guid _guid;
	}
}
