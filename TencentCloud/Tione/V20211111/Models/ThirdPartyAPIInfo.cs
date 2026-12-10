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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class ThirdPartyAPIInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 第三方URL
        /// </summary>
        [Newtonsoft.Json.JsonProperty("URL")]
        public string URL{ get; set; }

        /// <summary>
        /// 评测第三方服务鉴权HTTP Header信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthorizationHTTPHeader")]
        public AuthorizationHTTPHeader AuthorizationHTTPHeader{ get; set; }

        /// <summary>
        /// 调用对话补全的 Path
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PathSuffix")]
        public string PathSuffix{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "URL", this.URL);
            this.SetParamObj(map, prefix + "AuthorizationHTTPHeader.", this.AuthorizationHTTPHeader);
            this.SetParamSimple(map, prefix + "PathSuffix", this.PathSuffix);
        }
    }
}

