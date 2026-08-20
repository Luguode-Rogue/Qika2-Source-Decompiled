using System;
using TaleWorlds.Library;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x02000055 RID: 85
	internal class QuaternionBasicTypeSerializer : IBasicTypeSerializer
	{
		// Token: 0x060002EC RID: 748 RVA: 0x0000D450 File Offset: 0x0000B650
		void IBasicTypeSerializer.Serialize(IWriter writer, object value)
		{
			Quaternion quaternion = (Quaternion)value;
			writer.WriteFloat(quaternion.X);
			writer.WriteFloat(quaternion.Y);
			writer.WriteFloat(quaternion.Z);
			writer.WriteFloat(quaternion.W);
		}

		// Token: 0x060002ED RID: 749 RVA: 0x0000D494 File Offset: 0x0000B694
		object IBasicTypeSerializer.Deserialize(IReader reader)
		{
			float x = reader.ReadFloat();
			float y = reader.ReadFloat();
			float z = reader.ReadFloat();
			float w = reader.ReadFloat();
			return new Quaternion(x, y, z, w);
		}

		// Token: 0x060002EE RID: 750 RVA: 0x0000D4C9 File Offset: 0x0000B6C9
		int IBasicTypeSerializer.GetSizeInBytes()
		{
			return 16;
		}
	}
}
