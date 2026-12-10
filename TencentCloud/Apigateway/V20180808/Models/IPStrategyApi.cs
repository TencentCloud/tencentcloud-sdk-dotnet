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

namespace TencentCloud.Apigateway.V20180808.Models
{
    using System.Collections.Generic;

    public class IPStrategyApi : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// API 唯一 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiId")]
        public string ApiId{ get; set; }

        /// <summary>
        /// 用户自定义的 API 名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiName")]
        public string ApiName{ get; set; }

        /// <summary>
        /// API 类型。取值为NORMAL（普通API）和TSF （微服务API）。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiType")]
        public string ApiType{ get; set; }

        /// <summary>
        /// API 的路径。如 /path。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Path")]
        public string Path{ get; set; }

        /// <summary>
        /// API 的请求方法。如 GET。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Method")]
        public string Method{ get; set; }

        /// <summary>
        /// API 已经绑定的其他策略唯一ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OtherIPStrategyId")]
        public string OtherIPStrategyId{ get; set; }

        /// <summary>
        /// API 已经绑定的环境。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OtherEnvironmentName")]
        public string OtherEnvironmentName{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ApiId", this.ApiId);
            this.SetParamSimple(map, prefix + "ApiName", this.ApiName);
            this.SetParamSimple(map, prefix + "ApiType", this.ApiType);
            this.SetParamSimple(map, prefix + "Path", this.Path);
            this.SetParamSimple(map, prefix + "Method", this.Method);
            this.SetParamSimple(map, prefix + "OtherIPStrategyId", this.OtherIPStrategyId);
            this.SetParamSimple(map, prefix + "OtherEnvironmentName", this.OtherEnvironmentName);
        }
    }
}

