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

namespace TencentCloud.Monitor.V20180724.Models
{
    using System.Collections.Generic;

    public class PrometheusInstanceQuotaDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>prometheus实例创建总限制数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// <p>当前账号下创建prometheus实例数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Usage")]
        public long? Usage{ get; set; }

        /// <summary>
        /// <p>剩余可用prometheus实例创建数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Available")]
        public long? Available{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "Usage", this.Usage);
            this.SetParamSimple(map, prefix + "Available", this.Available);
        }
    }
}

