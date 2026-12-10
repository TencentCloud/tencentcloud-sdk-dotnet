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

namespace TencentCloud.Dataagent.V20250513.Models
{
    using System.Collections.Generic;

    public class ExecuteAgentApiRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>参数路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestPath")]
        public string RequestPath{ get; set; }

        /// <summary>
        /// <p>参数值</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestData")]
        public string RequestData{ get; set; }

        /// <summary>
        /// <p>post还是get</p><p>枚举值：</p><ul><li>post： post请求</li><li>get： get请求</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestType")]
        public string RequestType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "RequestPath", this.RequestPath);
            this.SetParamSimple(map, prefix + "RequestData", this.RequestData);
            this.SetParamSimple(map, prefix + "RequestType", this.RequestType);
        }
    }
}

