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

namespace TencentCloud.Tsf.V20180326.Models
{
    using System.Collections.Generic;

    public class UpdateApiRateLimitRulesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// API ID 列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiIds")]
        public string[] ApiIds{ get; set; }

        /// <summary>
        /// 开启/禁用，enabled/disabled
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsableStatus")]
        public string UsableStatus{ get; set; }

        /// <summary>
        /// QPS值。开启限流规则时，必填
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxQps")]
        public long? MaxQps{ get; set; }

        /// <summary>
        /// 旧格式 method 与 path 分开，新格式 path-<Method>,如 /checkToken-GET，默认为新格式
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsePathAndMethodFormat")]
        public bool? UsePathAndMethodFormat{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArraySimple(map, prefix + "ApiIds.", this.ApiIds);
            this.SetParamSimple(map, prefix + "UsableStatus", this.UsableStatus);
            this.SetParamSimple(map, prefix + "MaxQps", this.MaxQps);
            this.SetParamSimple(map, prefix + "UsePathAndMethodFormat", this.UsePathAndMethodFormat);
        }
    }
}

