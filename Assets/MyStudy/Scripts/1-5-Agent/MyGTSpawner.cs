using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;


/// <summary>
/// 保存烘焙后的Agent Prefab Entity
/// 后面的生成系统通过它找到要实例化的 Prefab
/// </summary>
public struct MyAgentPrefabComponent : IComponentData
{
    public Entity Value;
}

public class MyGTSpawner : MonoBehaviour
{
    public GameObject AgentPrefab;

    public class MyGTSpawnerBaker : Baker<MyGTSpawner>
    {
        override public void Bake(MyGTSpawner authoring)
        {
            // 得到Spawner 对应的 Entity
            Entity spawnerEntity = GetEntity(/*authoring.gameObject);*/ TransformUsageFlags.None);

            // 把 Inspector 中的 GameObject Prefab
            // 转换成可供 ECS 实例化的 Entity Prefab 引用
            Entity agentPrefabEntity = GetEntity(authoring.AgentPrefab, TransformUsageFlags.Dynamic);

            AddComponent(spawnerEntity, new MyAgentPrefabComponent { Value = agentPrefabEntity });

        }
    }
}
