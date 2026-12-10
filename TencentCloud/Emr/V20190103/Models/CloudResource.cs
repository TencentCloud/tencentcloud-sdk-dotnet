/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Emr.V20190103.Models
{
    using System.Collections.Generic;

    public class CloudResource : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>组件角色名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComponentName")]
        public string ComponentName{ get; set; }

        /// <summary>
        /// <p>pod请求数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodNumber")]
        public long? PodNumber{ get; set; }

        /// <summary>
        /// <p>Cpu请求数量最大值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LimitCpu")]
        public long? LimitCpu{ get; set; }

        /// <summary>
        /// <p>内存请求数量最大值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LimitMemory")]
        public long? LimitMemory{ get; set; }

        /// <summary>
        /// <p>服务名称，如HIVE</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Service")]
        public string Service{ get; set; }

        /// <summary>
        /// <p>数据卷目录设置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VolumeDir")]
        public VolumeSetting VolumeDir{ get; set; }

        /// <summary>
        /// <p>组件外部访问设置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExternalAccess")]
        public ExternalAccess ExternalAccess{ get; set; }

        /// <summary>
        /// <p>节点亲和性设置</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Affinity")]
        public NodeAffinity Affinity{ get; set; }

        /// <summary>
        /// <p>所选数据盘信息</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Disks")]
        public Disk[] Disks{ get; set; }

        /// <summary>
        /// <p>容忍</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tolerations")]
        public Toleration[] Tolerations{ get; set; }

        /// <summary>
        /// <p>pod亲和性</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodAffinity")]
        public PodAffinitySpec PodAffinity{ get; set; }

        /// <summary>
        /// <p>pod反亲和性</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodAntiAffinity")]
        public PodAffinitySpec PodAntiAffinity{ get; set; }

        /// <summary>
        /// <p>拓扑分布约束</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopologySpreadConstraints")]
        public TopologySpreadConstraint[] TopologySpreadConstraints{ get; set; }

        /// <summary>
        /// <p>pod标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodLabels")]
        public StringMap[] PodLabels{ get; set; }

        /// <summary>
        /// <p>是否创建默认raycluster</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableDefaultRayCluster")]
        public bool? EnableDefaultRayCluster{ get; set; }

        /// <summary>
        /// <p>自定义镜像</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ImageInfoV2")]
        public ImageInfoV2 ImageInfoV2{ get; set; }

        /// <summary>
        /// <p>创建动态实例参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DynamicInstanceForm")]
        public DynamicInstanceForm DynamicInstanceForm{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ComponentName", this.ComponentName);
            this.SetParamSimple(map, prefix + "PodNumber", this.PodNumber);
            this.SetParamSimple(map, prefix + "LimitCpu", this.LimitCpu);
            this.SetParamSimple(map, prefix + "LimitMemory", this.LimitMemory);
            this.SetParamSimple(map, prefix + "Service", this.Service);
            this.SetParamObj(map, prefix + "VolumeDir.", this.VolumeDir);
            this.SetParamObj(map, prefix + "ExternalAccess.", this.ExternalAccess);
            this.SetParamObj(map, prefix + "Affinity.", this.Affinity);
            this.SetParamArrayObj(map, prefix + "Disks.", this.Disks);
            this.SetParamArrayObj(map, prefix + "Tolerations.", this.Tolerations);
            this.SetParamObj(map, prefix + "PodAffinity.", this.PodAffinity);
            this.SetParamObj(map, prefix + "PodAntiAffinity.", this.PodAntiAffinity);
            this.SetParamArrayObj(map, prefix + "TopologySpreadConstraints.", this.TopologySpreadConstraints);
            this.SetParamArrayObj(map, prefix + "PodLabels.", this.PodLabels);
            this.SetParamSimple(map, prefix + "EnableDefaultRayCluster", this.EnableDefaultRayCluster);
            this.SetParamObj(map, prefix + "ImageInfoV2.", this.ImageInfoV2);
            this.SetParamObj(map, prefix + "DynamicInstanceForm.", this.DynamicInstanceForm);
        }
    }
}

