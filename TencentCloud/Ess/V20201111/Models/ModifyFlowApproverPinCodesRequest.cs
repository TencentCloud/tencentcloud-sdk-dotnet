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

namespace TencentCloud.Ess.V20201111.Models
{
    using System.Collections.Generic;

    public class ModifyFlowApproverPinCodesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>执行本接口操作的员工信息。<br>注: <code>在调用此接口时，请确保指定的员工已获得所需的接口调用权限，并具备接口传入的相应资源的数据权限。</code></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Operator")]
        public UserInfo Operator{ get; set; }

        /// <summary>
        /// <p>待更新的合同及其签署方PIN码，单次最多100个合同（合同组请传子合同id）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlowPinCodes")]
        public FlowApproverPinCodeInfo[] FlowPinCodes{ get; set; }

        /// <summary>
        /// <p>代理相关应用信息，如集团主企业代子企业操作的场景中ProxyOrganizationId必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Agent")]
        public Agent Agent{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Operator.", this.Operator);
            this.SetParamArrayObj(map, prefix + "FlowPinCodes.", this.FlowPinCodes);
            this.SetParamObj(map, prefix + "Agent.", this.Agent);
        }
    }
}

