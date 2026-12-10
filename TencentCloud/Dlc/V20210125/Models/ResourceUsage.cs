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

namespace TencentCloud.Dlc.V20210125.Models
{
    using System.Collections.Generic;

    public class ResourceUsage : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>资源规格</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceSpec")]
        public ResourceSpec ResourceSpec{ get; set; }

        /// <summary>
        /// <p>最小用量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Min")]
        public long? Min{ get; set; }

        /// <summary>
        /// <p>最大用量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Max")]
        public long? Max{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "ResourceSpec.", this.ResourceSpec);
            this.SetParamSimple(map, prefix + "Min", this.Min);
            this.SetParamSimple(map, prefix + "Max", this.Max);
        }
    }
}

