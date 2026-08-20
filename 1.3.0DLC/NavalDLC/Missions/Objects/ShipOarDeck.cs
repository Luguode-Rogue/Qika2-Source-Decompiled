using System;
using System.Collections.Generic;
using NavalDLC.Missions.ShipActuators;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x020000A9 RID: 169
	public class ShipOarDeck : ScriptComponentBehavior
	{
		// Token: 0x06000D17 RID: 3351 RVA: 0x00065268 File Offset: 0x00063468
		public OarDeckParameters GetParameters()
		{
			if (this._oarDeckParameters == null)
			{
				this._oarDeckParameters = new OarDeckParameters(this._verticalBaseAngle * 0.017453292f, this._lateralBaseAngle * 0.017453292f, this._verticalRotationAngle * 0.017453292f, this._lateralRotationAngle * 0.017453292f, this._oarLength, 0.4f, 1f);
			}
			else
			{
				this._oarDeckParameters.SetParameters(this._verticalBaseAngle * 0.017453292f, this._lateralBaseAngle * 0.017453292f, this._verticalRotationAngle * 0.017453292f, this._lateralRotationAngle * 0.017453292f, this._oarLength, 0.4f, 1f);
			}
			return this._oarDeckParameters;
		}

		// Token: 0x06000D18 RID: 3352 RVA: 0x0006531C File Offset: 0x0006351C
		protected override void OnInit()
		{
			base.OnInit();
			base.SetScriptComponentToTick(this.GetTickRequirement());
			this.UpdateOarLength();
			foreach (WeakGameEntity entity in base.GameEntity.CollectChildrenEntitiesWithTag("seat_mesh_entity"))
			{
				WeakGameEntity firstChildEntityWithName = entity.GetFirstChildEntityWithName("floor");
				if (firstChildEntityWithName != null)
				{
					firstChildEntityWithName.Remove(78);
				}
			}
		}

		// Token: 0x06000D19 RID: 3353 RVA: 0x000653AC File Offset: 0x000635AC
		internal void UpdateOarLength()
		{
			List<WeakGameEntity> list = base.GameEntity.CollectChildrenEntitiesWithTag("oar_gate_left");
			list.AddRange(base.GameEntity.CollectChildrenEntitiesWithTag("oar_gate_right"));
			if (list.Count > 0)
			{
				float num = -1f;
				foreach (WeakGameEntity weakGameEntity in list)
				{
					Mesh firstMesh = weakGameEntity.GetFirstMesh();
					WeakGameEntity weakGameEntity2 = weakGameEntity;
					if (firstMesh == null)
					{
						WeakGameEntity firstChildEntityWithTag = weakGameEntity.GetFirstChildEntityWithTag("upgrade_slot");
						if (firstChildEntityWithTag.ChildCount > 0)
						{
							WeakGameEntity weakGameEntity3 = firstChildEntityWithTag.GetFirstChildEntityWithTag("base");
							if (!weakGameEntity3.IsValid)
							{
								weakGameEntity3 = firstChildEntityWithTag.GetChild(0);
							}
							firstMesh = weakGameEntity3.GetFirstMesh();
							weakGameEntity2 = weakGameEntity3;
						}
					}
					if (firstMesh != null)
					{
						float num2 = float.MinValue;
						if (weakGameEntity2.MultiMeshComponentCount == 0)
						{
							Vec3 boundingBoxMax = firstMesh.GetBoundingBoxMax();
							num2 = MathF.Max(boundingBoxMax.x, boundingBoxMax.y, boundingBoxMax.z);
						}
						else
						{
							for (int i = 0; i < weakGameEntity2.MultiMeshComponentCount; i++)
							{
								MetaMesh metaMesh = weakGameEntity2.GetMetaMesh(i);
								for (int j = 0; j < metaMesh.MeshCount; j++)
								{
									Vec3 boundingBoxMax2 = metaMesh.GetMeshAtIndex(j).GetBoundingBoxMax();
									num2 = MathF.Max(MathF.Max(boundingBoxMax2.x, boundingBoxMax2.y, boundingBoxMax2.z), num2);
								}
							}
						}
						if (num >= 0f)
						{
							MBMath.ApproximatelyEquals(num2, num, 1E-05f);
							num = MathF.Max(num, num2);
						}
						else
						{
							num = num2;
						}
					}
				}
				this._oarLength = num;
				return;
			}
			this._oarLength = 0f;
		}

		// Token: 0x06000D1A RID: 3354 RVA: 0x00065588 File Offset: 0x00063788
		public static WeakGameEntity GetOarEntity(WeakGameEntity oarScriptEntity)
		{
			WeakGameEntity result = oarScriptEntity.GetFirstChildEntityWithTag("oar_entity");
			if (!result.IsValid)
			{
				foreach (WeakGameEntity weakGameEntity in oarScriptEntity.GetChildren())
				{
					if (weakGameEntity.Name == "oar")
					{
						result = weakGameEntity;
					}
				}
			}
			return result;
		}

		// Token: 0x06000D1B RID: 3355 RVA: 0x000655FC File Offset: 0x000637FC
		public static void LoadOarScriptEntity(WeakGameEntity oarScriptEntity, out WeakGameEntity oarEntity, ref MatrixFrame oarExtractedEntitialFrame, ref MatrixFrame oarRetractedEntitialFrame, out WeakGameEntity handTargetEntity)
		{
			handTargetEntity = WeakGameEntity.Invalid;
			oarEntity = ShipOarDeck.GetOarEntity(oarScriptEntity);
			WeakGameEntity weakGameEntity = oarScriptEntity.GetFirstChildEntityWithTag("retracted_entity");
			if (oarEntity.IsValid)
			{
				oarExtractedEntitialFrame = oarEntity.GetFrame();
				handTargetEntity = oarEntity.GetFirstChildEntityWithTag("hand_target_entity");
				if (weakGameEntity.IsValid)
				{
					oarRetractedEntitialFrame = weakGameEntity.GetFrame();
				}
				if (!handTargetEntity.IsValid)
				{
					foreach (WeakGameEntity weakGameEntity2 in oarEntity.GetChildren())
					{
						if (weakGameEntity2.Name == "hand_position")
						{
							handTargetEntity = weakGameEntity2;
						}
					}
				}
				if (!weakGameEntity.IsValid)
				{
					foreach (WeakGameEntity weakGameEntity3 in oarEntity.GetChildren())
					{
						if (weakGameEntity3.Name == "retracted_frame")
						{
							oarRetractedEntitialFrame = weakGameEntity3.GetFrame();
							weakGameEntity = weakGameEntity3;
						}
					}
				}
				if (weakGameEntity != null)
				{
					weakGameEntity.Remove(66);
				}
			}
		}

		// Token: 0x06000D1C RID: 3356 RVA: 0x0006573C File Offset: 0x0006393C
		private static WeakGameEntity GetRetractedFrameEntity(WeakGameEntity oarMachine)
		{
			WeakGameEntity result = oarMachine.GetFirstChildEntityWithTag("retracted_entity");
			if (result.IsValid)
			{
				return result;
			}
			WeakGameEntity oarEntity = ShipOarDeck.GetOarEntity(oarMachine);
			if (oarEntity.IsValid && !result.IsValid)
			{
				foreach (WeakGameEntity weakGameEntity in oarEntity.GetChildren())
				{
					if (weakGameEntity.Name == "retracted_frame")
					{
						result = weakGameEntity;
					}
				}
			}
			return result;
		}

		// Token: 0x040007E2 RID: 2018
		public const string OarEntityName = "oar";

		// Token: 0x040007E3 RID: 2019
		public const string OarRetractedFrameEntityName = "retracted_frame";

		// Token: 0x040007E4 RID: 2020
		public const string RightOarMachinesHolderName = "right_oar_machines";

		// Token: 0x040007E5 RID: 2021
		public const string LeftOarMachinesHolderName = "left_oar_machines";

		// Token: 0x040007E6 RID: 2022
		public const string LeftOarGateTag = "oar_gate_left";

		// Token: 0x040007E7 RID: 2023
		public const string RightOarGateTag = "oar_gate_right";

		// Token: 0x040007E8 RID: 2024
		public const string HandTargetEntityName = "hand_position";

		// Token: 0x040007E9 RID: 2025
		public const string OarEntityTag = "oar_entity";

		// Token: 0x040007EA RID: 2026
		public const string RetractedEntityTag = "retracted_entity";

		// Token: 0x040007EB RID: 2027
		public const string HandTargetEntityTag = "hand_target_entity";

		// Token: 0x040007EC RID: 2028
		public const string SeatLocationEntity = "seat_location_entity";

		// Token: 0x040007ED RID: 2029
		public const string ShipBodyPhysicsEntityTag = "body_mesh";

		// Token: 0x040007EE RID: 2030
		public const string SeatMeshTag = "seat_mesh_entity";

		// Token: 0x040007EF RID: 2031
		[EditableScriptComponentVariable(true, "")]
		private float _verticalBaseAngle = 15f;

		// Token: 0x040007F0 RID: 2032
		[EditableScriptComponentVariable(true, "")]
		private float _lateralBaseAngle;

		// Token: 0x040007F1 RID: 2033
		[EditableScriptComponentVariable(true, "")]
		private float _verticalRotationAngle = 10f;

		// Token: 0x040007F2 RID: 2034
		[EditableScriptComponentVariable(true, "")]
		private float _lateralRotationAngle = 17.2f;

		// Token: 0x040007F3 RID: 2035
		private float _oarLength;

		// Token: 0x040007F4 RID: 2036
		private OarDeckParameters _oarDeckParameters;
	}
}
