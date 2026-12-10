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

namespace TencentCloud.Tke.V20180525.Models
{
    using System.Collections.Generic;

    public class ReservedInstance : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 预留实例ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReservedInstanceId")]
        public string ReservedInstanceId{ get; set; }

        /// <summary>
        /// 预留实例名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReservedInstanceName")]
        public string ReservedInstanceName{ get; set; }

        /// <summary>
        /// 预留券状态
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// 有效期，单位：月
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeSpan")]
        public ulong? TimeSpan{ get; set; }

        /// <summary>
        /// 抵扣资源类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public string ResourceType{ get; set; }

        /// <summary>
        /// 资源核数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cpu")]
        public float? Cpu{ get; set; }

        /// <summary>
        /// 资源内存，单位：Gi
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Memory")]
        public float? Memory{ get; set; }

        /// <summary>
        /// 预留券的范围，默认值region。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scope")]
        public string Scope{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedAt")]
        public string CreatedAt{ get; set; }

        /// <summary>
        /// 生效时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActiveAt")]
        public string ActiveAt{ get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireAt")]
        public string ExpireAt{ get; set; }

        /// <summary>
        /// GPU卡数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GpuCount")]
        public string GpuCount{ get; set; }

        /// <summary>
        /// 自动续费标记
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoRenewFlag")]
        public long? AutoRenewFlag{ get; set; }

        /// <summary>
        /// 集群 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// 节点名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeName")]
        public string NodeName{ get; set; }

        /// <summary>
        ///  上个周期预留券的抵扣状态，Deduct：已抵扣、NotDeduct：未抵扣
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeductStatus")]
        public string DeductStatus{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ReservedInstanceId", this.ReservedInstanceId);
            this.SetParamSimple(map, prefix + "ReservedInstanceName", this.ReservedInstanceName);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "TimeSpan", this.TimeSpan);
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamSimple(map, prefix + "Cpu", this.Cpu);
            this.SetParamSimple(map, prefix + "Memory", this.Memory);
            this.SetParamSimple(map, prefix + "Scope", this.Scope);
            this.SetParamSimple(map, prefix + "CreatedAt", this.CreatedAt);
            this.SetParamSimple(map, prefix + "ActiveAt", this.ActiveAt);
            this.SetParamSimple(map, prefix + "ExpireAt", this.ExpireAt);
            this.SetParamSimple(map, prefix + "GpuCount", this.GpuCount);
            this.SetParamSimple(map, prefix + "AutoRenewFlag", this.AutoRenewFlag);
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "NodeName", this.NodeName);
            this.SetParamSimple(map, prefix + "DeductStatus", this.DeductStatus);
        }
    }
}

