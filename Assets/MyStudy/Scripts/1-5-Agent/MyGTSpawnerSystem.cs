using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

public partial struct MyGTSpawnerSystem : ISystem
{
    /// <summary>
    /// 避免每帧更新，只需要生成一次
    /// </summary>
    private bool hasSpawned;

    public void OnCreate(ref SystemState state)
    {
        // 等待生成器和目标小球烘焙加载完成，再运行OnUpdate
        state.RequireForUpdate<MyAgentPrefabComponent>();
        state.RequireForUpdate<MyASTestSphere>();
    }

    public void OnUpdate(ref SystemState state)
    {
        if (hasSpawned)
            return;
        
        // 读取生成器保存的模板实体引用
        Entity prefeb = SystemAPI.GetSingleton<MyAgentPrefabComponent>().Value;

        if(prefeb == Entity.Null)
        {
            Debug.LogError("MyGTSpawnerSystem 读取的 MyAgentPrefabComponent - prefeb is null");
            return;
        }

        // 找到目标球，读取它现在的位置
        Entity target = SystemAPI.GetSingletonEntity<MyASTestSphere>();
        float3 targetPosition = SystemAPI.GetComponent<LocalTransform>(target).Position;

        // 先复制模板的变换， 保留模板原来的旋转和缩放
        LocalTransform spawnTransform = SystemAPI.GetComponent<LocalTransform>(prefeb);
        spawnTransform.Position = new float3(0, 1, -5);

        // ECB 记录操作，离开作用域自动释放。Allocator.Temp 当前帧结束自动释放
        using var ecb = new EntityCommandBuffer(Allocator.Temp);
        // 记录：实例化一个实体
        Entity agent = ecb.Instantiate(prefeb);
        // 记录：给实例化的实体添加位置组件
        ecb.SetComponent(agent, spawnTransform);
        // 记录：给实例化的实体设置寻路请求组件，和目标球关联
        ecb.SetComponent(agent, new MyASPathfindingRequester
        {
            Destination = targetPosition,
            RequestGiven = false,
            RequestEntity = Entity.Null
        });
        // Baker 还没有添加跟随目标组件，因此这里使用 AddComponent。
        ecb.AddComponent(agent, new MyASConstantTargetFollower
        {
            Target = target,
            TargetLastPosition = targetPosition,
            RecalculateOnStationary = false
        });

        // Playback：把所有录制的命令一次性执行到 EntityManager
        ecb.Playback(state.EntityManager);

        hasSpawned = true;
    }
}
