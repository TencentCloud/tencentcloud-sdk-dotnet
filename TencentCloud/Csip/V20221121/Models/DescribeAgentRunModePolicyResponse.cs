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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class DescribeAgentRunModePolicyResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>有效自定义运行参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomPolicy")]
        public CsipRunModeCustomPolicyInfo CustomPolicy{ get; set; }

        /// <summary>
        /// <p>安全优先机器列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvanceMachines")]
        public CsipRunModePolicyMachine[] AdvanceMachines{ get; set; }

        /// <summary>
        /// <p>搜索后安全优先机器总数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvanceTotalCount")]
        public ulong? AdvanceTotalCount{ get; set; }

        /// <summary>
        /// <p>自定义机器列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomMachines")]
        public CsipRunModePolicyMachine[] CustomMachines{ get; set; }

        /// <summary>
        /// <p>搜索后自定义机器总数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomTotalCount")]
        public ulong? CustomTotalCount{ get; set; }

        /// <summary>
        /// <p>业务优先模式主机，排除启用的安全优先和自定义绑定</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BasicMachines")]
        public CsipRunModePolicyMachine[] BasicMachines{ get; set; }

        /// <summary>
        /// <p>过滤后的业务优先主机总数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BasicTotalCount")]
        public ulong? BasicTotalCount{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "CustomPolicy.", this.CustomPolicy);
            this.SetParamArrayObj(map, prefix + "AdvanceMachines.", this.AdvanceMachines);
            this.SetParamSimple(map, prefix + "AdvanceTotalCount", this.AdvanceTotalCount);
            this.SetParamArrayObj(map, prefix + "CustomMachines.", this.CustomMachines);
            this.SetParamSimple(map, prefix + "CustomTotalCount", this.CustomTotalCount);
            this.SetParamArrayObj(map, prefix + "BasicMachines.", this.BasicMachines);
            this.SetParamSimple(map, prefix + "BasicTotalCount", this.BasicTotalCount);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

