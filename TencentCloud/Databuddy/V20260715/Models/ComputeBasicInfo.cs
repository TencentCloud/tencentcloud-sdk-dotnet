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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class ComputeBasicInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 集群类型（引擎内核类型）。枚举值：SPARK（Spark 集群）、RAY（Ray 集群）、Flink（实时集群）、DORIS（TCHouse-D 集群）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterType")]
        public string ClusterType{ get; set; }

        /// <summary>
        /// <p>引擎 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EngineId")]
        public string EngineId{ get; set; }

        /// <summary>
        /// 根据计算资源状态映射的执行可用状态。枚举值：0 不可用、1 可用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExecAvailableStatus")]
        public long? ExecAvailableStatus{ get; set; }

        /// <summary>
        /// <p>[已废弃，请使用 ComputeResourceId]（原描述：资源 ID）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceId")]
        public string ResourceId{ get; set; }

        /// <summary>
        /// <p>资源名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceName")]
        public string ResourceName{ get; set; }

        /// <summary>
        /// 资源状态。枚举值：1 待创建、2 创建中、3 运行中、4 已停止、5 停止中、6 启动中、7 更新中、8 删除中、9 已删除、10 隔离中、11 已隔离、13 失败、14 续费中、15 待支付（12 未使用）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceStatus")]
        public long? ResourceStatus{ get; set; }

        /// <summary>
        /// 资源类型。枚举值：1（平台集群，仅 CPU，用于数据接入，不支持集群类型）、2（作业集群，批量作业运行）、3（交互式集群，即席分析，支持 Spark/Doris 等引擎内核，内核由 Config.ClusterType 指定）、4（实时集群，Flink 实时任务）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public long? ResourceType{ get; set; }

        /// <summary>
        /// <p>Flink SQL 任务开关状态（仅实时集群 ClusterType=Flink 有意义；值域与 Oceanus ClusterSession.Status 对齐）。0-未指定；1-未开启；2-开启中；3-已开启（可承接 Flink SQL 查询）；4-开启失败；5-关闭中。上游筛选口径：ResourceType=4 且 ClusterType=Flink 且 FlinkSQLStatus=3</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlinkSQLStatus")]
        public long? FlinkSQLStatus{ get; set; }

        /// <summary>
        /// 计算资源 ID（规范命名，替代已废弃的 ResourceId）；与 ResourceId 双写同值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComputeResourceId")]
        public string ComputeResourceId{ get; set; }

        /// <summary>
        /// 计费模式。枚举值：postpaid（按量计费）、prepaid（包年包月）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillType")]
        public string BillType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterType", this.ClusterType);
            this.SetParamSimple(map, prefix + "EngineId", this.EngineId);
            this.SetParamSimple(map, prefix + "ExecAvailableStatus", this.ExecAvailableStatus);
            this.SetParamSimple(map, prefix + "ResourceId", this.ResourceId);
            this.SetParamSimple(map, prefix + "ResourceName", this.ResourceName);
            this.SetParamSimple(map, prefix + "ResourceStatus", this.ResourceStatus);
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamSimple(map, prefix + "FlinkSQLStatus", this.FlinkSQLStatus);
            this.SetParamSimple(map, prefix + "ComputeResourceId", this.ComputeResourceId);
            this.SetParamSimple(map, prefix + "BillType", this.BillType);
        }
    }
}

