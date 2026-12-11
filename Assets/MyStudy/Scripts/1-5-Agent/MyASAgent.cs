using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

/// <summary>
/// Agent数据组件
/// </summary>
public struct MyASAgent : IComponentData
{
    /// <summary> 最大移动速度 </summary>
    public float MaxSpeed;

    /// <summary> 角色占用半径，后续RVO避障会使用 </summary>
    public float Radius;

    /// <summary> 角色高度，后续RVO避障会使用 </summary>
    public float Height;

    /// <summary> 角色转向速度 </summary>
    public float TurnSpeed;

    /// <summary> 距离目标多近算到达 </summary>
    public float StoppingDistance;

    /// <summary> 当前速度 </summary>
    public float3 CurrentVelocity;
}

/// <summary>
/// 测试用, 空标记组件
/// </summary>
public struct MyASTestSphere : IComponentData
{
    
}

/// <summary>
/// 请求寻路组件
/// 保存寻路目的地和请求状态
/// 后续寻路系统会读取他，
/// 作用：回答我要去哪里？是否有新的寻路请求？
/// </summary>
public struct MyASPathfindingRequester : IComponentData
{
    /// <summary> 想到达的目的地 </summary>
    public float3 Destination;

    /// <summary> false：有新请求等待提交，true：当前不需要再提交新请求。 </summary>
    public bool RequestGiven;

    /// <summary> 后续用于关联寻路任务实体，没有任务时为Entity.Null </summary>
    public Entity RequestEntity;
}

/// <summary>
/// 保存要持续跟随的目标
/// 添加这个组件本身不会让角色开始移动，
/// 作用：回答我要持续跟着哪个实体？
/// </summary>
public struct MyASConstantTargetFollower : IComponentData
{
    /// <summary> 想要跟随的目标 </summary>
    public Entity Target;

    /// <summary> 目标没移动时，是否也要重新计算路径 </summary>
    public bool RecalculateOnStationary;

    /// <summary> 上一次目标的位置 </summary>
    public float3 TargetLastPosition;
}

/// <summary>
/// 保存沿路径移动的进度，
/// 这里只保存状态，具体路径点后续另行存储，
/// 作用：回答沿计算出的路径走到哪里了？
/// </summary>
public struct MyAsPathFollower : IComponentData
{
    /// <summary> 是否已经有可用路径 </summary>
    public bool PathAvailable;

    /// <summary> 当前要前往的路径点索引 </summary>
    public int TargetIndex;

    /// <summary> 是否已经到达最终目的地 </summary>
    public bool DestinationReached;
}
