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

    public class ContainerCidrConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>容器网段列表，1-10 个，IPv4 私有地址段标准 CIDR，掩码 /16-/28</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ContainerCidrList")]
        public string[] ContainerCidrList{ get; set; }

        /// <summary>
        /// <p>排除 IP 列表，最多 50 条，单个 IP 或 CIDR，需落在本条容器网段内</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExcludeIpList")]
        public string[] ExcludeIpList{ get; set; }

        /// <summary>
        /// <p>适用节点范围：ALL（全部节点，含后续新增）/ SPECIFIED（指定节点 IP 范围）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeScope")]
        public string NodeScope{ get; set; }

        /// <summary>
        /// <p>适用节点 IP 范围，单个 IP 或 CIDR；NodeScope=SPECIFIED 时必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeIpRangeList")]
        public string[] NodeIpRangeList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamArraySimple(map, prefix + "ContainerCidrList.", this.ContainerCidrList);
            this.SetParamArraySimple(map, prefix + "ExcludeIpList.", this.ExcludeIpList);
            this.SetParamSimple(map, prefix + "NodeScope", this.NodeScope);
            this.SetParamArraySimple(map, prefix + "NodeIpRangeList.", this.NodeIpRangeList);
        }
    }
}

