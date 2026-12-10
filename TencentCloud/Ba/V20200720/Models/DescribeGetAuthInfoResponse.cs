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

namespace TencentCloud.Ba.V20200720.Models
{
    using System.Collections.Generic;

    public class DescribeGetAuthInfoResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 实名认证状态：0未实名，1已实名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsTenPayMasked")]
        public string IsTenPayMasked{ get; set; }

        /// <summary>
        /// 实名认证类型：0个人，1企业
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAuthenticated")]
        public string IsAuthenticated{ get; set; }

        /// <summary>
        /// 认证类型，个人0，企业1
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// 大客户标识：
        /// 1004、1003、1002、1001
        /// 
        /// 其余为普通的用户
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Level")]
        public string Level{ get; set; }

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
            this.SetParamSimple(map, prefix + "IsTenPayMasked", this.IsTenPayMasked);
            this.SetParamSimple(map, prefix + "IsAuthenticated", this.IsAuthenticated);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Level", this.Level);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

