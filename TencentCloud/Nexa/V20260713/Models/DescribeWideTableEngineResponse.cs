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

namespace TencentCloud.Nexa.V20260713.Models
{
    using System.Collections.Generic;

    public class DescribeWideTableEngineResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>是否已启用并建成宽表引擎。为 false 时其余字段均为空值或 0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enabled")]
        public bool? Enabled{ get; set; }

        /// <summary>
        /// <p>宽表集群字符集，创建时固定为 utf8mb4</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Charset")]
        public string Charset{ get; set; }

        /// <summary>
        /// <p>宽表引擎内网连接地址（VIP），未启用时为空</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vip")]
        public string Vip{ get; set; }

        /// <summary>
        /// <p>宽表引擎连接端口，固定为 4408；未启用时为 0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VPort")]
        public long? VPort{ get; set; }

        /// <summary>
        /// <p>宽表引擎状态。取值：creating-创建中、running-运行中、modifying-变配中、restarting-重启中、modifying_params-改参中、removing-摘除中、removed-已摘除</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>宽表存储类型。取值：CLOUD_SSD-云盘、LOCAL_SSD-本地SSD盘</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageType")]
        public string StorageType{ get; set; }

        /// <summary>
        /// <p>宽表集群创建时间，格式 YYYY-MM-DD HH:mm:ss；未启用时为空</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>宽表集群内核版本（上游 TDSQL-B 创建的版本），上游不可达时为空</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KernelVersion")]
        public string KernelVersion{ get; set; }

        /// <summary>
        /// <p>宽表单节点 CPU 核数，上游不可达时为 0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cpu")]
        public long? Cpu{ get; set; }

        /// <summary>
        /// <p>宽表单节点内存(GB)，上游不可达时为 0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Memory")]
        public long? Memory{ get; set; }

        /// <summary>
        /// <p>宽表数据节点数量，上游不可达时为 0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeCount")]
        public long? NodeCount{ get; set; }

        /// <summary>
        /// <p>宽表数据节点明细，仅包含数据节点（hybrid），MC 管控节点不展示；上游不可达时为空数组</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeItems")]
        public WideTableNodeInfo[] NodeItems{ get; set; }

        /// <summary>
        /// <p>上游 TDSQL-B 是否不可达。为 true 时 KernelVersion、Cpu、Memory、NodeCount、NodeItems 等上游来源字段为零值，本地字段（Status、Vip、VPort、StorageType 等）仍可用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpstreamUnreachable")]
        public bool? UpstreamUnreachable{ get; set; }

        /// <summary>
        /// <p>宽表集群实例ID（TDSQL-B 侧，tdsql3- 开头），与请求中的 Nexa 实例ID 不同；未启用时为空</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>宽表集群所在地域，未启用时为空</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// <p>宽表集群归属的应用ID，未启用时为 0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public long? AppId{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Enabled", this.Enabled);
            this.SetParamSimple(map, prefix + "Charset", this.Charset);
            this.SetParamSimple(map, prefix + "Vip", this.Vip);
            this.SetParamSimple(map, prefix + "VPort", this.VPort);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "StorageType", this.StorageType);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "KernelVersion", this.KernelVersion);
            this.SetParamSimple(map, prefix + "Cpu", this.Cpu);
            this.SetParamSimple(map, prefix + "Memory", this.Memory);
            this.SetParamSimple(map, prefix + "NodeCount", this.NodeCount);
            this.SetParamArrayObj(map, prefix + "NodeItems.", this.NodeItems);
            this.SetParamSimple(map, prefix + "UpstreamUnreachable", this.UpstreamUnreachable);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

