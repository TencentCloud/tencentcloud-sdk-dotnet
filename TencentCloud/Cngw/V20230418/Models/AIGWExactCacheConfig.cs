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

    public class AIGWExactCacheConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>开启精确缓存</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public bool? Enable{ get; set; }

        /// <summary>
        /// <p>缓存超时时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TTL")]
        public long? TTL{ get; set; }

        /// <summary>
        /// <p>缓存策略</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheKeyStrategy")]
        public string CacheKeyStrategy{ get; set; }

        /// <summary>
        /// <p>缓存维度</p><p>枚举值：</p><ul><li>OnlyMessage： 仅消息</li><li>MessageWithTool： 消息和工具</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CacheKeyDimension")]
        public string CacheKeyDimension{ get; set; }

        /// <summary>
        /// <p>最大对话深度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxChainDepth")]
        public long? MaxChainDepth{ get; set; }

        /// <summary>
        /// <p>redis配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RedisConfig")]
        public AIGWRedisConfig RedisConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Enable", this.Enable);
            this.SetParamSimple(map, prefix + "TTL", this.TTL);
            this.SetParamSimple(map, prefix + "CacheKeyStrategy", this.CacheKeyStrategy);
            this.SetParamSimple(map, prefix + "CacheKeyDimension", this.CacheKeyDimension);
            this.SetParamSimple(map, prefix + "MaxChainDepth", this.MaxChainDepth);
            this.SetParamObj(map, prefix + "RedisConfig.", this.RedisConfig);
        }
    }
}

