using System;
using TaleWorlds.Library;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x02000054 RID: 84
	internal class MatrixFrameBasicTypeSerializer : IBasicTypeSerializer
	{
		// Token: 0x060002E8 RID: 744 RVA: 0x0000D3AC File Offset: 0x0000B5AC
		void IBasicTypeSerializer.Serialize(IWriter writer, object value)
		{
			MatrixFrame matrixFrame = (MatrixFrame)value;
			writer.WriteVec3(matrixFrame.origin);
			writer.WriteVec3(matrixFrame.rotation.s);
			writer.WriteVec3(matrixFrame.rotation.f);
			writer.WriteVec3(matrixFrame.rotation.u);
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x0000D400 File Offset: 0x0000B600
		object IBasicTypeSerializer.Deserialize(IReader reader)
		{
			Vec3 vec = reader.ReadVec3();
			Vec3 vec2 = reader.ReadVec3();
			Vec3 vec3 = reader.ReadVec3();
			Vec3 vec4 = reader.ReadVec3();
			Mat3 mat = new Mat3(ref vec3, ref vec2, ref vec4);
			return new MatrixFrame(ref mat, ref vec);
		}

		// Token: 0x060002EA RID: 746 RVA: 0x0000D444 File Offset: 0x0000B644
		int IBasicTypeSerializer.GetSizeInBytes()
		{
			return 48;
		}
	}
}
