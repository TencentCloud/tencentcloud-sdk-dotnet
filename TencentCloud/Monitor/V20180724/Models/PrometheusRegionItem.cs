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

    public class PrometheusRegionItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 区域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// 区域 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionId")]
        public long? RegionId{ get; set; }

        /// <summary>
        /// 区域状态( 0: 不可用；1: 可用)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionState")]
        public long? RegionState{ get; set; }

        /// <summary>
        /// 区域名(中文)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionName")]
        public string RegionName{ get; set; }

        /// <summary>
        /// 区域名(英文缩写)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionShortName")]
        public string RegionShortName{ get; set; }

        /// <summary>
        /// 区域所在大区名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Area")]
        public string Area{ get; set; }

        /// <summary>
        /// 1-仅支持预付费，2-仅支持后付费，3-支持两种计费模式实例
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionPayMode")]
        public long? RegionPayMode{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "RegionId", this.RegionId);
            this.SetParamSimple(map, prefix + "RegionState", this.RegionState);
            this.SetParamSimple(map, prefix + "RegionName", this.RegionName);
            this.SetParamSimple(map, prefix + "RegionShortName", this.RegionShortName);
            this.SetParamSimple(map, prefix + "Area", this.Area);
            this.SetParamSimple(map, prefix + "RegionPayMode", this.RegionPayMode);
        }
    }
}

