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

namespace TencentCloud.Trocket.V20230308.Models
{
    using System.Collections.Generic;

    public class RouteRuleVersion : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>版本号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Version")]
        public long? Version{ get; set; }

        /// <summary>
        /// <p>切流时间戳</p><p>单位：毫秒（ms）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CutTimestamp")]
        public long? CutTimestamp{ get; set; }

        /// <summary>
        /// <p>更新时间戳</p><p>单位：毫秒（ms）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdatedAt")]
        public long? UpdatedAt{ get; set; }

        /// <summary>
        /// <p>路由规则列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rules")]
        public RouteRule[] Rules{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Version", this.Version);
            this.SetParamSimple(map, prefix + "CutTimestamp", this.CutTimestamp);
            this.SetParamSimple(map, prefix + "UpdatedAt", this.UpdatedAt);
            this.SetParamArrayObj(map, prefix + "Rules.", this.Rules);
        }
    }
}

