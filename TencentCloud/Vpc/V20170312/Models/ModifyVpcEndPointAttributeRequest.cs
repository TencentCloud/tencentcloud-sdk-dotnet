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

namespace TencentCloud.Vpc.V20170312.Models
{
    using System.Collections.Generic;

    public class ModifyVpcEndPointAttributeRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 终端节点ID。可通过[DescribeVpcEndPoint](https://cloud.tencent.com/document/product/215/54679) 获取。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndPointId")]
        public string EndPointId{ get; set; }

        /// <summary>
        /// 终端节点名称。长度限制为60个字符。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndPointName")]
        public string EndPointName{ get; set; }

        /// <summary>
        /// 安全组ID列表。可通过[DescribeSecurityGroups](https://cloud.tencent.com/document/product/215/15808)接口获取。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SecurityGroupIds")]
        public string[] SecurityGroupIds{ get; set; }

        /// <summary>
        /// 协议类型，支持 Ipv4，Ipv6，默认 Ipv4。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpAddressType")]
        public string IpAddressType{ get; set; }

        /// <summary>
        /// 删除保护。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TerminationProtection")]
        public bool? TerminationProtection{ get; set; }

        /// <summary>
        /// 流量保护。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrafficProtection")]
        public bool? TrafficProtection{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EndPointId", this.EndPointId);
            this.SetParamSimple(map, prefix + "EndPointName", this.EndPointName);
            this.SetParamArraySimple(map, prefix + "SecurityGroupIds.", this.SecurityGroupIds);
            this.SetParamSimple(map, prefix + "IpAddressType", this.IpAddressType);
            this.SetParamSimple(map, prefix + "TerminationProtection", this.TerminationProtection);
            this.SetParamSimple(map, prefix + "TrafficProtection", this.TrafficProtection);
        }
    }
}

