using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.DotNet;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace NavalDLC.Missions.Objects
{
	// Token: 0x020000A1 RID: 161
	[ScriptComponentParams("ship_visual_only", "rope_segment")]
	internal class RopeSegment : ScriptComponentBehavior
	{
		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000C35 RID: 3125 RVA: 0x0005865C File Offset: 0x0005685C
		// (set) Token: 0x06000C36 RID: 3126 RVA: 0x00058664 File Offset: 0x00056864
		public float RuntimeLooseMultiplier { get; private set; }

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000C37 RID: 3127 RVA: 0x0005866D File Offset: 0x0005686D
		// (set) Token: 0x06000C38 RID: 3128 RVA: 0x00058675 File Offset: 0x00056875
		public bool UseDistanceAsRopeLength { get; private set; }

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000C39 RID: 3129 RVA: 0x0005867E File Offset: 0x0005687E
		// (set) Token: 0x06000C3A RID: 3130 RVA: 0x00058686 File Offset: 0x00056886
		public float BurnedClipFactor { get; set; }

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000C3B RID: 3131 RVA: 0x0005868F File Offset: 0x0005688F
		// (set) Token: 0x06000C3C RID: 3132 RVA: 0x00058697 File Offset: 0x00056897
		public bool BurnedClipReverseMode { get; set; }

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000C3D RID: 3133 RVA: 0x000586A0 File Offset: 0x000568A0
		// (set) Token: 0x06000C3E RID: 3134 RVA: 0x000586A8 File Offset: 0x000568A8
		public Mesh RopeMesh
		{
			get
			{
				return this._ropeMesh;
			}
			private set
			{
				this._ropeMesh = value;
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000C3F RID: 3135 RVA: 0x000586B1 File Offset: 0x000568B1
		// (set) Token: 0x06000C40 RID: 3136 RVA: 0x000586B9 File Offset: 0x000568B9
		public float CurrentRopeLength { get; private set; }

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000C41 RID: 3137 RVA: 0x000586C2 File Offset: 0x000568C2
		// (set) Token: 0x06000C42 RID: 3138 RVA: 0x000586CA File Offset: 0x000568CA
		public bool LinearMode { get; private set; }

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000C43 RID: 3139 RVA: 0x000586D3 File Offset: 0x000568D3
		// (set) Token: 0x06000C44 RID: 3140 RVA: 0x000586DB File Offset: 0x000568DB
		public float LooseAmount
		{
			get
			{
				return this._looseAmount;
			}
			private set
			{
				this._looseAmount = value;
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000C45 RID: 3141 RVA: 0x000586E4 File Offset: 0x000568E4
		// (set) Token: 0x06000C46 RID: 3142 RVA: 0x000586EC File Offset: 0x000568EC
		public bool IsFixed
		{
			get
			{
				return this._isFixed;
			}
			private set
			{
				this._isFixed = value;
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000C47 RID: 3143 RVA: 0x000586F5 File Offset: 0x000568F5
		// (set) Token: 0x06000C48 RID: 3144 RVA: 0x000586FD File Offset: 0x000568FD
		public int SegmentIndex
		{
			get
			{
				return this._segmentIndex;
			}
			private set
			{
				this._segmentIndex = value;
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000C49 RID: 3145 RVA: 0x00058706 File Offset: 0x00056906
		// (set) Token: 0x06000C4A RID: 3146 RVA: 0x0005870E File Offset: 0x0005690E
		public float DefaultRopeLength
		{
			get
			{
				return this._defaultRopeLength;
			}
			private set
			{
				this._defaultRopeLength = value;
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000C4B RID: 3147 RVA: 0x00058717 File Offset: 0x00056917
		// (set) Token: 0x06000C4C RID: 3148 RVA: 0x00058724 File Offset: 0x00056924
		public WeakGameEntity EndEntity
		{
			get
			{
				return this._endEntity.WeakEntity;
			}
			private set
			{
				this._endEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(value);
				this._externalEndEntitySet = (value != null);
			}
		}

		// Token: 0x06000C4D RID: 3149 RVA: 0x00058740 File Offset: 0x00056940
		private RopeSegment()
		{
			this.RuntimeLooseMultiplier = 1f;
			this.CurrentRopeLength = 12.95f;
			this.UseDistanceAsRopeLength = false;
			this.LinearMode = false;
			this.BurnedClipFactor = 0f;
			this.BurnedClipReverseMode = false;
		}

		// Token: 0x06000C4E RID: 3150 RVA: 0x00058814 File Offset: 0x00056A14
		protected override void OnEditorInit()
		{
			this.FetchEntities();
			if (this._usesPhysicsBody)
			{
				this._physicsEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(base.GameEntity.Root.GetFirstChildEntityWithTagRecursive("rope_physics_body"));
			}
		}

		// Token: 0x06000C4F RID: 3151 RVA: 0x00058858 File Offset: 0x00056A58
		protected override void OnEditorTick(float dt)
		{
			RopeSegment._physicsCheckPoints[0] = 0.15f;
			RopeSegment._physicsCheckPoints[1] = 0.5f;
			RopeSegment._physicsCheckPoints[2] = 0.85f;
			this.FetchEntities();
			if (base.GameEntity.IsVisibleIncludeParents())
			{
				this.TickAux(dt);
				return;
			}
			this._firstTick = true;
		}

		// Token: 0x06000C50 RID: 3152 RVA: 0x000588B0 File Offset: 0x00056AB0
		protected override void OnInit()
		{
			this.FetchEntities();
			if (this._usesPhysicsBody)
			{
				this._physicsEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(base.GameEntity.Root.GetFirstChildEntityWithTagRecursive("rope_physics_body"));
			}
		}

		// Token: 0x06000C51 RID: 3153 RVA: 0x000588F4 File Offset: 0x00056AF4
		protected override void OnTickParallel3(float dt)
		{
			if (base.GameEntity.IsVisibleIncludeParents())
			{
				this.TickAux(dt);
				return;
			}
			this._firstTick = true;
		}

		// Token: 0x06000C52 RID: 3154 RVA: 0x00058920 File Offset: 0x00056B20
		protected override void OnEditorVariableChanged(string variableName)
		{
			if (variableName == "Default Rope Length")
			{
				this.CurrentRopeLength = this._defaultRopeLength * 0.5f;
			}
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x00058941 File Offset: 0x00056B41
		protected override void OnRemoved(int removeReason)
		{
			base.OnRemoved(removeReason);
			this._endEntity = null;
			this._physicsEntity = null;
			this._ropeMesh = null;
		}

		// Token: 0x06000C54 RID: 3156 RVA: 0x0005895F File Offset: 0x00056B5F
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.TickParallel3;
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x00058964 File Offset: 0x00056B64
		private void FetchEntities()
		{
			this._ropeSegmentCosmetics.Clear();
			this._physicsEntity = null;
			foreach (WeakGameEntity weakGameEntity in base.GameEntity.GetChildren())
			{
				RopeSegmentCosmetics firstScriptOfType = weakGameEntity.GetFirstScriptOfType<RopeSegmentCosmetics>();
				if (firstScriptOfType != null)
				{
					this._ropeSegmentCosmetics.Add(firstScriptOfType);
					firstScriptOfType.GameEntity.SetDoNotCheckVisibility(true);
				}
			}
			if (base.GameEntity.Parent != null && !this._externalEndEntitySet)
			{
				this._endEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(base.GameEntity.Parent.GetFirstChildEntityWithTag("simple_rope_end"));
			}
			this._ropeMesh = base.GameEntity.GetFirstMesh();
			if (this._ropeMesh != null)
			{
				this._ropeMesh.SetupAdditionalBoneBuffer(2);
			}
			base.GameEntity.SetBoundingboxDirty();
			base.GameEntity.SetDoNotCheckVisibility(true);
			if (this._ropeMesh != null)
			{
				Mesh ropeMesh = this._ropeMesh;
				int boneIndex = 1;
				MatrixFrame matrixFrame = MatrixFrame.Identity;
				ropeMesh.SetAdditionalBoneFrame(boneIndex, matrixFrame);
			}
			if (this._ropeMesh != null && this._endEntity != null && this._ropeSegmentCosmetics.Count > 0)
			{
				this._ropeSegmentCosmeticsDxCached.Clear();
				Vec3 startPosition = new Vec3(0f, 0f, 0f, -1f);
				MatrixFrame matrixFrame = base.GameEntity.GetGlobalFrame();
				Vec3 vec = matrixFrame.TransformToLocalNonOrthogonal(this._endEntity.GetGlobalFrame().origin);
				Vec3 vectorArgument = this._ropeMesh.GetVectorArgument();
				float num = vectorArgument.x * vectorArgument.z;
				this.FillBridgeCurveAccessData(startPosition, vec, num);
				foreach (RopeSegmentCosmetics ropeSegmentCosmetics in this._ropeSegmentCosmetics)
				{
					float currentLength = MathF.Clamp(ropeSegmentCosmetics.RopeLocalPosition, 0f, 1f) * num;
					this._ropeSegmentCosmeticsDxCached.Add(this.GetCurveDxFromDt(startPosition, currentLength));
				}
			}
		}

		// Token: 0x06000C56 RID: 3158 RVA: 0x00058BB8 File Offset: 0x00056DB8
		private void TickAux(float dt)
		{
			if (this._endEntity == null || this._ropeMesh == null)
			{
				return;
			}
			this._cumulativeTime += dt;
			Vec3 vec = new Vec3(0f, 0f, 0f, -1f);
			Vec3 vec2 = base.GameEntity.GetGlobalFrame().TransformToLocalNonOrthogonal(this._endEntity.GetGlobalFrame().origin);
			this.SetRopeShaderParams(vec, vec2);
			this.TickSwingPhysics(dt, vec, vec2);
			this.TickCosmetics(vec, vec2);
		}

		// Token: 0x06000C57 RID: 3159 RVA: 0x00058C50 File Offset: 0x00056E50
		private void SetRopeShaderParams(Vec3 startPosition, Vec3 endPosition)
		{
			MatrixFrame identity = MatrixFrame.Identity;
			identity.rotation.s = startPosition;
			identity.origin = endPosition;
			float num = (endPosition - startPosition).Normalize();
			this._ropeMesh.SetAdditionalBoneFrame(0, identity);
			float num2 = 0f;
			if (!this.LinearMode)
			{
				num2 = this._looseAmount;
			}
			float x = base.GameEntity.GetGlobalFrame().rotation.GetScaleVector().x;
			num2 = num2 * this.RuntimeLooseMultiplier * x;
			num2 = MathF.Max(0.005f, num2);
			float w = this._ropeMesh.GetVectorArgument().w;
			if (this._isFixed || this.UseDistanceAsRopeLength)
			{
				this._ropeMesh.SetVectorArgument(num + num2, 25.9f, 1f, w);
				return;
			}
			float num3 = num + num2;
			float num4 = this._defaultRopeLength - num3;
			float vectorArgument = 1f - num4 / this._defaultRopeLength;
			this._ropeMesh.SetVectorArgument(num3, 25.9f, vectorArgument, w);
		}

		// Token: 0x06000C58 RID: 3160 RVA: 0x00058D5C File Offset: 0x00056F5C
		private float GetCurveDxFromDt(Vec3 startPosition, float currentLength)
		{
			int num = Array.BinarySearch<KeyValuePair<float, Vec3>>(this._bridgeCurveLinearAccessCache, new KeyValuePair<float, Vec3>(currentLength, Vec3.Zero), RopeSegment._cacheCompareDelegate);
			float num2 = 0.14285715f;
			if (num >= 0)
			{
				return (float)num * num2;
			}
			int num3 = ~num;
			int num4 = num3 - 1;
			KeyValuePair<float, Vec3> keyValuePair = this._bridgeCurveLinearAccessCache[num4];
			KeyValuePair<float, Vec3> keyValuePair2 = this._bridgeCurveLinearAccessCache[num3];
			return ((currentLength - keyValuePair.Key) / (keyValuePair2.Key - keyValuePair.Key) + (float)num4) * num2;
		}

		// Token: 0x06000C59 RID: 3161 RVA: 0x00058DD8 File Offset: 0x00056FD8
		private Vec3 GetCurvePositionFromLength(Vec3 startPosition, float currentLength)
		{
			int num = Array.BinarySearch<KeyValuePair<float, Vec3>>(this._bridgeCurveLinearAccessCache, new KeyValuePair<float, Vec3>(currentLength, Vec3.Zero), RopeSegment._cacheCompareDelegate);
			if (num >= 0)
			{
				return this._bridgeCurveLinearAccessCache[num].Value;
			}
			int num2 = ~num;
			int num3 = num2 - 1;
			KeyValuePair<float, Vec3> keyValuePair = this._bridgeCurveLinearAccessCache[num3];
			KeyValuePair<float, Vec3> keyValuePair2 = this._bridgeCurveLinearAccessCache[num2];
			float alpha = (currentLength - keyValuePair.Key) / (keyValuePair2.Key - keyValuePair.Key);
			Vec3 vec = Vec3.Lerp(keyValuePair.Value, keyValuePair2.Value, alpha);
			if (!this.LinearMode)
			{
				Vec3 vec2 = vec - startPosition;
				vec = this._currentFrameSwingFrame.TransformToLocal(vec2) + startPosition;
			}
			return vec;
		}

		// Token: 0x06000C5A RID: 3162 RVA: 0x00058E94 File Offset: 0x00057094
		private void FillBridgeCurveAccessData(in Vec3 plankTargetOrigin, in Vec3 plankSourceOrigin, in float curvedLength)
		{
			this._bridgeCurveLinearAccessCache[0] = new KeyValuePair<float, Vec3>(0f, plankTargetOrigin);
			Vec3 v = plankTargetOrigin;
			float num = 0.14285715f;
			float num2 = 0f;
			for (int i = 1; i < 7; i++)
			{
				Vec3 vec = RopeSegment.CalculateAutoCurvePosition(plankTargetOrigin, plankSourceOrigin, curvedLength, (float)i * num);
				float num3 = vec.Distance(v);
				num2 += num3;
				this._bridgeCurveLinearAccessCache[i] = new KeyValuePair<float, Vec3>(num2, vec);
				v = vec;
			}
			this._bridgeCurveLinearAccessCache[7] = new KeyValuePair<float, Vec3>(curvedLength, plankSourceOrigin);
		}

		// Token: 0x06000C5B RID: 3163 RVA: 0x00058F34 File Offset: 0x00057134
		private void TickCosmetics(Vec3 startPoint, Vec3 endPoint)
		{
			Vec3 vectorArgument = this._ropeMesh.GetVectorArgument();
			float num = vectorArgument.x * vectorArgument.z;
			if (this._ropeSegmentCosmetics.Count > 0 && !this.LinearMode && this._dynamicMode)
			{
				this.FillBridgeCurveAccessData(startPoint, endPoint, num);
			}
			for (int i = 0; i < this._ropeSegmentCosmetics.Count; i++)
			{
				RopeSegmentCosmetics ropeSegmentCosmetics = this._ropeSegmentCosmetics[i];
				WeakGameEntity gameEntity = ropeSegmentCosmetics.GameEntity;
				MatrixFrame globalFrame = gameEntity.GetGlobalFrame();
				Vec3 vec = Vec3.Zero;
				MatrixFrame globalFrame2;
				if (this.LinearMode)
				{
					vec = Vec3.Lerp(startPoint, endPoint, MathF.Clamp(ropeSegmentCosmetics.RopeLocalPosition, 0f, 1f));
					if (ropeSegmentCosmetics.IsBurningNode)
					{
						Vec3 s = endPoint - startPoint;
						globalFrame2 = base.GameEntity.GetGlobalFrame();
						s = globalFrame2.rotation.TransformToParent(s);
						if ((double)s.LengthSquared > 0.0001)
						{
							s.Normalize();
							globalFrame.rotation.s = s;
							globalFrame.rotation.f = -globalFrame.rotation.s.CrossProductWithUp();
							globalFrame.rotation.f.Normalize();
							globalFrame.rotation.u = Vec3.CrossProduct(globalFrame.rotation.s, globalFrame.rotation.f);
						}
					}
				}
				else
				{
					float num2 = MathF.Clamp(ropeSegmentCosmetics.RopeLocalPosition, 0f, 1f) * num;
					if (this._dynamicMode)
					{
						vec = this.GetCurvePositionFromLength(startPoint, num2);
					}
					else
					{
						float dx = this._ropeSegmentCosmeticsDxCached[i];
						vec = RopeSegment.CalculateAutoCurvePosition(startPoint, endPoint, num, dx);
						Vec3 vec2 = vec - startPoint;
						vec = this._currentFrameSwingFrame.TransformToLocal(vec2) + startPoint;
					}
					if (ropeSegmentCosmetics.IsBurningNode)
					{
						Vec3 s2 = this.GetCurvePositionFromLength(startPoint, MathF.Min(num2 + 0.1f, num)) - vec;
						globalFrame2 = base.GameEntity.GetGlobalFrame();
						s2 = globalFrame2.rotation.TransformToParent(s2);
						if ((double)s2.LengthSquared > 1E-06)
						{
							s2.Normalize();
							globalFrame.rotation.s = s2;
							globalFrame.rotation.f = -globalFrame.rotation.s.CrossProductWithUp();
							globalFrame.rotation.f.Normalize();
							globalFrame.rotation.u = Vec3.CrossProduct(globalFrame.rotation.s, globalFrame.rotation.f);
						}
					}
				}
				globalFrame2 = base.GameEntity.GetGlobalFrame();
				globalFrame.origin = globalFrame2.TransformToParent(vec);
				gameEntity.SetGlobalFrame(globalFrame, true);
			}
		}

		// Token: 0x06000C5C RID: 3164 RVA: 0x00059214 File Offset: 0x00057414
		private bool CheckPhysicsEntity(in Vec3 startPosition, in Vec3 endPosition, float currentRotation, float nextRotation, float ropeLength)
		{
			Vec3 vec = endPosition - startPosition;
			vec.Normalize();
			MatrixFrame identity = MatrixFrame.Identity;
			identity.rotation.RotateAboutAnArbitraryVector(vec, currentRotation);
			MatrixFrame identity2 = MatrixFrame.Identity;
			identity2.rotation.RotateAboutAnArbitraryVector(vec, nextRotation);
			foreach (float dx in RopeSegment._physicsCheckPoints)
			{
				Vec3 vec2 = RopeSegment.CalculateAutoCurvePosition(startPosition, endPosition, ropeLength, dx);
				Vec3 v = vec2;
				Vec3 vec3 = vec2 - startPosition;
				vec2 = identity.TransformToParent(vec3) + startPosition;
				vec3 = v - startPosition;
				v = identity2.TransformToParent(vec3) + startPosition;
				Vec3 rayDirection = v - vec2;
				float num = rayDirection.Normalize();
				if (num >= 0.0001f)
				{
					num += 0.02f;
					float num2 = 0f;
					if (this._physicsEntity.RayHitEntity(base.GameEntity.GetGlobalFrame().TransformToParent(vec2), rayDirection, num, ref num2) && num > num2)
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x00059354 File Offset: 0x00057554
		private void TickSwingPhysics(float dt, Vec3 startPoint, Vec3 endPoint)
		{
			if (this._ropeMesh == null || this._endEntity == null || (double)this._looseAmount < 1E-07 || dt == 0f)
			{
				this._currentFrameSwingFrame = MatrixFrame.Identity;
				return;
			}
			if (this._tickRemainingForPhysics > 0)
			{
				this._tickRemainingForPhysics--;
				return;
			}
			WeakGameEntity parent = base.GameEntity.Parent;
			if (parent != null && dt > 0f && !this.LinearMode)
			{
				MatrixFrame globalFrame = parent.Root.GetGlobalFrame();
				Vec3 vec = endPoint - startPoint;
				Vec3 vec2 = base.GameEntity.GetLocalFrame().TransformToParent(startPoint);
				vec.Normalize();
				if ((double)vec.Length < 1E-09)
				{
					return;
				}
				Vec3 vectorArgument = this._ropeMesh.GetVectorArgument();
				float num = vectorArgument.x * vectorArgument.z;
				bool firstTick = this._firstTick;
				if (this._firstTick)
				{
					Vec3 previousPosition = vec2;
					this._previousPosition = previousPosition;
					this._prevParentFrame = globalFrame;
					this._firstTick = false;
				}
				Vec3 v = vec.CrossProductWithUp();
				v.Normalize();
				if (false)
				{
					Vec3 vec3 = this._prevParentFrame.TransformToLocalNonOrthogonal(globalFrame).TransformToParent(vec2) - vec2;
					if (firstTick)
					{
						this._previousChangeDueToShip = vec3;
					}
					Vec3 v2 = (vec3 - this._previousChangeDueToShip) * 0.0003f / dt;
					this._previousChangeDueToShip = vec3;
					float num2 = v2.Normalize();
					num2 = MathF.Clamp(num2, 0f, 1f);
					float num3 = Vec3.DotProduct(-v2, v);
					if (MathF.IsValidValue(num3))
					{
						if (MathF.Abs(num3) > 0f)
						{
							float num4 = (float)MathF.Sign(num3);
							num3 = MathF.Max((MathF.Abs(num3) - 0.6f) * 2.5f, 0f) * num4 * num2;
						}
						this._pendulumVelocity -= num3 * this._swingMultiplier * 0.25f;
					}
				}
				if (this._pendulumCurrentRotation > 0f)
				{
					float num5 = MBMath.SmoothStep(0f, 0.1f, this._pendulumCurrentRotation);
					this._pendulumVelocity -= dt * 2f * num5 * 1.027f * 0.3f;
				}
				else
				{
					float num6 = MBMath.SmoothStep(0f, -0.1f, this._pendulumCurrentRotation);
					this._pendulumVelocity += dt * 2f * num6 * 1.027f * 0.3f;
				}
				float num7 = MathF.Lerp(1f, 0.5f, dt * 4f, 1E-05f);
				this._pendulumVelocity *= num7;
				Vec3 vec4 = new Vec3(MathF.Pow(MathF.Cos(startPoint.x * 0.5f + this._cumulativeTime * 0.45f), 10f), MathF.Pow(MathF.Cos(startPoint.y * 1.2f + this._cumulativeTime * 0.65f), 10f), MathF.Pow(MathF.Cos(startPoint.z * 3.5f + this._cumulativeTime * 0.35f), 10f), -1f);
				vec4.Normalize();
				float a = MathF.Clamp(MathF.Cos(startPoint.x * 0.5f + this._cumulativeTime * 2.5f) - 0.95f, 0f, 1f) * 4.5f;
				a = MathF.Max(a, 0f);
				float num8 = MathF.Clamp(MathF.Cos(startPoint.y * 0.9f + this._cumulativeTime * 2.5f) - 0.95f, 0f, 1f) * 4.9f;
				num8 = MathF.Max(num8, 0f);
				float num9 = 1f + MathF.Cos(startPoint.z * 0.3f + this._cumulativeTime * 0.345f);
				float num10 = MathF.Min(base.GameEntity.GetGlobalWindStrengthVectorOfScene().Length, 5f) * MathF.Max(a, num8) * num9 * dt / MathF.Max(1f, num);
				this._pendulumVelocity += num10 * 6.8f * this._swingMultiplier;
				float num11 = this._pendulumVelocity * dt * 50f;
				if (this._physicsEntity != null && !this.CheckPhysicsEntity(startPoint, endPoint, this._pendulumCurrentRotation, this._pendulumCurrentRotation + num11, num))
				{
					this._pendulumVelocity *= -0.95f;
					num11 *= -1.25f;
				}
				float num12 = (float)MathF.Sign(this._pendulumVelocity);
				float num13 = MathF.Abs(this._pendulumVelocity);
				num13 = MathF.Min(num13, 0.06f);
				this._pendulumVelocity = num13 * num12;
				this._pendulumCurrentRotation += num11;
				if (!MathF.IsValidValue(this._pendulumCurrentRotation))
				{
					this._pendulumCurrentRotation = 0f;
				}
				if (!MathF.IsValidValue(this._pendulumVelocity))
				{
					this._pendulumVelocity = 0f;
				}
				for (;;)
				{
					if (this._pendulumCurrentRotation > 3.1415927f)
					{
						this._pendulumCurrentRotation -= 6.2831855f;
					}
					else
					{
						if (this._pendulumCurrentRotation >= -3.1415927f)
						{
							break;
						}
						this._pendulumCurrentRotation += 6.2831855f;
					}
				}
				this._previousVelocity = (startPoint - this._previousPosition) / dt;
				this._previousPosition = startPoint;
				this._prevParentFrame = globalFrame;
				Vec3 vec5 = startPoint - endPoint;
				vec5.Normalize();
				this._currentFrameSwingFrame = MatrixFrame.Identity;
				this._currentFrameSwingFrame.rotation.RotateAboutAnArbitraryVector(vec5, this._pendulumCurrentRotation);
			}
			else
			{
				this._currentFrameSwingFrame = MatrixFrame.Identity;
			}
			this._ropeMesh.SetAdditionalBoneFrame(1, this._currentFrameSwingFrame);
		}

		// Token: 0x06000C5E RID: 3166 RVA: 0x00059950 File Offset: 0x00057B50
		public void ShiftRope(float meters)
		{
			Vec3 vectorArgument = this._ropeMesh.GetVectorArgument();
			float num = vectorArgument.z * vectorArgument.x;
			if (num > 0f)
			{
				float num2 = meters / num;
				foreach (RopeSegmentCosmetics ropeSegmentCosmetics in this._ropeSegmentCosmetics)
				{
					ropeSegmentCosmetics.RopeLocalPosition += num2;
				}
			}
		}

		// Token: 0x06000C5F RID: 3167 RVA: 0x000599D0 File Offset: 0x00057BD0
		public void ApplyBoundingBox(MatrixFrame parentFrame, ref BoundingBox bb)
		{
			MatrixFrame globalFrame = base.GameEntity.GetGlobalFrame();
			Vec3 v = parentFrame.TransformToLocalNonOrthogonal(globalFrame.origin);
			Vec3 vec = v + Vec3.One * 0.25f;
			bb.RelaxMinMaxWithPoint(vec);
			vec = v - Vec3.One * 0.25f;
			bb.RelaxMinMaxWithPoint(vec);
			if (this._endEntity != null)
			{
				globalFrame = this._endEntity.GetGlobalFrame();
				Vec3 v2 = parentFrame.TransformToLocalNonOrthogonal(globalFrame.origin);
				vec = v2 + Vec3.One * 0.25f;
				bb.RelaxMinMaxWithPoint(vec);
				vec = v2 - Vec3.One * 0.25f;
				bb.RelaxMinMaxWithPoint(vec);
			}
		}

		// Token: 0x06000C60 RID: 3168 RVA: 0x00059A9F File Offset: 0x00057C9F
		public void SetUseDistanceAsRopeLength()
		{
			this.UseDistanceAsRopeLength = true;
		}

		// Token: 0x06000C61 RID: 3169 RVA: 0x00059AA8 File Offset: 0x00057CA8
		public void SetEndEntity(WeakGameEntity entity)
		{
			this._endEntity = TaleWorlds.Engine.GameEntity.CreateFromWeakEntity(entity);
			this._externalEndEntitySet = (entity != null);
		}

		// Token: 0x06000C62 RID: 3170 RVA: 0x00059AC3 File Offset: 0x00057CC3
		public void SetAsFixedEntity()
		{
			this._isFixed = true;
		}

		// Token: 0x06000C63 RID: 3171 RVA: 0x00059ACC File Offset: 0x00057CCC
		public void AddRope(float value)
		{
			this.CurrentRopeLength += value;
		}

		// Token: 0x06000C64 RID: 3172 RVA: 0x00059ADC File Offset: 0x00057CDC
		public void SetLinearMode(bool value)
		{
			this.LinearMode = value;
		}

		// Token: 0x06000C65 RID: 3173 RVA: 0x00059AE5 File Offset: 0x00057CE5
		public void SetRuntimeLooseMultiplier(float value)
		{
			this.RuntimeLooseMultiplier = value;
		}

		// Token: 0x06000C66 RID: 3174 RVA: 0x00059AF0 File Offset: 0x00057CF0
		public void FillBurningRecordForSegment(BurningSystem system, string prefabName, float nodeLength, bool reversePlacement)
		{
			float num = base.GameEntity.GetGlobalFrame().origin.Distance(this._endEntity.GetGlobalFrame().origin);
			int num2 = (int)(num / nodeLength);
			float num3 = nodeLength / (num * 2f);
			for (int i = 0; i < num2; i++)
			{
				GameEntity gameEntity = TaleWorlds.Engine.GameEntity.Instantiate(base.GameEntity.Scene, prefabName, true, true, "");
				if (!(gameEntity == null))
				{
					base.GameEntity.AddChild(gameEntity.WeakEntity, false);
					BurningNode firstScriptOfType = gameEntity.GetFirstScriptOfType<BurningNode>();
					if (firstScriptOfType != null)
					{
						system.AddNewNode(firstScriptOfType);
					}
					if (MBRandom.RandomFloat > 0.82f)
					{
						firstScriptOfType.EnableSparks();
					}
					gameEntity.CreateAndAddScriptComponent("rope_segment_cosmetics", true);
					RopeSegmentCosmetics firstScriptOfType2 = gameEntity.GetFirstScriptOfType<RopeSegmentCosmetics>();
					firstScriptOfType2.RopeLocalPosition = num3 + (float)i * nodeLength / num;
					this._ropeSegmentCosmetics.Add(firstScriptOfType2);
					if (reversePlacement)
					{
						firstScriptOfType2.RopeLocalPosition = 1f - firstScriptOfType2.RopeLocalPosition;
					}
				}
			}
			this._dynamicMode = true;
		}

		// Token: 0x06000C67 RID: 3175 RVA: 0x00059C09 File Offset: 0x00057E09
		public bool DeregisterRopeSegmentCosmetics(RopeSegmentCosmetics cosmetics)
		{
			if (this._ropeSegmentCosmetics.IndexOf(cosmetics) != -1)
			{
				this._ropeSegmentCosmetics.Remove(cosmetics);
				return true;
			}
			return false;
		}

		// Token: 0x06000C68 RID: 3176 RVA: 0x00059C2A File Offset: 0x00057E2A
		public void SetAsDynamic()
		{
			this._dynamicMode = true;
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x00059C34 File Offset: 0x00057E34
		public void SetAlpha(float value)
		{
			if (this._ropeMesh != null)
			{
				if (value <= 0f)
				{
					base.GameEntity.SetVisibilityExcludeParents(false);
					return;
				}
				base.GameEntity.SetVisibilityExcludeParents(true);
				this._ropeMesh.SetColorAlpha((uint)(MathF.Clamp(value, 0f, 1f) * 255f));
			}
		}

		// Token: 0x06000C6A RID: 3178 RVA: 0x00059C98 File Offset: 0x00057E98
		public static Vec3 CalculateAutoCurvePosition(Vec3 startPos, Vec3 endPos, float ropeLength, float dx)
		{
			Vec2 v = startPos.AsVec2 - endPos.AsVec2;
			float num = MathF.Clamp((v.Length - 0.4f) / 0.2f, 0f, 1f);
			Vec3 vec = Vec3.Lerp(startPos, endPos, dx);
			if (num < 1E-06f)
			{
				return vec;
			}
			if (startPos.z > endPos.z)
			{
				Vec3 vec2 = startPos;
				startPos = endPos;
				endPos = vec2;
				dx = 1f - dx;
				v *= -1f;
			}
			ropeLength = MathF.Max(ropeLength, v.Length);
			float length = v.Length;
			float num2 = (startPos.z - endPos.z) / length;
			ropeLength /= length;
			float num3 = MathF.Sqrt(ropeLength * ropeLength - num2 * num2);
			float num4 = 1f;
			for (int i = 0; i < 10; i++)
			{
				float num5 = num4;
				float num6 = (float)Math.Sinh((double)num5);
				float num7 = (float)Math.Cosh((double)num5);
				float num8 = num5 - (num3 - num6 / num5) / (num6 / (num5 * num5) - num7 / num5);
				if (!MathF.IsValidValue(num8))
				{
					break;
				}
				num4 = num8;
			}
			float num9 = 1f / (2f * num4);
			float num10 = (1f - MathF.Log((ropeLength - num2) / (ropeLength + num2)) * num9) * 0.5f;
			float num11 = -Math.Abs(num2) * 0.5f - ropeLength * 0.5f * (1f / (float)Math.Tanh((double)num4));
			float num12 = num9 * (float)Math.Cosh((double)((dx - num10) / num9)) + num11;
			Vec3 v2 = Vec3.Lerp(startPos, endPos, dx);
			v2.z = endPos.z + num12 * length;
			if (!v2.IsValid)
			{
				return vec;
			}
			return Vec3.Lerp(vec, v2, num);
		}

		// Token: 0x04000716 RID: 1814
		private const int BridgeCurveLinearSampleCount = 8;

		// Token: 0x04000717 RID: 1815
		private const string PhysicsEntityTag = "rope_physics_body";

		// Token: 0x04000718 RID: 1816
		private static readonly Comparer<KeyValuePair<float, Vec3>> _cacheCompareDelegate = Comparer<KeyValuePair<float, Vec3>>.Create((KeyValuePair<float, Vec3> x, KeyValuePair<float, Vec3> y) => x.Key.CompareTo(y.Key));

		// Token: 0x04000719 RID: 1817
		private static float[] _physicsCheckPoints = new float[]
		{
			0.05f,
			0.5f,
			0.93f
		};

		// Token: 0x0400071A RID: 1818
		[EditableScriptComponentVariable(true, "Segment Index")]
		private int _segmentIndex;

		// Token: 0x0400071B RID: 1819
		[EditableScriptComponentVariable(true, "Is Fixed")]
		private bool _isFixed;

		// Token: 0x0400071C RID: 1820
		[EditableScriptComponentVariable(true, "Loose Amount")]
		private float _looseAmount = 0.1f;

		// Token: 0x0400071D RID: 1821
		[EditableScriptComponentVariable(true, "Default Rope Length")]
		private float _defaultRopeLength = 25.9f;

		// Token: 0x0400071E RID: 1822
		[EditableScriptComponentVariable(true, "Uses Physics Body")]
		private bool _usesPhysicsBody;

		// Token: 0x0400071F RID: 1823
		[EditableScriptComponentVariable(true, "Swing Multiplier")]
		private float _swingMultiplier = 1f;

		// Token: 0x04000720 RID: 1824
		private KeyValuePair<float, Vec3>[] _bridgeCurveLinearAccessCache = new KeyValuePair<float, Vec3>[8];

		// Token: 0x04000721 RID: 1825
		private bool _firstTick = true;

		// Token: 0x04000722 RID: 1826
		private Vec3 _previousPosition = Vec3.Zero;

		// Token: 0x04000723 RID: 1827
		private Vec3 _previousVelocity = Vec3.Zero;

		// Token: 0x04000724 RID: 1828
		private MatrixFrame _prevParentFrame = MatrixFrame.Identity;

		// Token: 0x04000725 RID: 1829
		private float _pendulumVelocity;

		// Token: 0x04000726 RID: 1830
		private float _pendulumCurrentRotation;

		// Token: 0x04000727 RID: 1831
		private int _tickRemainingForPhysics = 30;

		// Token: 0x04000728 RID: 1832
		private GameEntity _endEntity;

		// Token: 0x04000729 RID: 1833
		private GameEntity _physicsEntity;

		// Token: 0x0400072A RID: 1834
		private Mesh _ropeMesh;

		// Token: 0x0400072B RID: 1835
		private bool _externalEndEntitySet;

		// Token: 0x0400072C RID: 1836
		private float _cumulativeTime;

		// Token: 0x0400072D RID: 1837
		private MatrixFrame _currentFrameSwingFrame = MatrixFrame.Identity;

		// Token: 0x0400072E RID: 1838
		private Vec3 _previousChangeDueToShip = Vec3.Zero;

		// Token: 0x0400072F RID: 1839
		private List<RopeSegmentCosmetics> _ropeSegmentCosmetics = new List<RopeSegmentCosmetics>();

		// Token: 0x04000730 RID: 1840
		private bool _dynamicMode;

		// Token: 0x04000731 RID: 1841
		private List<float> _ropeSegmentCosmeticsDxCached = new List<float>();
	}
}
