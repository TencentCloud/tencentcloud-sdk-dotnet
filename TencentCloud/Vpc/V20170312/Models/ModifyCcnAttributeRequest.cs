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

    public class ModifyCcnAttributeRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>CCN实例ID。形如：ccn-f49l6u0z。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CcnId")]
        public string CcnId{ get; set; }

        /// <summary>
        /// <p>CCN名称，最大长度不能超过60个字节，限制：CcnName和CcnDescription必须至少选择一个参数输入，否则报错。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CcnName")]
        public string CcnName{ get; set; }

        /// <summary>
        /// <p>CCN描述信息，最大长度不能超过100个字节，限制：CcnName和CcnDescription必须至少选择一个参数输入，否则报错。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CcnDescription")]
        public string CcnDescription{ get; set; }

        /// <summary>
        /// <p>是否开启等价路由功能。<code>False</code> 不开启，<code>True</code> 开启。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RouteECMPFlag")]
        public bool? RouteECMPFlag{ get; set; }

        /// <summary>
        /// <p>是否开启路由重叠功能。<code>False</code> 不开启，<code>True</code> 开启。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RouteOverlapFlag")]
        public bool? RouteOverlapFlag{ get; set; }

        /// <summary>
        /// <p>是否开启qos功能。<code>False</code> 不开启，<code>True</code> 开启。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrafficMarkingPolicyFlag")]
        public bool? TrafficMarkingPolicyFlag{ get; set; }

        /// <summary>
        /// <p>是否切换为混合计费</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MixedBillingFlag")]
        public bool? MixedBillingFlag{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CcnId", this.CcnId);
            this.SetParamSimple(map, prefix + "CcnName", this.CcnName);
            this.SetParamSimple(map, prefix + "CcnDescription", this.CcnDescription);
            this.SetParamSimple(map, prefix + "RouteECMPFlag", this.RouteECMPFlag);
            this.SetParamSimple(map, prefix + "RouteOverlapFlag", this.RouteOverlapFlag);
            this.SetParamSimple(map, prefix + "TrafficMarkingPolicyFlag", this.TrafficMarkingPolicyFlag);
            this.SetParamSimple(map, prefix + "MixedBillingFlag", this.MixedBillingFlag);
        }
    }
}

