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

    public class AttachedApiInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// API所在服务ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceId")]
        public string ServiceId{ get; set; }

        /// <summary>
        /// API所在服务名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceName")]
        public string ServiceName{ get; set; }

        /// <summary>
        /// API所在服务描述信息。
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceDesc")]
        public string ServiceDesc{ get; set; }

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
        /// API描述。
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiDesc")]
        public string ApiDesc{ get; set; }

        /// <summary>
        /// 插件绑定API的环境。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Environment")]
        public string Environment{ get; set; }

        /// <summary>
        /// 插件和API绑定时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttachedTime")]
        public string AttachedTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ServiceId", this.ServiceId);
            this.SetParamSimple(map, prefix + "ServiceName", this.ServiceName);
            this.SetParamSimple(map, prefix + "ServiceDesc", this.ServiceDesc);
            this.SetParamSimple(map, prefix + "ApiId", this.ApiId);
            this.SetParamSimple(map, prefix + "ApiName", this.ApiName);
            this.SetParamSimple(map, prefix + "ApiDesc", this.ApiDesc);
            this.SetParamSimple(map, prefix + "Environment", this.Environment);
            this.SetParamSimple(map, prefix + "AttachedTime", this.AttachedTime);
        }
    }
}

