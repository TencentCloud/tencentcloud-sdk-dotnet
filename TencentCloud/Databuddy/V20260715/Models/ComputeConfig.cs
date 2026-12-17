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

    public class ComputeConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>是否开启自动启停（默认 true）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoStartStop")]
        public bool? AutoStartStop{ get; set; }

        /// <summary>
        /// <p>自动停止时间（秒），开启 AutoStartStop 后生效，集群空闲超过该时长自动挂起，传引擎时按分钟换算</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoStopSeconds")]
        public long? AutoStopSeconds{ get; set; }

        /// <summary>
        /// <p>集群类型（引擎内核类型），仅 ResourceType=3（交互式集群）等支持集群类型的场景生效。枚举值：SPARK（Spark 集群，默认）、RAY（Ray 集群，DLC Serverless Ray）、Flink（Flink 实时集群）、DORIS（Doris 集群，TCHouse-D）。不传默认 SPARK；平台集群（ResourceType=1）不支持此参数，列表集群类型显示为空</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterType")]
        public string ClusterType{ get; set; }

        /// <summary>
        /// <p>计算类型：枚举值 1-CPU（默认）、2-GPU；取值 2 时需同时传 InstanceType 和 InstanceCount</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ComputeType")]
        public long? ComputeType{ get; set; }

        /// <summary>
        /// <p>扩展信息（JSON 字符串）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ext")]
        public string Ext{ get; set; }

        /// <summary>
        /// <p>GPU 机器数量，范围 [1, 50]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceCount")]
        public long? InstanceCount{ get; set; }

        /// <summary>
        /// <p>GPU 机器规格，如 GN10X.2XLARGE40</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceType")]
        public string InstanceType{ get; set; }

        /// <summary>
        /// <p>是否支持机器学习：true-支持，false-不支持（默认 false）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MLEnabled")]
        public bool? MLEnabled{ get; set; }

        /// <summary>
        /// <p>最大 CU 数（仅数据接入/数据计算型可选，最小 1，最大 256，步长 1，且 max_cu &gt;= min_cu）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxCU")]
        public long? MaxCU{ get; set; }

        /// <summary>
        /// <p>数据分析型：单实例最大并发数（可选，最小 1，最大 512，步长 1，默认 32）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxConcurrency")]
        public long? MaxConcurrency{ get; set; }

        /// <summary>
        /// <p>数据分析型: 实例个数，可选，最小 1，最大 200，步长 1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxInstances")]
        public long? MaxInstances{ get; set; }

        /// <summary>
        /// <p>最小 CU 数（仅数据接入/数据计算型可选，最小 1，最大 256，步长 1）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinCU")]
        public long? MinCU{ get; set; }

        /// <summary>
        /// <p>交互式集群：最小实例数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinInstances")]
        public long? MinInstances{ get; set; }

        /// <summary>
        /// <p>数据分析型：单实例配额（CU，可选，最小 1，最大 256，步长 1）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SingleInstanceQuota")]
        public long? SingleInstanceQuota{ get; set; }

        /// <summary>
        /// <p>规格标识</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Spec")]
        public string Spec{ get; set; }

        /// <summary>
        /// <p>规格快照（JSON 字符串）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpecSnapshot")]
        public string SpecSnapshot{ get; set; }

        /// <summary>
        /// <p>子网 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// <p>VPC ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// <p>计算资源id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BoundResourceId")]
        public string BoundResourceId{ get; set; }

        /// <summary>
        /// <p>已绑定的计算资源 ID（规范命名，替代已废弃的 BoundResourceId）；空表示未绑定；与 BoundResourceId 双写同值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BoundComputeResourceId")]
        public string BoundComputeResourceId{ get; set; }

        /// <summary>
        /// <p>可用区</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Zone")]
        public string Zone{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AutoStartStop", this.AutoStartStop);
            this.SetParamSimple(map, prefix + "AutoStopSeconds", this.AutoStopSeconds);
            this.SetParamSimple(map, prefix + "ClusterType", this.ClusterType);
            this.SetParamSimple(map, prefix + "ComputeType", this.ComputeType);
            this.SetParamSimple(map, prefix + "Ext", this.Ext);
            this.SetParamSimple(map, prefix + "InstanceCount", this.InstanceCount);
            this.SetParamSimple(map, prefix + "InstanceType", this.InstanceType);
            this.SetParamSimple(map, prefix + "MLEnabled", this.MLEnabled);
            this.SetParamSimple(map, prefix + "MaxCU", this.MaxCU);
            this.SetParamSimple(map, prefix + "MaxConcurrency", this.MaxConcurrency);
            this.SetParamSimple(map, prefix + "MaxInstances", this.MaxInstances);
            this.SetParamSimple(map, prefix + "MinCU", this.MinCU);
            this.SetParamSimple(map, prefix + "MinInstances", this.MinInstances);
            this.SetParamSimple(map, prefix + "SingleInstanceQuota", this.SingleInstanceQuota);
            this.SetParamSimple(map, prefix + "Spec", this.Spec);
            this.SetParamSimple(map, prefix + "SpecSnapshot", this.SpecSnapshot);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "BoundResourceId", this.BoundResourceId);
            this.SetParamSimple(map, prefix + "BoundComputeResourceId", this.BoundComputeResourceId);
            this.SetParamSimple(map, prefix + "Zone", this.Zone);
        }
    }
}

