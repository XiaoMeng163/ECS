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
