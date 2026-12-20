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

    public class DescribeCfwEipsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>1：cfw接入模式，目前仅支持接入模式实例</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public ulong? Mode{ get; set; }

        /// <summary>
        /// <p>ALL：查询所有弹性公网ip；nat-xxxxx：接入模式场景指定 NAT 网关的弹性公网ip，NAT 网关 ID 可通过私有网络 DescribeNatGateways 接口查询获取，或在私有网络控制台 NAT 网关页查看</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NatGatewayId")]
        public string NatGatewayId{ get; set; }

        /// <summary>
        /// <p>防火墙实例id，当前仅支持接入模式的实例，该字段必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CfwInstance")]
        public string CfwInstance{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
            this.SetParamSimple(map, prefix + "NatGatewayId", this.NatGatewayId);
            this.SetParamSimple(map, prefix + "CfwInstance", this.CfwInstance);
        }
    }
}

