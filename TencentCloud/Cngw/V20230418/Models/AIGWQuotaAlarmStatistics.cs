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

    public class AIGWQuotaAlarmStatistics : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>超限个数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExceededCount")]
        public long? ExceededCount{ get; set; }

        /// <summary>
        /// <p>临近限制个数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NearLimitCount")]
        public long? NearLimitCount{ get; set; }

        /// <summary>
        /// <p>预警个数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WarningCount")]
        public long? WarningCount{ get; set; }

        /// <summary>
        /// <p>预警总数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalAlarmCount")]
        public long? TotalAlarmCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ExceededCount", this.ExceededCount);
            this.SetParamSimple(map, prefix + "NearLimitCount", this.NearLimitCount);
            this.SetParamSimple(map, prefix + "WarningCount", this.WarningCount);
            this.SetParamSimple(map, prefix + "TotalAlarmCount", this.TotalAlarmCount);
        }
    }
}

