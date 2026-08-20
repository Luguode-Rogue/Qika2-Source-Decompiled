using System;
using System.Runtime.Serialization;
using System.Text;
using Newtonsoft.Json;

namespace TaleWorlds.Diamond
{
	// Token: 0x02000022 RID: 34
	[DataContract]
	[JsonConverter(typeof(PeerIdJsonConverter))]
	[Serializable]
	public struct PeerId
	{
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00002F3B File Offset: 0x0000113B
		public bool IsValid
		{
			get
			{
				return this._chunk1 != 0UL || this._chunk2 != 0UL || this._chunk3 != 0UL || this._chunk4 > 0UL;
			}
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00002F64 File Offset: 0x00001164
		public PeerId(Guid guid)
		{
			byte[] value = guid.ToByteArray();
			this._chunk1 = 0UL;
			this._chunk2 = 0UL;
			this._chunk3 = BitConverter.ToUInt64(value, 0);
			this._chunk4 = BitConverter.ToUInt64(value, 8);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00002FA3 File Offset: 0x000011A3
		public PeerId(byte[] data)
		{
			this._chunk1 = BitConverter.ToUInt64(data, 0);
			this._chunk2 = BitConverter.ToUInt64(data, 8);
			this._chunk3 = BitConverter.ToUInt64(data, 16);
			this._chunk4 = BitConverter.ToUInt64(data, 24);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00002FDC File Offset: 0x000011DC
		public PeerId(string peerIdAsString)
		{
			int num = peerIdAsString.Length * 2;
			byte[] array = new byte[(num < 32) ? 32 : num];
			Encoding.Unicode.GetBytes(peerIdAsString, 0, peerIdAsString.Length, array, 0);
			this._chunk1 = BitConverter.ToUInt64(array, 0);
			this._chunk2 = BitConverter.ToUInt64(array, 8);
			this._chunk3 = BitConverter.ToUInt64(array, 16);
			this._chunk4 = BitConverter.ToUInt64(array, 24);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x0000304D File Offset: 0x0000124D
		public PeerId(ulong chunk1, ulong chunk2, ulong chunk3, ulong chunk4)
		{
			this._chunk1 = chunk1;
			this._chunk2 = chunk2;
			this._chunk3 = chunk3;
			this._chunk4 = chunk4;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000306C File Offset: 0x0000126C
		public byte[] ToByteArray()
		{
			byte[] array = new byte[32];
			byte[] bytes = BitConverter.GetBytes(this._chunk1);
			byte[] bytes2 = BitConverter.GetBytes(this._chunk2);
			byte[] bytes3 = BitConverter.GetBytes(this._chunk3);
			byte[] bytes4 = BitConverter.GetBytes(this._chunk4);
			for (int i = 0; i < 8; i++)
			{
				array[i] = bytes[i];
				array[8 + i] = bytes2[i];
				array[16 + i] = bytes3[i];
				array[24 + i] = bytes4[i];
			}
			return array;
		}

		// Token: 0x060000BB RID: 187 RVA: 0x000030EC File Offset: 0x000012EC
		public override string ToString()
		{
			return string.Concat(new object[]
			{
				this._chunk1,
				".",
				this._chunk2,
				".",
				this._chunk3,
				" .",
				this._chunk4
			});
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00003154 File Offset: 0x00001354
		public static PeerId FromString(string peerIdAsString)
		{
			string[] array = peerIdAsString.Split(new char[]
			{
				'.'
			});
			return new PeerId(ulong.Parse(array[0]), ulong.Parse(array[1]), ulong.Parse(array[2]), ulong.Parse(array[3]));
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00003198 File Offset: 0x00001398
		public static bool operator ==(PeerId a, PeerId b)
		{
			return a._chunk1 == b._chunk1 && a._chunk2 == b._chunk2 && a._chunk3 == b._chunk3 && a._chunk4 == b._chunk4;
		}

		// Token: 0x060000BE RID: 190 RVA: 0x000031D4 File Offset: 0x000013D4
		public static bool operator !=(PeerId a, PeerId b)
		{
			return a._chunk1 != b._chunk1 || a._chunk2 != b._chunk2 || a._chunk3 != b._chunk3 || a._chunk4 != b._chunk4;
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00003214 File Offset: 0x00001414
		public override bool Equals(object o)
		{
			if (o != null && o is PeerId)
			{
				PeerId peerId = (PeerId)o;
				return this._chunk1 == peerId._chunk1 && this._chunk2 == peerId._chunk2 && this._chunk3 == peerId._chunk3 && this._chunk4 == peerId._chunk4;
			}
			return false;
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00003270 File Offset: 0x00001470
		public override int GetHashCode()
		{
			int hashCode = this._chunk1.GetHashCode();
			int hashCode2 = this._chunk2.GetHashCode();
			int hashCode3 = this._chunk3.GetHashCode();
			int hashCode4 = this._chunk4.GetHashCode();
			return hashCode ^ hashCode2 ^ hashCode3 ^ hashCode4;
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x000032BE File Offset: 0x000014BE
		public static PeerId Empty
		{
			get
			{
				return new PeerId(0UL, 0UL, 0UL, 0UL);
			}
		}

		// Token: 0x04000037 RID: 55
		[DataMember]
		private readonly ulong _chunk1;

		// Token: 0x04000038 RID: 56
		[DataMember]
		private readonly ulong _chunk2;

		// Token: 0x04000039 RID: 57
		[DataMember]
		private readonly ulong _chunk3;

		// Token: 0x0400003A RID: 58
		[DataMember]
		private readonly ulong _chunk4;
	}
}
