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

namespace TencentCloud.Alb.V20251030.Models
{
    using System.Collections.Generic;

    public class CorsConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>允许的访问来源列表，支持*或单个或多个值，单个值需以http://或https://开头</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowOrigin")]
        public string[] AllowOrigin{ get; set; }

        /// <summary>
        /// <p>允许的 HTTP 方法，取值：GET，POST，PUT，DELETE，HEAD，OPTIONS，PATCH。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowMethods")]
        public string[] AllowMethods{ get; set; }

        /// <summary>
        /// <p>允许跨域的Header列表，支持*或单个、多个值，单个值允许大小写字母、数字，不在首尾的下划线（_）和短划线（-），最大长度 32 个字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowHeaders")]
        public string[] AllowHeaders{ get; set; }

        /// <summary>
        /// <p>允许暴露的 Header，支持*或单个或多个值，单个值允许大小写字母、数字，不在首尾的下划线（_）和短划线（-），最大长度32 个字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExposeHeaders")]
        public string[] ExposeHeaders{ get; set; }

        /// <summary>
        /// <p>否允许携带凭证信息。</p><p>枚举值：</p><ul><li>on： 是</li><li>off： 否</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AllowCredentials")]
        public string AllowCredentials{ get; set; }

        /// <summary>
        /// <p>预检请求最大缓存时间</p><p>取值范围：[0, 2592000]</p><p>单位：秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxAge")]
        public long? MaxAge{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "AllowOrigin.", this.AllowOrigin);
            this.SetParamArraySimple(map, prefix + "AllowMethods.", this.AllowMethods);
            this.SetParamArraySimple(map, prefix + "AllowHeaders.", this.AllowHeaders);
            this.SetParamArraySimple(map, prefix + "ExposeHeaders.", this.ExposeHeaders);
            this.SetParamSimple(map, prefix + "AllowCredentials", this.AllowCredentials);
            this.SetParamSimple(map, prefix + "MaxAge", this.MaxAge);
        }
    }
}

