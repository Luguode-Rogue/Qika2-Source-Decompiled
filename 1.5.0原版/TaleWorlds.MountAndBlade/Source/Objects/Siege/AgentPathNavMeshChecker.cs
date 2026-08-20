using System;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.Source.Objects.Siege
{
	// Token: 0x020003D1 RID: 977
	public class AgentPathNavMeshChecker
	{
		// Token: 0x060036B5 RID: 14005 RVA: 0x000E2658 File Offset: 0x000E0858
		public AgentPathNavMeshChecker(Mission mission, MatrixFrame pathFrameToCheck, float radiusToCheck, int navMeshId, BattleSideEnum teamToCollect, AgentPathNavMeshChecker.Direction directionToCollect, float maxDistanceCheck, float agentMoveTime)
		{
			this._mission = mission;
			this._pathFrameToCheck = pathFrameToCheck;
			this._radiusToCheck = radiusToCheck;
			this._navMeshId = navMeshId;
			this._teamToCollect = teamToCollect;
			this._directionToCollect = directionToCollect;
			this._maxDistanceCheck = maxDistanceCheck;
			this._agentMoveTime = agentMoveTime;
		}

		// Token: 0x060036B6 RID: 14006 RVA: 0x000E26B4 File Offset: 0x000E08B4
		public void Tick(float dt)
		{
			float currentTime = this._mission.CurrentTime;
			if (this._tickOccasionallyTimer == null || this._tickOccasionallyTimer.Check(currentTime))
			{
				float dt2 = dt;
				if (this._tickOccasionallyTimer != null)
				{
					dt2 = this._tickOccasionallyTimer.ElapsedTime();
				}
				this._tickOccasionallyTimer = new Timer(currentTime, 0.1f + MBRandom.RandomFloat * 0.1f, true);
				this.TickOccasionally(dt2);
			}
			bool flag = false;
			foreach (Agent agent in this._nearbyAgents)
			{
				Vec3 position = agent.Position;
				if ((this._teamToCollect == BattleSideEnum.None || (agent.Team != null && agent.Team.Side == this._teamToCollect)) && agent.IsAIControlled)
				{
					if (agent.GetCurrentNavigationFaceId() == this._navMeshId)
					{
						flag = true;
						break;
					}
					if (this._isBeingUsed && position.DistanceSquared(this._pathFrameToCheck.origin) < this._radiusToCheck * this._radiusToCheck)
					{
						flag = true;
						break;
					}
					if (agent.MovementVelocity.LengthSquared > 0.01f)
					{
						Vec2 direction;
						if (this._directionToCollect == AgentPathNavMeshChecker.Direction.ForwardOnly)
						{
							direction = this._pathFrameToCheck.rotation.f.AsVec2;
						}
						else if (this._directionToCollect == AgentPathNavMeshChecker.Direction.BackwardOnly)
						{
							direction = -this._pathFrameToCheck.rotation.f.AsVec2;
						}
						else
						{
							direction = Vec2.Zero;
						}
						if (agent.HasPathThroughNavigationFaceIdFromDirection(this._navMeshId, direction))
						{
							float num = agent.GetPathDistanceToPoint(ref this._pathFrameToCheck.origin);
							if (num >= 100000f)
							{
								num = agent.Position.Distance(this._pathFrameToCheck.origin);
							}
							if (num < this._radiusToCheck * 2f || num / agent.GetMaximumForwardUnlimitedSpeed() < this._agentMoveTime)
							{
								flag = true;
							}
						}
					}
				}
			}
			if (flag)
			{
				this._isBeingUsed = true;
				this._setBeingUsedToFalseTimer = null;
			}
			else if (this._setBeingUsedToFalseTimer == null)
			{
				this._setBeingUsedToFalseTimer = new Timer(currentTime, 1f, true);
			}
			if (this._setBeingUsedToFalseTimer != null && this._setBeingUsedToFalseTimer.Check(currentTime))
			{
				this._setBeingUsedToFalseTimer = null;
				this._isBeingUsed = false;
			}
		}

		// Token: 0x060036B7 RID: 14007 RVA: 0x000E2924 File Offset: 0x000E0B24
		public void TickOccasionally(float dt)
		{
			this._nearbyAgents = this._mission.GetNearbyAgents(this._pathFrameToCheck.origin.AsVec2, this._maxDistanceCheck, this._nearbyAgents);
		}

		// Token: 0x060036B8 RID: 14008 RVA: 0x000E2953 File Offset: 0x000E0B53
		public bool HasAgentsUsingPath()
		{
			return this._isBeingUsed;
		}

		// Token: 0x04001777 RID: 6007
		private BattleSideEnum _teamToCollect;

		// Token: 0x04001778 RID: 6008
		private AgentPathNavMeshChecker.Direction _directionToCollect;

		// Token: 0x04001779 RID: 6009
		private MatrixFrame _pathFrameToCheck;

		// Token: 0x0400177A RID: 6010
		private float _radiusToCheck;

		// Token: 0x0400177B RID: 6011
		private Mission _mission;

		// Token: 0x0400177C RID: 6012
		private int _navMeshId;

		// Token: 0x0400177D RID: 6013
		private Timer _tickOccasionallyTimer;

		// Token: 0x0400177E RID: 6014
		private MBList<Agent> _nearbyAgents = new MBList<Agent>();

		// Token: 0x0400177F RID: 6015
		private bool _isBeingUsed;

		// Token: 0x04001780 RID: 6016
		private Timer _setBeingUsedToFalseTimer;

		// Token: 0x04001781 RID: 6017
		private float _maxDistanceCheck;

		// Token: 0x04001782 RID: 6018
		private float _agentMoveTime;

		// Token: 0x02000694 RID: 1684
		public enum Direction
		{
			// Token: 0x040022E8 RID: 8936
			ForwardOnly,
			// Token: 0x040022E9 RID: 8937
			BackwardOnly,
			// Token: 0x040022EA RID: 8938
			BothDirections
		}
	}
}
