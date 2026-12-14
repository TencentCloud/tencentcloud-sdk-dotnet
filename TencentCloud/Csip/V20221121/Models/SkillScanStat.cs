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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class SkillScanStat : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>技能扫描未处理告警数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlertCount")]
        public long? AlertCount{ get; set; }

        /// <summary>
        /// <p>今日新增告警数，按告警首次产生时间统计</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlertNewCount")]
        public long? AlertNewCount{ get; set; }

        /// <summary>
        /// <p>AI Agent 主机总数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetCount")]
        public long? AssetCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AlertCount", this.AlertCount);
            this.SetParamSimple(map, prefix + "AlertNewCount", this.AlertNewCount);
            this.SetParamSimple(map, prefix + "AssetCount", this.AssetCount);
        }
    }
}

