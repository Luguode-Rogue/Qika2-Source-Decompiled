using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade
{
	// Token: 0x02000383 RID: 899
	public class VolumeBox : MissionObject
	{
		// Token: 0x06003417 RID: 13335 RVA: 0x000D6671 File Offset: 0x000D4871
		protected internal override void OnInit()
		{
		}

		// Token: 0x06003418 RID: 13336 RVA: 0x000D6673 File Offset: 0x000D4873
		public void AddToCheckList(Agent agent)
		{
		}

		// Token: 0x06003419 RID: 13337 RVA: 0x000D6675 File Offset: 0x000D4875
		public void RemoveFromCheckList(Agent agent)
		{
		}

		// Token: 0x0600341A RID: 13338 RVA: 0x000D6677 File Offset: 0x000D4877
		public void SetIsOccupiedDelegate(VolumeBox.VolumeBoxDelegate volumeBoxDelegate)
		{
			this._volumeBoxIsOccupiedDelegate = volumeBoxDelegate;
		}

		// Token: 0x0600341B RID: 13339 RVA: 0x000D6680 File Offset: 0x000D4880
		public bool HasAgentsInAttackerSide()
		{
			MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
			AgentProximityMap.ProximityMapSearchStruct proximityMapSearchStruct = AgentProximityMap.BeginSearch(Mission.Current, globalFrame.origin.AsVec2, globalFrame.rotation.GetScaleVector().AsVec2.Length, false);
			while (proximityMapSearchStruct.LastFoundAgent != null)
			{
				Agent lastFoundAgent = proximityMapSearchStruct.LastFoundAgent;
				if (lastFoundAgent.Team != null && lastFoundAgent.Team.Side == BattleSideEnum.Attacker && this.IsPointIn(lastFoundAgent.Position))
				{
					return true;
				}
				AgentProximityMap.FindNext(Mission.Current, ref proximityMapSearchStruct);
			}
			return false;
		}

		// Token: 0x0600341C RID: 13340 RVA: 0x000D671C File Offset: 0x000D491C
		public bool IsPointIn(Vec3 point)
		{
			MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
			Vec3 scaleVector = globalFrame.rotation.GetScaleVector();
			Vec3 vec = new Vec3(1f / scaleVector.x, 1f / scaleVector.y, 1f / scaleVector.z, -1f);
			globalFrame.rotation.ApplyScaleLocal(vec);
			point = globalFrame.TransformToLocal(point);
			return MathF.Abs(point.x) <= scaleVector.x / 2f && MathF.Abs(point.y) <= scaleVector.y / 2f && MathF.Abs(point.z) <= scaleVector.z / 2f;
		}

		// Token: 0x040015EA RID: 5610
		private VolumeBox.VolumeBoxDelegate _volumeBoxIsOccupiedDelegate;

		// Token: 0x02000660 RID: 1632
		// (Invoke) Token: 0x060040F0 RID: 16624
		public delegate void VolumeBoxDelegate(VolumeBox volumeBox, List<Agent> agentsInVolume);
	}
}
