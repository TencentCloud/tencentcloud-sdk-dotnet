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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class ResourceInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>处理器资源, 单位为1/1000核</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cpu")]
        public ulong? Cpu{ get; set; }

        /// <summary>
        /// <p>内存资源, 单位为1M</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Memory")]
        public ulong? Memory{ get; set; }

        /// <summary>
        /// <p>Gpu卡个数资源, 单位为0.01单位的GpuType.<br>Gpu=100表示使用了“一张”gpu卡, 但此处的“一张”卡有可能是虚拟化后的1/4卡, 也有可能是整张卡. 取决于实例的机型<br>例1 实例的机型带有1张虚拟gpu卡, 每张虚拟gpu卡对应1/4张实际T4卡, 则此时 GpuType=T4, Gpu=100, RealGpu=25.<br>例2 实例的机型带有4张gpu整卡, 每张卡对应1张实际T4卡, 则 此时 GpuType=T4, Gpu=400, RealGpu=400.</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Gpu")]
        public ulong? Gpu{ get; set; }

        /// <summary>
        /// <p>Gpu卡型号 T4或者V100。仅展示当前 GPU 卡型号，若存在多类型同时使用，则参考 RealGpuDetailSet 的值。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GpuType")]
        public string GpuType{ get; set; }

        /// <summary>
        /// <p>创建或更新时无需填写，仅展示需要关注<br>后付费非整卡实例对应的实际的Gpu卡资源, 表示gpu资源对应实际的gpu卡个数.<br>RealGpu=100表示实际使用了一张gpu卡, 对应实际的实例机型, 有可能代表带有1/4卡的实例4个, 或者带有1/2卡的实例2个, 或者带有1卡的实力1个.</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealGpu")]
        public ulong? RealGpu{ get; set; }

        /// <summary>
        /// <p>创建或更新时无需填写，仅展示需要关注。详细的GPU使用信息。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RealGpuDetailSet")]
        public GpuDetail[] RealGpuDetailSet{ get; set; }

        /// <summary>
        /// <p>是否开启rdma</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableRDMA")]
        public bool? EnableRDMA{ get; set; }

        /// <summary>
        /// <p>rdma number</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RdmaNumber")]
        public ulong? RdmaNumber{ get; set; }

        /// <summary>
        /// <p>root disk size(GB)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RootDisk")]
        public ulong? RootDisk{ get; set; }

        /// <summary>
        /// <p>data disk size(GB)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataDisk")]
        public ulong? DataDisk{ get; set; }

        /// <summary>
        /// <p>rdma</p><p>取值范围：[0, 99]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rdma")]
        public ulong? Rdma{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Cpu", this.Cpu);
            this.SetParamSimple(map, prefix + "Memory", this.Memory);
            this.SetParamSimple(map, prefix + "Gpu", this.Gpu);
            this.SetParamSimple(map, prefix + "GpuType", this.GpuType);
            this.SetParamSimple(map, prefix + "RealGpu", this.RealGpu);
            this.SetParamArrayObj(map, prefix + "RealGpuDetailSet.", this.RealGpuDetailSet);
            this.SetParamSimple(map, prefix + "EnableRDMA", this.EnableRDMA);
            this.SetParamSimple(map, prefix + "RdmaNumber", this.RdmaNumber);
            this.SetParamSimple(map, prefix + "RootDisk", this.RootDisk);
            this.SetParamSimple(map, prefix + "DataDisk", this.DataDisk);
            this.SetParamSimple(map, prefix + "Rdma", this.Rdma);
        }
    }
}

