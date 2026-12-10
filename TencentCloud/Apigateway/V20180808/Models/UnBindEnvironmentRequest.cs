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

    public class UnBindEnvironmentRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 绑定类型，取值为 API、SERVICE，默认值为 SERVICE。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BindType")]
        public string BindType{ get; set; }

        /// <summary>
        /// 待绑定的使用计划唯一 ID 列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UsagePlanIds")]
        public string[] UsagePlanIds{ get; set; }

        /// <summary>
        /// 待解绑的服务环境。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Environment")]
        public string Environment{ get; set; }

        /// <summary>
        /// 待解绑的服务唯一 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceId")]
        public string ServiceId{ get; set; }

        /// <summary>
        /// API 唯一 ID 数组，当 BindType=API 时，需要传入此参数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiIds")]
        public string[] ApiIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BindType", this.BindType);
            this.SetParamArraySimple(map, prefix + "UsagePlanIds.", this.UsagePlanIds);
            this.SetParamSimple(map, prefix + "Environment", this.Environment);
            this.SetParamSimple(map, prefix + "ServiceId", this.ServiceId);
            this.SetParamArraySimple(map, prefix + "ApiIds.", this.ApiIds);
        }
    }
}

