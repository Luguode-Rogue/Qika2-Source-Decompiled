using System;
using System.Collections.Generic;
using TaleWorlds.Engine;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.View.Scripts
{
	// Token: 0x0200005E RID: 94
	public class PopupSceneCameraPath : ScriptComponentBehavior
	{
		// Token: 0x06000389 RID: 905 RVA: 0x0001AB95 File Offset: 0x00018D95
		protected override void OnInit()
		{
			base.OnInit();
			base.SetScriptComponentToTick(this.GetTickRequirement());
		}

		// Token: 0x0600038A RID: 906 RVA: 0x0001ABA9 File Offset: 0x00018DA9
		protected override void OnEditorInit()
		{
			base.OnEditorInit();
		}

		// Token: 0x0600038B RID: 907 RVA: 0x0001ABB4 File Offset: 0x00018DB4
		public void Initialize()
		{
			if (this.SkeletonName != "" && (base.GameEntity.Skeleton == null || base.GameEntity.Skeleton.GetName() != this.SkeletonName))
			{
				base.GameEntity.CreateSimpleSkeleton(this.SkeletonName);
			}
			else if (this.SkeletonName == "" && base.GameEntity.Skeleton != null)
			{
				base.GameEntity.RemoveSkeleton();
			}
			if (this.LookAtEntity != "")
			{
				this._lookAtEntity = base.GameEntity.Scene.GetFirstEntityWithName(this.LookAtEntity);
			}
			this._transitionState[0].path = ((this.InitialPath == "") ? null : base.GameEntity.Scene.GetPathWithName(this.InitialPath));
			this._transitionState[0].animationName = this.InitialAnimationClip;
			this._transitionState[0].startTime = this.InitialPathStartTime;
			this._transitionState[0].duration = this.InitialPathDuration;
			this._transitionState[0].interpolation = this.InitialInterpolation;
			this._transitionState[0].fadeCamera = this.InitialFadeOut;
			this._transitionState[0].soundEvent = this.InitialSound;
			this._transitionState[1].path = ((this.PositivePath == "") ? null : base.GameEntity.Scene.GetPathWithName(this.PositivePath));
			this._transitionState[1].animationName = this.PositiveAnimationClip;
			this._transitionState[1].startTime = this.PositivePathStartTime;
			this._transitionState[1].duration = this.PositivePathDuration;
			this._transitionState[1].interpolation = this.PositiveInterpolation;
			this._transitionState[1].fadeCamera = this.PositiveFadeOut;
			this._transitionState[1].soundEvent = this.PositiveSound;
			this._transitionState[2].path = ((this.NegativePath == "") ? null : base.GameEntity.Scene.GetPathWithName(this.NegativePath));
			this._transitionState[2].animationName = this.NegativeAnimationClip;
			this._transitionState[2].startTime = this.NegativePathStartTime;
			this._transitionState[2].duration = this.NegativePathDuration;
			this._transitionState[2].interpolation = this.NegativeInterpolation;
			this._transitionState[2].fadeCamera = this.NegativeFadeOut;
			this._transitionState[2].soundEvent = this.NegativeSound;
			MatrixFrame identity = MatrixFrame.Identity;
			identity.origin = base.GameEntity.GlobalPosition;
			SoundManager.SetListenerFrame(identity);
			List<GameEntity> list = new List<GameEntity>();
			base.Scene.GetAllEntitiesWithScriptComponent<PopupSceneSkeletonAnimationScript>(ref list);
			list.ForEach(delegate(GameEntity e)
			{
				this._skeletonAnims.Add(e.GetFirstScriptOfType<PopupSceneSkeletonAnimationScript>());
			});
			this._skeletonAnims.ForEach(delegate(PopupSceneSkeletonAnimationScript s)
			{
				s.Initialize();
			});
		}

		// Token: 0x0600038C RID: 908 RVA: 0x0001AF50 File Offset: 0x00019150
		private void SetState(int state)
		{
			if (base.GameEntity.Skeleton != null && !string.IsNullOrEmpty(this._transitionState[state].animationName))
			{
				base.GameEntity.Skeleton.SetAnimationAtChannel(this._transitionState[state].animationName, 0, 1f, -1f, 0f);
			}
			this._currentState = state;
			this._transitionState[state].alpha = 0f;
			if (this._transitionState[state].path != null)
			{
				this._transitionState[state].totalDistance = this._transitionState[state].path.GetTotalLength();
			}
			if (this._transitionState[state].soundEvent != "")
			{
				SoundEvent activeSoundEvent = this._activeSoundEvent;
				if (activeSoundEvent != null)
				{
					activeSoundEvent.Stop();
				}
				this._activeSoundEvent = SoundEvent.CreateEventFromString(this._transitionState[state].soundEvent, null);
				if (this._isReady)
				{
					SoundEvent activeSoundEvent2 = this._activeSoundEvent;
					if (activeSoundEvent2 != null)
					{
						activeSoundEvent2.Play();
					}
				}
			}
			this.UpdateCamera(0f, ref this._transitionState[state]);
			this._skeletonAnims.ForEach(delegate(PopupSceneSkeletonAnimationScript s)
			{
				s.SetState(state);
			});
		}

		// Token: 0x0600038D RID: 909 RVA: 0x0001B0EE File Offset: 0x000192EE
		public void SetInitialState()
		{
			this.SetState(0);
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0001B0F7 File Offset: 0x000192F7
		public void SetPositiveState()
		{
			this.SetState(1);
		}

		// Token: 0x0600038F RID: 911 RVA: 0x0001B100 File Offset: 0x00019300
		public void SetNegativeState()
		{
			this.SetState(2);
		}

		// Token: 0x06000390 RID: 912 RVA: 0x0001B109 File Offset: 0x00019309
		public void SetIsReady(bool isReady)
		{
			if (this._isReady != isReady)
			{
				if (isReady)
				{
					SoundEvent activeSoundEvent = this._activeSoundEvent;
					if (activeSoundEvent != null && !activeSoundEvent.IsPlaying())
					{
						this._activeSoundEvent.Play();
					}
				}
				this._isReady = isReady;
			}
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0001B141 File Offset: 0x00019341
		public float GetCameraFade()
		{
			return this._cameraFadeValue;
		}

		// Token: 0x06000392 RID: 914 RVA: 0x0001B14C File Offset: 0x0001934C
		public void Destroy()
		{
			SoundEvent activeSoundEvent = this._activeSoundEvent;
			if (activeSoundEvent != null)
			{
				activeSoundEvent.Stop();
			}
			for (int i = 0; i < 3; i++)
			{
				this._transitionState[i].path = null;
			}
		}

		// Token: 0x06000393 RID: 915 RVA: 0x0001B188 File Offset: 0x00019388
		private float InQuadBlend(float t)
		{
			return t * t;
		}

		// Token: 0x06000394 RID: 916 RVA: 0x0001B18D File Offset: 0x0001938D
		private float OutQuadBlend(float t)
		{
			return t * (2f - t);
		}

		// Token: 0x06000395 RID: 917 RVA: 0x0001B198 File Offset: 0x00019398
		private float InOutQuadBlend(float t)
		{
			if (t >= 0.5f)
			{
				return -1f + (4f - 2f * t) * t;
			}
			return 2f * t * t;
		}

		// Token: 0x06000396 RID: 918 RVA: 0x0001B1C4 File Offset: 0x000193C4
		private MatrixFrame CreateLookAt(Vec3 position, Vec3 target, Vec3 upVector)
		{
			Vec3 vec = target - position;
			vec.Normalize();
			Vec3 vec2 = Vec3.CrossProduct(vec, upVector);
			vec2.Normalize();
			Vec3 vec3 = Vec3.CrossProduct(vec2, vec);
			float x = vec2.x;
			float y = vec2.y;
			float z = vec2.z;
			float <<EMPTY_NAME>> = 0f;
			float x2 = vec3.x;
			float y2 = vec3.y;
			float z2 = vec3.z;
			float 2 = 0f;
			float 3 = -vec.x;
			float 4 = -vec.y;
			float 5 = -vec.z;
			float 6 = 0f;
			float x3 = position.x;
			float y3 = position.y;
			float z3 = position.z;
			float 7 = 1f;
			return new MatrixFrame(x, y, z, <<EMPTY_NAME>>, x2, y2, z2, 2, 3, 4, 5, 6, x3, y3, z3, 7);
		}

		// Token: 0x06000397 RID: 919 RVA: 0x0001B297 File Offset: 0x00019497
		private float Clamp(float x, float a, float b)
		{
			if (x < a)
			{
				return a;
			}
			if (x <= b)
			{
				return x;
			}
			return b;
		}

		// Token: 0x06000398 RID: 920 RVA: 0x0001B2A6 File Offset: 0x000194A6
		private float SmoothStep(float edge0, float edge1, float x)
		{
			x = this.Clamp((x - edge0) / (edge1 - edge0), 0f, 1f);
			return x * x * (3f - 2f * x);
		}

		// Token: 0x06000399 RID: 921 RVA: 0x0001B2D4 File Offset: 0x000194D4
		private void UpdateCamera(float dt, ref PopupSceneCameraPath.PathAnimationState state)
		{
			GameEntity gameEntity = base.GameEntity.Scene.FindEntityWithTag("camera_instance");
			if (gameEntity == null)
			{
				return;
			}
			state.alpha += dt;
			if (state.alpha > state.startTime + state.duration)
			{
				state.alpha = state.startTime + state.duration;
			}
			float num = this.SmoothStep(state.startTime, state.startTime + state.duration, state.alpha);
			switch (state.interpolation)
			{
			case PopupSceneCameraPath.InterpolationType.EaseIn:
				num = this.InQuadBlend(num);
				break;
			case PopupSceneCameraPath.InterpolationType.EaseOut:
				num = this.OutQuadBlend(num);
				break;
			case PopupSceneCameraPath.InterpolationType.EaseInOut:
				num = this.InOutQuadBlend(num);
				break;
			}
			state.easedAlpha = num;
			if (state.fadeCamera)
			{
				this._cameraFadeValue = num;
			}
			if (base.GameEntity.Skeleton != null && !string.IsNullOrEmpty(state.animationName))
			{
				MatrixFrame matrixFrame = base.GameEntity.Skeleton.GetBoneEntitialFrame((sbyte)this.BoneIndex);
				matrixFrame = this._localFrameIdentity.TransformToParent(matrixFrame);
				MatrixFrame listenerFrame = default(MatrixFrame);
				listenerFrame.rotation = matrixFrame.rotation;
				listenerFrame.rotation.u = -matrixFrame.rotation.s;
				listenerFrame.rotation.f = -matrixFrame.rotation.u;
				listenerFrame.rotation.s = matrixFrame.rotation.f;
				listenerFrame.origin = matrixFrame.origin + this.AttachmentOffset;
				gameEntity.SetFrame(ref listenerFrame, true);
				SoundManager.SetListenerFrame(listenerFrame);
				return;
			}
			if (state.path != null)
			{
				float distance = num * state.totalDistance;
				Vec3 origin = state.path.GetFrameForDistance(distance).origin;
				MatrixFrame matrixFrame2 = gameEntity.GetGlobalFrame();
				if (this._lookAtEntity != null)
				{
					matrixFrame2 = this.CreateLookAt(origin, this._lookAtEntity.GetGlobalFrame().origin, Vec3.Up);
				}
				else
				{
					matrixFrame2.origin = origin;
				}
				gameEntity.SetGlobalFrame(matrixFrame2, true);
			}
		}

		// Token: 0x0600039A RID: 922 RVA: 0x0001B503 File Offset: 0x00019703
		public override ScriptComponentBehavior.TickRequirement GetTickRequirement()
		{
			return ScriptComponentBehavior.TickRequirement.Tick | base.GetTickRequirement();
		}

		// Token: 0x0600039B RID: 923 RVA: 0x0001B50D File Offset: 0x0001970D
		protected override void OnTick(float dt)
		{
			this.UpdateCamera(dt, ref this._transitionState[this._currentState]);
		}

		// Token: 0x0600039C RID: 924 RVA: 0x0001B527 File Offset: 0x00019727
		protected override void OnEditorTick(float dt)
		{
			base.OnEditorTick(dt);
			this.OnTick(dt);
		}

		// Token: 0x0600039D RID: 925 RVA: 0x0001B538 File Offset: 0x00019738
		protected override void OnEditorVariableChanged(string variableName)
		{
			base.OnEditorVariableChanged(variableName);
			this.Initialize();
			if (variableName == "TestInitial")
			{
				this.SetState(0);
			}
			if (variableName == "TestPositive")
			{
				this.SetState(1);
			}
			if (variableName == "TestNegative")
			{
				this.SetState(2);
			}
		}

		// Token: 0x040001E6 RID: 486
		public string LookAtEntity = "";

		// Token: 0x040001E7 RID: 487
		public string SkeletonName = "";

		// Token: 0x040001E8 RID: 488
		public int BoneIndex;

		// Token: 0x040001E9 RID: 489
		public Vec3 AttachmentOffset = new Vec3(0f, 0f, 0f, -1f);

		// Token: 0x040001EA RID: 490
		public string InitialPath = "";

		// Token: 0x040001EB RID: 491
		public string InitialAnimationClip = "";

		// Token: 0x040001EC RID: 492
		public string InitialSound = "event:/mission/siege/siegetower/doorland";

		// Token: 0x040001ED RID: 493
		public float InitialPathStartTime;

		// Token: 0x040001EE RID: 494
		public float InitialPathDuration = 1f;

		// Token: 0x040001EF RID: 495
		public PopupSceneCameraPath.InterpolationType InitialInterpolation;

		// Token: 0x040001F0 RID: 496
		public bool InitialFadeOut;

		// Token: 0x040001F1 RID: 497
		public string PositivePath = "";

		// Token: 0x040001F2 RID: 498
		public string PositiveAnimationClip = "";

		// Token: 0x040001F3 RID: 499
		public string PositiveSound = "";

		// Token: 0x040001F4 RID: 500
		public float PositivePathStartTime;

		// Token: 0x040001F5 RID: 501
		public float PositivePathDuration = 1f;

		// Token: 0x040001F6 RID: 502
		public PopupSceneCameraPath.InterpolationType PositiveInterpolation;

		// Token: 0x040001F7 RID: 503
		public bool PositiveFadeOut;

		// Token: 0x040001F8 RID: 504
		public string NegativePath = "";

		// Token: 0x040001F9 RID: 505
		public string NegativeAnimationClip = "";

		// Token: 0x040001FA RID: 506
		public string NegativeSound = "";

		// Token: 0x040001FB RID: 507
		public float NegativePathStartTime;

		// Token: 0x040001FC RID: 508
		public float NegativePathDuration = 1f;

		// Token: 0x040001FD RID: 509
		public PopupSceneCameraPath.InterpolationType NegativeInterpolation;

		// Token: 0x040001FE RID: 510
		public bool NegativeFadeOut;

		// Token: 0x040001FF RID: 511
		private bool _isReady;

		// Token: 0x04000200 RID: 512
		public SimpleButton TestInitial;

		// Token: 0x04000201 RID: 513
		public SimpleButton TestPositive;

		// Token: 0x04000202 RID: 514
		public SimpleButton TestNegative;

		// Token: 0x04000203 RID: 515
		private MatrixFrame _localFrameIdentity = MatrixFrame.Identity;

		// Token: 0x04000204 RID: 516
		private GameEntity _lookAtEntity;

		// Token: 0x04000205 RID: 517
		private int _currentState;

		// Token: 0x04000206 RID: 518
		private float _cameraFadeValue;

		// Token: 0x04000207 RID: 519
		private List<PopupSceneSkeletonAnimationScript> _skeletonAnims = new List<PopupSceneSkeletonAnimationScript>();

		// Token: 0x04000208 RID: 520
		private SoundEvent _activeSoundEvent;

		// Token: 0x04000209 RID: 521
		private readonly PopupSceneCameraPath.PathAnimationState[] _transitionState = new PopupSceneCameraPath.PathAnimationState[3];

		// Token: 0x020000D2 RID: 210
		public enum InterpolationType
		{
			// Token: 0x040003AD RID: 941
			Linear,
			// Token: 0x040003AE RID: 942
			EaseIn,
			// Token: 0x040003AF RID: 943
			EaseOut,
			// Token: 0x040003B0 RID: 944
			EaseInOut
		}

		// Token: 0x020000D3 RID: 211
		public struct PathAnimationState
		{
			// Token: 0x040003B1 RID: 945
			public Path path;

			// Token: 0x040003B2 RID: 946
			public string animationName;

			// Token: 0x040003B3 RID: 947
			public float totalDistance;

			// Token: 0x040003B4 RID: 948
			public float startTime;

			// Token: 0x040003B5 RID: 949
			public float duration;

			// Token: 0x040003B6 RID: 950
			public float alpha;

			// Token: 0x040003B7 RID: 951
			public float easedAlpha;

			// Token: 0x040003B8 RID: 952
			public bool fadeCamera;

			// Token: 0x040003B9 RID: 953
			public PopupSceneCameraPath.InterpolationType interpolation;

			// Token: 0x040003BA RID: 954
			public string soundEvent;
		}
	}
}
