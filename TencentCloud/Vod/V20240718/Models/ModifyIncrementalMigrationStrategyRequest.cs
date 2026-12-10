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

namespace TencentCloud.Vod.V20240718.Models
{
    using System.Collections.Generic;

    public class ModifyIncrementalMigrationStrategyRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <b>点播[专业版](/document/product/266/115396)[应用](/document/product/266/14574) ID。</b>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubAppId")]
        public ulong? SubAppId{ get; set; }

        /// <summary>
        /// 策略生效的存储桶 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BucketId")]
        public string BucketId{ get; set; }

        /// <summary>
        /// 增量迁移策略 ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrategyId")]
        public string StrategyId{ get; set; }

        /// <summary>
        /// 策略名称。若不填充或填充空字符串，则不修改。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrategyName")]
        public string StrategyName{ get; set; }

        /// <summary>
        /// 源站类型。取值有：<li>HTTP：HTTP 源。</li>若不填或填充空字符串，则不修改。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginType")]
        public string OriginType{ get; set; }

        /// <summary>
        /// HTTP 回源源站配置，若不填则默认不修改。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HttpOriginConfig")]
        public IncrementalMigrationHttpOriginConfig HttpOriginConfig{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SubAppId", this.SubAppId);
            this.SetParamSimple(map, prefix + "BucketId", this.BucketId);
            this.SetParamSimple(map, prefix + "StrategyId", this.StrategyId);
            this.SetParamSimple(map, prefix + "StrategyName", this.StrategyName);
            this.SetParamSimple(map, prefix + "OriginType", this.OriginType);
            this.SetParamObj(map, prefix + "HttpOriginConfig.", this.HttpOriginConfig);
        }
    }
}

