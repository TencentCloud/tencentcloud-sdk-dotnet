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

    public class ModifyNatGatewayDestinationIpPortTranslationNatRuleRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// NAT网关的ID，形如：`nat-df45454`。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NatGatewayId")]
        public string NatGatewayId{ get; set; }

        /// <summary>
        /// 源NAT网关的端口转换规则。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceNatRule")]
        public DestinationIpPortTranslationNatRule SourceNatRule{ get; set; }

        /// <summary>
        /// 目的NAT网关的端口转换规则。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DestinationNatRule")]
        public DestinationIpPortTranslationNatRule DestinationNatRule{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "NatGatewayId", this.NatGatewayId);
            this.SetParamObj(map, prefix + "SourceNatRule.", this.SourceNatRule);
            this.SetParamObj(map, prefix + "DestinationNatRule.", this.DestinationNatRule);
        }
    }
}

