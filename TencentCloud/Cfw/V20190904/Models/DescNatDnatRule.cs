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

namespace TencentCloud.Cfw.V20190904.Models
{
    using System.Collections.Generic;

    public class DescNatDnatRule : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// NAT防火墙转发规则描述。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 所属防火墙实例id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FwInsId")]
        public string FwInsId{ get; set; }

        /// <summary>
        /// DNAT 规则 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public long? Id{ get; set; }

        /// <summary>
        /// 网络协议，可选值：TCP、UDP。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpProtocol")]
        public string IpProtocol{ get; set; }

        /// <summary>
        /// 是否被关联引用，如被远程运维使用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsReferenced")]
        public long? IsReferenced{ get; set; }

        /// <summary>
        /// 关联的nat网关Id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NatGwId")]
        public string NatGwId{ get; set; }

        /// <summary>
        /// 内网地址。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateIpAddress")]
        public string PrivateIpAddress{ get; set; }

        /// <summary>
        /// 内网端口。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivatePort")]
        public long? PrivatePort{ get; set; }

        /// <summary>
        /// 弹性IP。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicIpAddress")]
        public string PublicIpAddress{ get; set; }

        /// <summary>
        /// 公网端口。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicPort")]
        public long? PublicPort{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "FwInsId", this.FwInsId);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "IpProtocol", this.IpProtocol);
            this.SetParamSimple(map, prefix + "IsReferenced", this.IsReferenced);
            this.SetParamSimple(map, prefix + "NatGwId", this.NatGwId);
            this.SetParamSimple(map, prefix + "PrivateIpAddress", this.PrivateIpAddress);
            this.SetParamSimple(map, prefix + "PrivatePort", this.PrivatePort);
            this.SetParamSimple(map, prefix + "PublicIpAddress", this.PublicIpAddress);
            this.SetParamSimple(map, prefix + "PublicPort", this.PublicPort);
        }
    }
}

