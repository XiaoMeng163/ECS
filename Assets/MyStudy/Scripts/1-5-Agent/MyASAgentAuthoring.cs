using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

/// <summary>
/// 挂在Agent身上的Authoring脚本，烘焙为MyASAgent组件
/// </summary>
public class MyASAgentAuthoring : MonoBehaviour
{
    [Header("最大移动速度")]
    public float MaxSpeed;

    [Header("角色占用半径，后续RVO避障会使用")]
    public float Radius;

    [Header("角色高度，后续RVO避障会使用")]
    public float Height;

    [Header("角色转向速度")]
    public float TurnSpeed;

    [Header("代理到达最终目的地所需的最小距离，小于此值视为已到达")]
    public float StoppingDistance;

    [Header("是否有初始目的地(在烘焙时自动提交第一次寻路请求)")]
    public bool HasInitialDestination;

    [Header("初始目的地世界坐标")]
    public Vector3 InitialDestination;

    /// <summary>
    /// Baker内部类：把MyASAgentAuthoring烘焙为ECS组件，
    /// 在SubScene烘焙阶段自动执行，生成静态的ECS数据
    /// </summary>
    public class MyASAgentBaker : Baker<MyASAgentAuthoring>
    {
        public override void Bake(MyASAgentAuthoring authoring)
        {
            // 获取或创建对应的 Entity（Dynamic = 运行时可移动）
            var entity = GetEntity(TransformUsageFlags.Dynamic);

            MyASAgent agent = new MyASAgent
            {
                MaxSpeed = authoring.MaxSpeed,
                Radius = authoring.Radius,
                Height = authoring.Height,
                TurnSpeed = authoring.TurnSpeed,
                StoppingDistance = authoring.StoppingDistance,
            };

            AddComponent(entity, agent);

            // 刚烘焙时还没有计算路径
            AddComponent(entity, new MyAsPathFollower
            {
                PathAvailable = false,
                TargetIndex = 0,
                DestinationReached = false,
            });

            // 根据Inspector面板上的设置决定是否提交初始寻路请求
            AddComponent(entity, new MyASPathfindingRequester
            {
                Destination = new float3(authoring.InitialDestination.x, authoring.InitialDestination.y, authoring.InitialDestination.z),
                RequestEntity = Entity.Null,
                RequestGiven = !authoring.HasInitialDestination
            });
        }
    }

    
}
