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

namespace TencentCloud.Tione.V20211111.Models
{
    using System.Collections.Generic;

    public class DescribeCrossAccountTopicsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 跨账号 CLS 拉取公共配置
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Config")]
        public UserLogConfig Config{ get; set; }

        /// <summary>
        /// 过滤条件，支持 topicName/logsetName/topicId/logsetId/tagKey 等
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public ClsFilter[] Filters{ get; set; }

        /// <summary>
        /// 分页的偏移量，默认值为 0
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// 分页单页限制数目，默认值为 20，最大值 100
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }

        /// <summary>
        /// 控制 Filters 相关字段是否精确匹配
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreciseSearch")]
        public ulong? PreciseSearch{ get; set; }

        /// <summary>
        /// 主题类型，0:日志主题（默认），1:指标主题
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BizType")]
        public ulong? BizType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "Config.", this.Config);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "PreciseSearch", this.PreciseSearch);
            this.SetParamSimple(map, prefix + "BizType", this.BizType);
        }
    }
}

