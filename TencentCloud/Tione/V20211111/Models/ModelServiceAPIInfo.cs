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

    public class ModelServiceAPIInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 服务组ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceGroupId")]
        public string ServiceGroupId{ get; set; }

        /// <summary>
        /// 服务组名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceGroupName")]
        public string ServiceGroupName{ get; set; }

        /// <summary>
        /// 服务ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceId")]
        public string ServiceId{ get; set; }

        /// <summary>
        /// 服务版本
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceVersion")]
        public string ServiceVersion{ get; set; }

        /// <summary>
        /// URL前缀
        /// </summary>
        [Newtonsoft.Json.JsonProperty("URLPrefix")]
        public string URLPrefix{ get; set; }

        /// <summary>
        /// 路径后缀
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PathSuffix")]
        public string PathSuffix{ get; set; }

        /// <summary>
        /// 鉴权Token
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuthToken")]
        public string AuthToken{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ServiceGroupId", this.ServiceGroupId);
            this.SetParamSimple(map, prefix + "ServiceGroupName", this.ServiceGroupName);
            this.SetParamSimple(map, prefix + "ServiceId", this.ServiceId);
            this.SetParamSimple(map, prefix + "ServiceVersion", this.ServiceVersion);
            this.SetParamSimple(map, prefix + "URLPrefix", this.URLPrefix);
            this.SetParamSimple(map, prefix + "PathSuffix", this.PathSuffix);
            this.SetParamSimple(map, prefix + "AuthToken", this.AuthToken);
        }
    }
}

