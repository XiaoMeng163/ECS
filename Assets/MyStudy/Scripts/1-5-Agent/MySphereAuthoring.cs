using System.Collections;
using System.Collections.Generic;
using Unity.Entities;
using UnityEngine;

public class MySphereAuthoring : MonoBehaviour
{
    public class MySphereBaker : Baker<MySphereAuthoring>
    {
        public override void Bake(MySphereAuthoring authoring)
        {
            // Dynamic：目标球在运行时由 MoveSphere 脚本驱动移动，需要动态 Transform
            var entity = GetEntity(TransformUsageFlags.Dynamic);

            // MyASTestSphere是空的标记组件 
            AddComponent<MyASTestSphere>(entity);
        }
    }
}
