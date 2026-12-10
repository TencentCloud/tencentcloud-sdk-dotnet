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

namespace TencentCloud.Makers.V20261113.Models
{
    using System.Collections.Generic;

    public class CloudFunctionStatusCodePoint : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>桶起点 UTC 毫秒时间戳</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ts")]
        public long? Ts{ get; set; }

        /// <summary>
        /// <p>2xx 次数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Code2xx")]
        public long? Code2xx{ get; set; }

        /// <summary>
        /// <p>3xx 次数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Code3xx")]
        public long? Code3xx{ get; set; }

        /// <summary>
        /// <p>4xx 次数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Code4xx")]
        public long? Code4xx{ get; set; }

        /// <summary>
        /// <p>5xx 次数</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Code5xx")]
        public long? Code5xx{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Ts", this.Ts);
            this.SetParamSimple(map, prefix + "Code2xx", this.Code2xx);
            this.SetParamSimple(map, prefix + "Code3xx", this.Code3xx);
            this.SetParamSimple(map, prefix + "Code4xx", this.Code4xx);
            this.SetParamSimple(map, prefix + "Code5xx", this.Code5xx);
        }
    }
}

