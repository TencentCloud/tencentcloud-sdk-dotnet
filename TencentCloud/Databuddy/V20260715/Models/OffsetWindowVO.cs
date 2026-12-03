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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using Newtonsoft.Json;
    using System.Collections.Generic;
    using TencentCloud.Common;

    public class OffsetWindowVO : AbstractModel
    {
        
        /// <summary>
        /// 偏移窗口值
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [JsonProperty("OffsetWindowValue")]
        public string OffsetWindowValue{ get; set; }

        /// <summary>
        /// 时间单位: 1-NANOSECOND 2-MICROSECOND 3-MILLISECOND 4-SECOND 5-MINUTE 6-HOUR 7-DAY 8-WEEK 9-MONTH 10-QUARTER 11-YEAR -999-UNKNOW
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [JsonProperty("OffsetWindowUnit")]
        public long? OffsetWindowUnit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "OffsetWindowValue", this.OffsetWindowValue);
            this.SetParamSimple(map, prefix + "OffsetWindowUnit", this.OffsetWindowUnit);
        }
    }
}

