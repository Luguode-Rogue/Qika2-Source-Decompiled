using System;
using System.Runtime.Serialization;

namespace TaleWorlds.Diamond
{
	// Token: 0x02000028 RID: 40
	[DataContract]
	[Serializable]
	public struct SessionKey
	{
		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x000033EE File Offset: 0x000015EE
		public Guid Guid
		{
			get
			{
				return this._guid;
			}
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x000033F6 File Offset: 0x000015F6
		public SessionKey(Guid guid)
		{
			this._guid = guid;
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x000033FF File Offset: 0x000015FF
		public SessionKey(byte[] b)
		{
			this._guid = new Guid(b);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x0000340D File Offset: 0x0000160D
		public static SessionKey NewGuid()
		{
			return new SessionKey(Guid.NewGuid());
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x0000341C File Offset: 0x0000161C
		public override string ToString()
		{
			return this._guid.ToString();
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x00003440 File Offset: 0x00001640
		public byte[] ToByteArray()
		{
			return this._guid.ToByteArray();
		}

		// Token: 0x060000DA RID: 218 RVA: 0x0000345B File Offset: 0x0000165B
		public static bool operator ==(SessionKey a, SessionKey b)
		{
			return a._guid == b._guid;
		}

		// Token: 0x060000DB RID: 219 RVA: 0x0000346E File Offset: 0x0000166E
		public static bool operator !=(SessionKey a, SessionKey b)
		{
			return a._guid != b._guid;
		}

		// Token: 0x060000DC RID: 220 RVA: 0x00003484 File Offset: 0x00001684
		public override bool Equals(object o)
		{
			if (o != null && o is SessionKey)
			{
				SessionKey sessionKey = (SessionKey)o;
				return this._guid.Equals(sessionKey.Guid);
			}
			return false;
		}

		// Token: 0x060000DD RID: 221 RVA: 0x000034BC File Offset: 0x000016BC
		public override int GetHashCode()
		{
			return this._guid.GetHashCode();
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000DE RID: 222 RVA: 0x000034DD File Offset: 0x000016DD
		public static SessionKey Empty
		{
			get
			{
				return new SessionKey(Guid.Empty);
			}
		}

		// Token: 0x04000047 RID: 71
		[DataMember]
		private readonly Guid _guid;
	}
}
