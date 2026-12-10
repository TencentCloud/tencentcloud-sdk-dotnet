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

namespace TencentCloud.Trro.V20220325.Models
{
    using System.Collections.Generic;

    public class DescribePolicyResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 权限模式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyMode")]
        public string PolicyMode{ get; set; }

        /// <summary>
        /// 返回的权限模式是否为当前生效的权限模式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyEnabled")]
        public bool? PolicyEnabled{ get; set; }

        /// <summary>
        /// 权限信息列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PolicyInfo")]
        public PolicyInfo[] PolicyInfo{ get; set; }

        /// <summary>
        /// 本次返回的权限信息数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Num")]
        public long? Num{ get; set; }

        /// <summary>
        /// 权限信息总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Total")]
        public long? Total{ get; set; }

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
            this.SetParamSimple(map, prefix + "PolicyMode", this.PolicyMode);
            this.SetParamSimple(map, prefix + "PolicyEnabled", this.PolicyEnabled);
            this.SetParamArrayObj(map, prefix + "PolicyInfo.", this.PolicyInfo);
            this.SetParamSimple(map, prefix + "Num", this.Num);
            this.SetParamSimple(map, prefix + "Total", this.Total);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

