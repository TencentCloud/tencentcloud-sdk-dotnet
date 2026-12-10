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

    public class PodNewSpec : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 外部资源提供者的标识符，例如"cls-a1cd23fa"。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceProviderIdentifier")]
        public string ResourceProviderIdentifier{ get; set; }

        /// <summary>
        /// 外部资源提供者类型，例如"tke",当前仅支持"tke"。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceProviderType")]
        public string ResourceProviderType{ get; set; }

        /// <summary>
        /// 资源的用途，即节点类型，当前仅支持"TASK"。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeFlag")]
        public string NodeFlag{ get; set; }

        /// <summary>
        /// CPU核数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cpu")]
        public ulong? Cpu{ get; set; }

        /// <summary>
        /// 内存大小，单位为GB。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Memory")]
        public ulong? Memory{ get; set; }

        /// <summary>
        /// Eks集群-CPU类型，当前支持"intel"和"amd"
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CpuType")]
        public string CpuType{ get; set; }

        /// <summary>
        /// Pod节点数据目录挂载信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodVolumes")]
        public PodVolume[] PodVolumes{ get; set; }

        /// <summary>
        /// 是否浮动规格，默认否
        /// <li>true：代表是</li>
        /// <li>false：代表否</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableDynamicSpecFlag")]
        public bool? EnableDynamicSpecFlag{ get; set; }

        /// <summary>
        /// 浮动规格
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DynamicPodSpec")]
        public DynamicPodSpec DynamicPodSpec{ get; set; }

        /// <summary>
        /// 代表vpc网络唯一id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// 代表vpc子网唯一id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// pod name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodName")]
        public string PodName{ get; set; }

        /// <summary>
        /// 其他账号授权信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OtherAccountInfo")]
        public OtherAccountInfo OtherAccountInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ResourceProviderIdentifier", this.ResourceProviderIdentifier);
            this.SetParamSimple(map, prefix + "ResourceProviderType", this.ResourceProviderType);
            this.SetParamSimple(map, prefix + "NodeFlag", this.NodeFlag);
            this.SetParamSimple(map, prefix + "Cpu", this.Cpu);
            this.SetParamSimple(map, prefix + "Memory", this.Memory);
            this.SetParamSimple(map, prefix + "CpuType", this.CpuType);
            this.SetParamArrayObj(map, prefix + "PodVolumes.", this.PodVolumes);
            this.SetParamSimple(map, prefix + "EnableDynamicSpecFlag", this.EnableDynamicSpecFlag);
            this.SetParamObj(map, prefix + "DynamicPodSpec.", this.DynamicPodSpec);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "PodName", this.PodName);
            this.SetParamObj(map, prefix + "OtherAccountInfo.", this.OtherAccountInfo);
        }
    }
}

