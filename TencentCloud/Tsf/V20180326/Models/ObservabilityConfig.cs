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

namespace TencentCloud.Tsf.V20180326.Models
{
    using System.Collections.Generic;

    public class ObservabilityConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>业务日志配置 ID 列表</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BusinessLogConfigIdList")]
        public string[] BusinessLogConfigIdList{ get; set; }

        /// <summary>
        /// <p>业务日志投递配置 ID 列表</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BusinessLogDeliveryConfigIdList")]
        public string[] BusinessLogDeliveryConfigIdList{ get; set; }

        /// <summary>
        /// <p>Agent 容器 CPU request</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentCpuRequest")]
        public string AgentCpuRequest{ get; set; }

        /// <summary>
        /// <p>Agent 容器 CPU limit</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentCpuLimit")]
        public string AgentCpuLimit{ get; set; }

        /// <summary>
        /// <p>Agent 容器内存 request</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentMemRequest")]
        public string AgentMemRequest{ get; set; }

        /// <summary>
        /// <p>Agent 容器内存 limit</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AgentMemLimit")]
        public string AgentMemLimit{ get; set; }

        /// <summary>
        /// <p>Agent 完整镜像地址（CDI/部署侧填充）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FullImagePath")]
        public string FullImagePath{ get; set; }

        /// <summary>
        /// <p>Agent 容器名</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContainerName")]
        public string ContainerName{ get; set; }

        /// <summary>
        /// <p>Agent 全量环境变量（含平台内置）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllEnvs")]
        public Env[] AllEnvs{ get; set; }

        /// <summary>
        /// <p>Agent 全量挂载</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllVolumeMountInfos")]
        public VolumeMountInfo[] AllVolumeMountInfos{ get; set; }

        /// <summary>
        /// <p>是否开启可观测</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableTelemetry")]
        public bool? EnableTelemetry{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "BusinessLogConfigIdList.", this.BusinessLogConfigIdList);
            this.SetParamArraySimple(map, prefix + "BusinessLogDeliveryConfigIdList.", this.BusinessLogDeliveryConfigIdList);
            this.SetParamSimple(map, prefix + "AgentCpuRequest", this.AgentCpuRequest);
            this.SetParamSimple(map, prefix + "AgentCpuLimit", this.AgentCpuLimit);
            this.SetParamSimple(map, prefix + "AgentMemRequest", this.AgentMemRequest);
            this.SetParamSimple(map, prefix + "AgentMemLimit", this.AgentMemLimit);
            this.SetParamSimple(map, prefix + "FullImagePath", this.FullImagePath);
            this.SetParamSimple(map, prefix + "ContainerName", this.ContainerName);
            this.SetParamArrayObj(map, prefix + "AllEnvs.", this.AllEnvs);
            this.SetParamArrayObj(map, prefix + "AllVolumeMountInfos.", this.AllVolumeMountInfos);
            this.SetParamSimple(map, prefix + "EnableTelemetry", this.EnableTelemetry);
        }
    }
}

