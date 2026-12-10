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

    public class TrafficSandboxACLURLRule : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// URL 列表
        /// 入参限制：每项支持域名通配符，如 *.example.com、api.*.example.com、example.com/api/*
        /// </summary>
        [Newtonsoft.Json.JsonProperty("URL")]
        public string[] URL{ get; set; }

        /// <summary>
        /// 排除的 URL 列表
        /// 入参限制：格式同 URL
        /// </summary>
        [Newtonsoft.Json.JsonProperty("URLExcept")]
        public string[] URLExcept{ get; set; }

        /// <summary>
        /// 协议类型列表
        /// 枚举值：
        /// http：HTTP 协议
        /// https：HTTPS 协议
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string[] Protocol{ get; set; }

        /// <summary>
        /// HTTP 方法列表
        /// 枚举值：
        /// GET
        /// POST
        /// HEAD
        /// PUT
        /// DELETE
        /// OPTIONS
        /// PATCH
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Method")]
        public string[] Method{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "URL.", this.URL);
            this.SetParamArraySimple(map, prefix + "URLExcept.", this.URLExcept);
            this.SetParamArraySimple(map, prefix + "Protocol.", this.Protocol);
            this.SetParamArraySimple(map, prefix + "Method.", this.Method);
        }
    }
}

