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

namespace TencentCloud.Tdmysql.V20211122.Models
{
    using System.Collections.Generic;

    public class DescribePasswordComplexityResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>实例id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>是否开启密码复杂度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public bool? Enable{ get; set; }

        /// <summary>
        /// <p>大写和小写字符的最小长度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MixedCaseCount")]
        public ulong? MixedCaseCount{ get; set; }

        /// <summary>
        /// <p>数字字符的最小长度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NumberCount")]
        public ulong? NumberCount{ get; set; }

        /// <summary>
        /// <p>特殊字符的最小长度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpecialCharCount")]
        public ulong? SpecialCharCount{ get; set; }

        /// <summary>
        /// <p>密码的最小长度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Length")]
        public ulong? Length{ get; set; }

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
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Enable", this.Enable);
            this.SetParamSimple(map, prefix + "MixedCaseCount", this.MixedCaseCount);
            this.SetParamSimple(map, prefix + "NumberCount", this.NumberCount);
            this.SetParamSimple(map, prefix + "SpecialCharCount", this.SpecialCharCount);
            this.SetParamSimple(map, prefix + "Length", this.Length);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

