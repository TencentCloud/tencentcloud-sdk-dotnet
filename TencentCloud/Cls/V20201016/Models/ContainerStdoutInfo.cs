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

namespace TencentCloud.Cls.V20201016.Models
{
    using System.Collections.Generic;

    public class ContainerStdoutInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 是否所有容器
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllContainers")]
        public bool? AllContainers{ get; set; }

        /// <summary>
        /// 选择采集的容器标准流，仅在采集配置 Type 为 container_stdout 时可设置。all：同时采集标准输出和标准错误；stdout：仅采集标准输出；stderr：仅采集标准错误。未配置时按 all 采集，查询时不返回此字段。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContainerSource")]
        public string ContainerSource{ get; set; }

        /// <summary>
        /// container为空表所有的，不为空采集指定的容器
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Container")]
        public string Container{ get; set; }

        /// <summary>
        /// namespace可以多个，用分隔号分割,例如A,B；为空或者没有这个字段，表示所有namespace
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Namespace")]
        public string Namespace{ get; set; }

        /// <summary>
        /// pod标签信息
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IncludeLabels")]
        public string[] IncludeLabels{ get; set; }

        /// <summary>
        /// 工作负载信息
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WorkLoads")]
        public ContainerWorkLoadInfo[] WorkLoads{ get; set; }

        /// <summary>
        /// 需要排除的namespace可以多个，用分隔号分割,例如A,B
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExcludeNamespace")]
        public string ExcludeNamespace{ get; set; }

        /// <summary>
        /// 需要排除的pod标签信息
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExcludeLabels")]
        public string[] ExcludeLabels{ get; set; }

        /// <summary>
        /// metadata信息
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomLabels")]
        public string[] CustomLabels{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AllContainers", this.AllContainers);
            this.SetParamSimple(map, prefix + "ContainerSource", this.ContainerSource);
            this.SetParamSimple(map, prefix + "Container", this.Container);
            this.SetParamSimple(map, prefix + "Namespace", this.Namespace);
            this.SetParamArraySimple(map, prefix + "IncludeLabels.", this.IncludeLabels);
            this.SetParamArrayObj(map, prefix + "WorkLoads.", this.WorkLoads);
            this.SetParamSimple(map, prefix + "ExcludeNamespace", this.ExcludeNamespace);
            this.SetParamArraySimple(map, prefix + "ExcludeLabels.", this.ExcludeLabels);
            this.SetParamArraySimple(map, prefix + "CustomLabels.", this.CustomLabels);
        }
    }
}

