using System;
using TaleWorlds.Library;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x02000053 RID: 83
	internal class Mat3BasicTypeSerializer : IBasicTypeSerializer
	{
		// Token: 0x060002E4 RID: 740 RVA: 0x0000D334 File Offset: 0x0000B534
		void IBasicTypeSerializer.Serialize(IWriter writer, object value)
		{
			Mat3 mat = (Mat3)value;
			writer.WriteVec3(mat.s);
			writer.WriteVec3(mat.f);
			writer.WriteVec3(mat.u);
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0000D36C File Offset: 0x0000B56C
		object IBasicTypeSerializer.Deserialize(IReader reader)
		{
			Vec3 vec = reader.ReadVec3();
			Vec3 vec2 = reader.ReadVec3();
			Vec3 vec3 = reader.ReadVec3();
			return new Mat3(ref vec, ref vec2, ref vec3);
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0000D39E File Offset: 0x0000B59E
		int IBasicTypeSerializer.GetSizeInBytes()
		{
			return 48;
		}
	}
}
