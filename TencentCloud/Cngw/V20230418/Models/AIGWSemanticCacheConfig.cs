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

    public class AIGWSemanticCacheConfig : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>开启语义缓存</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Enable")]
        public bool? Enable{ get; set; }

        /// <summary>
        /// <p>语义相似度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SimilarityThreshold")]
        public float? SimilarityThreshold{ get; set; }

        /// <summary>
        /// <p>最大token距离</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxTokenDistance")]
        public long? MaxTokenDistance{ get; set; }

        /// <summary>
        /// <p>缓存超时时间</p><p>单位：秒</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TTL")]
        public long? TTL{ get; set; }

        /// <summary>
        /// <p>vdb 配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VDBConfig")]
        public AIGWVDBConfig VDBConfig{ get; set; }

        /// <summary>
        /// <p>语义缓存配置类型</p><p>枚举值：</p><ul><li>ES： ES</li><li>VDB： VDB</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VectorStoreType")]
        public string VectorStoreType{ get; set; }

        /// <summary>
        /// <p>ES 配置信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ESConfig")]
        public AIGWESConfig ESConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Enable", this.Enable);
            this.SetParamSimple(map, prefix + "SimilarityThreshold", this.SimilarityThreshold);
            this.SetParamSimple(map, prefix + "MaxTokenDistance", this.MaxTokenDistance);
            this.SetParamSimple(map, prefix + "TTL", this.TTL);
            this.SetParamObj(map, prefix + "VDBConfig.", this.VDBConfig);
            this.SetParamSimple(map, prefix + "VectorStoreType", this.VectorStoreType);
            this.SetParamObj(map, prefix + "ESConfig.", this.ESConfig);
        }
    }
}

