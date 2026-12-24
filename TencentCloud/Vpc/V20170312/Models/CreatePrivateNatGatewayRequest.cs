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

    public class CreatePrivateNatGatewayRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>私网网关名称，限制60个字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NatGatewayName")]
        public string NatGatewayName{ get; set; }

        /// <summary>
        /// <p>私有网络实例ID。当创建VPC类型私网NAT网关或者专线网关类型私网NAT网关时，此参数必填。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// <p>跨域参数。仅当取值为True时，才会支持跨域绑定VPC。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CrossDomain")]
        public bool? CrossDomain{ get; set; }

        /// <summary>
        /// <p>实例标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// <p>VPC类型私网NAT网关。仅当取值为True时，才会创建VPC类型私网NAT网关。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcType")]
        public bool? VpcType{ get; set; }

        /// <summary>
        /// <p>云联网类型私网NAT网关需要绑定的云联网实例ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CcnId")]
        public string CcnId{ get; set; }

        /// <summary>
        /// <p>私网NAT实例是否开启删除保护</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeletionProtectionEnabled")]
        public bool? DeletionProtectionEnabled{ get; set; }

        /// <summary>
        /// <p>客户端创建请求的幂等标识，相同账号下使用相同ClientToken和相同请求参数重复请求时，仅创建一个私网NAT实例。</p><p>入参限制：限制64个字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClientToken")]
        public string ClientToken{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "NatGatewayName", this.NatGatewayName);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "CrossDomain", this.CrossDomain);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "VpcType", this.VpcType);
            this.SetParamSimple(map, prefix + "CcnId", this.CcnId);
            this.SetParamSimple(map, prefix + "DeletionProtectionEnabled", this.DeletionProtectionEnabled);
            this.SetParamSimple(map, prefix + "ClientToken", this.ClientToken);
        }
    }
}

