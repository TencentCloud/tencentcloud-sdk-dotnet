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

    public class ClusterLevelAttribute : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 集群等级
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 等级名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Alias")]
        public string Alias{ get; set; }

        /// <summary>
        /// 节点数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeCount")]
        public ulong? NodeCount{ get; set; }

        /// <summary>
        /// Pod数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PodCount")]
        public ulong? PodCount{ get; set; }

        /// <summary>
        /// Configmap数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConfigMapCount")]
        public ulong? ConfigMapCount{ get; set; }

        /// <summary>
        /// ReplicaSets数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RSCount")]
        public ulong? RSCount{ get; set; }

        /// <summary>
        /// CRD数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CRDCount")]
        public ulong? CRDCount{ get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public bool? Enable{ get; set; }

        /// <summary>
        /// 其他资源数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OtherCount")]
        public ulong? OtherCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Alias", this.Alias);
            this.SetParamSimple(map, prefix + "NodeCount", this.NodeCount);
            this.SetParamSimple(map, prefix + "PodCount", this.PodCount);
            this.SetParamSimple(map, prefix + "ConfigMapCount", this.ConfigMapCount);
            this.SetParamSimple(map, prefix + "RSCount", this.RSCount);
            this.SetParamSimple(map, prefix + "CRDCount", this.CRDCount);
            this.SetParamSimple(map, prefix + "Enable", this.Enable);
            this.SetParamSimple(map, prefix + "OtherCount", this.OtherCount);
        }
    }
}

