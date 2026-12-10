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

namespace TencentCloud.Mna.V20210119.Models
{
    using System.Collections.Generic;

    public class GatewayClusterInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>集群 ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// <p>集群名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterName")]
        public string ClusterName{ get; set; }

        /// <summary>
        /// <p>创建时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public ulong? CreateTime{ get; set; }

        /// <summary>
        /// <p>公网访问 IP。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicIp")]
        public string PublicIp{ get; set; }

        /// <summary>
        /// <p>集群下网关实例数量。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceCount")]
        public ulong? InstanceCount{ get; set; }

        /// <summary>
        /// <p>网关列表。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayList")]
        public GatewayInfo[] GatewayList{ get; set; }

        /// <summary>
        /// <p>集群是否被禁用0：正常，1:禁用</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ManualIsolated")]
        public ulong? ManualIsolated{ get; set; }

        /// <summary>
        /// <p>集群是否可用</p><p>枚举值：</p><ul><li>0： 可用</li><li>1： 不可用</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Available")]
        public ulong? Available{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamSimple(map, prefix + "ClusterName", this.ClusterName);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "PublicIp", this.PublicIp);
            this.SetParamSimple(map, prefix + "InstanceCount", this.InstanceCount);
            this.SetParamArrayObj(map, prefix + "GatewayList.", this.GatewayList);
            this.SetParamSimple(map, prefix + "ManualIsolated", this.ManualIsolated);
            this.SetParamSimple(map, prefix + "Available", this.Available);
        }
    }
}

