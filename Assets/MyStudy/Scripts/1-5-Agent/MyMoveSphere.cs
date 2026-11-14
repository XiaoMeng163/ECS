using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using Unity.Transforms;
using UnityEngine;

/// <summary>
/// GroupTarget 场景中目标球的控制器（普通 MonoBehaviour，挂载在场景外的 GameObject 上）。
/// 通过方向键移动 ECS 中的 ASTestSphere Entity，所有挂载 ASConstantTargetFollower 的代理
/// 会自动检测到目标位置变化并重新寻路。
/// </summary>
public class MyMoveSphere : MonoBehaviour
{
    private EntityManager em;

    private Entity entitySphere;

    public float speed = 10f;

    void Start()
    {
        // 等待一秒 等待 ECS 初始化完成
        StartCoroutine(Init());
    }

    private IEnumerator Init()
    {
        yield return new WaitForSeconds(1f);

        // 获取EntityManager
        em = World.DefaultGameObjectInjectionWorld.EntityManager;

        // 创建查询
        EntityQuery entityQuery = em.CreateEntityQuery(ComponentType.ReadOnly<MyASTestSphere>());

        if(entityQuery.CalculateEntityCount() != 1)
        {
            Debug.LogError("MyASTestSphere 实体数量不为1");
            entityQuery.Dispose();
            yield break;
        }
        
        // 获取实体, 单例
        entitySphere = entityQuery.GetSingletonEntity();

        entityQuery.Dispose();
    }
    void Update()
    {
        if(entitySphere == Entity.Null) return;

        em = World.DefaultGameObjectInjectionWorld.EntityManager;

        // 获取实体身上的组件
        LocalTransform localTransform = em.GetComponentData<LocalTransform>(entitySphere);

        // 修改组件数据, 方向键控制目标球在 XZ 平面移动
        if(Input.GetKey(KeyCode.UpArrow))
        {
            Debug.Log("按下了上箭头键");
            localTransform.Position.z += speed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            Debug.Log("按下了下箭头键");
            localTransform.Position.z -= speed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            Debug.Log("按下了左箭头键");
            localTransform.Position.x -= speed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            Debug.Log("按下了右箭头键");
            localTransform.Position.x += speed * Time.deltaTime;
        }
        
        // 将修改的副本写回Entity
        em.SetComponentData(entitySphere, localTransform);
    }
}
