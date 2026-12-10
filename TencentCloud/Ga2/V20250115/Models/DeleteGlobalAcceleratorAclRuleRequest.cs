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

namespace TencentCloud.Ga2.V20250115.Models
{
    using System.Collections.Generic;

    public class DeleteGlobalAcceleratorAclRuleRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>全球加速实例ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GlobalAcceleratorId")]
        public string GlobalAcceleratorId{ get; set; }

        /// <summary>
        /// <p>访问控制策略ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GlobalAcceleratorAclPolicyId")]
        public string GlobalAcceleratorAclPolicyId{ get; set; }

        /// <summary>
        /// <p>访问规则ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GlobalAcceleratorAclRuleIds")]
        public string[] GlobalAcceleratorAclRuleIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GlobalAcceleratorId", this.GlobalAcceleratorId);
            this.SetParamSimple(map, prefix + "GlobalAcceleratorAclPolicyId", this.GlobalAcceleratorAclPolicyId);
            this.SetParamArraySimple(map, prefix + "GlobalAcceleratorAclRuleIds.", this.GlobalAcceleratorAclRuleIds);
        }
    }
}

