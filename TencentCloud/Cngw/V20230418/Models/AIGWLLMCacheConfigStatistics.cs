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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class AIGWLLMCacheConfigStatistics : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>启用的总数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnabledCount")]
        public long? EnabledCount{ get; set; }

        /// <summary>
        /// <p>精确缓存数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExactCacheCount")]
        public long? ExactCacheCount{ get; set; }

        /// <summary>
        /// <p>语义缓存数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SemanticCacheCount")]
        public long? SemanticCacheCount{ get; set; }

        /// <summary>
        /// <p>缓存配置总数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCount")]
        public long? TotalCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EnabledCount", this.EnabledCount);
            this.SetParamSimple(map, prefix + "ExactCacheCount", this.ExactCacheCount);
            this.SetParamSimple(map, prefix + "SemanticCacheCount", this.SemanticCacheCount);
            this.SetParamSimple(map, prefix + "TotalCount", this.TotalCount);
        }
    }
}

