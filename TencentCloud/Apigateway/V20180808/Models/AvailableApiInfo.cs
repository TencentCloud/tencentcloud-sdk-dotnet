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

    public class AvailableApiInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// API ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiId")]
        public string ApiId{ get; set; }

        /// <summary>
        /// API名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiName")]
        public string ApiName{ get; set; }

        /// <summary>
        /// API类型。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiType")]
        public string ApiType{ get; set; }

        /// <summary>
        /// API路径。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Path")]
        public string Path{ get; set; }

        /// <summary>
        /// API方法。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Method")]
        public string Method{ get; set; }

        /// <summary>
        /// API是否绑定其他插件。
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttachedOtherPlugin")]
        public bool? AttachedOtherPlugin{ get; set; }

        /// <summary>
        /// API是否绑定当前插件。
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAttached")]
        public bool? IsAttached{ get; set; }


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
            this.SetParamSimple(map, prefix + "AttachedOtherPlugin", this.AttachedOtherPlugin);
            this.SetParamSimple(map, prefix + "IsAttached", this.IsAttached);
        }
    }
}

