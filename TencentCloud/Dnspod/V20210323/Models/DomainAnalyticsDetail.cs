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

namespace TencentCloud.Dnspod.V20210323.Models
{
    using System.Collections.Generic;

    public class DomainAnalyticsDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 当前统计维度解析量小计
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Num")]
        public ulong? Num{ get; set; }

        /// <summary>
        /// 按天统计时，为统计日期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DateKey")]
        public string DateKey{ get; set; }

        /// <summary>
        /// 按小时统计时，为统计的当前时间的小时数(0-23)，例：HourKey为23时，统计周期为22点-23点的解析量
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HourKey")]
        public ulong? HourKey{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Num", this.Num);
            this.SetParamSimple(map, prefix + "DateKey", this.DateKey);
            this.SetParamSimple(map, prefix + "HourKey", this.HourKey);
        }
    }
}

