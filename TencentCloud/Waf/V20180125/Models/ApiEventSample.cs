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

namespace TencentCloud.Waf.V20180125.Models
{
    using System.Collections.Generic;

    public class ApiEventSample : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>攻击样本的请求部分</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Request")]
        public string Request{ get; set; }

        /// <summary>
        /// <p>攻击样本的响应</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Response")]
        public string Response{ get; set; }

        /// <summary>
        /// <p>攻击样本状态码</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Request", this.Request);
            this.SetParamSimple(map, prefix + "Response", this.Response);
            this.SetParamSimple(map, prefix + "Status", this.Status);
        }
    }
}

