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

namespace TencentCloud.Ccc.V20200210.Models
{
    using System.Collections.Generic;

    public class HolidaySetting : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>节假日国家，支持下面18个国家和地区。此参数不支持中国大陆，中国大陆节假日直接使用（AvailableWorkTimeConfig参数）。</p><p>枚举值：</p><ul><li>VN： 越南</li><li>SG： 新加坡</li><li>NG： 尼日利亚</li><li>HK： 中国香港</li><li>KR： 韩国</li><li>PT： 葡萄牙</li><li>TH： 泰国</li><li>ID： 印尼</li><li>SA： 沙特阿拉伯</li><li>MO： 中国澳门</li><li>MX： 墨西哥</li><li>ES： 西班牙</li><li>MY： 马来西亚</li><li>PH： 菲律宾</li><li>EG： 埃及</li><li>JP： 日本</li><li>BR： 巴西</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Country")]
        public string Country{ get; set; }

        /// <summary>
        /// <p>节假日策略</p><p>枚举值：</p><ul><li>asIs： 不区分节假日，节假日按普通工作时段判断（默认）</li><li>skip： 节假日整天不工作 / 不外呼</li><li>custom： 自定义节假日外呼时段，改用HolidayTimeRanges这套独立时段</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Policy")]
        public string Policy{ get; set; }

        /// <summary>
        /// <p>节假日专用时段，仅 policy=custom 生效，最多 10 段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HolidayTimeRanges")]
        public TimeRange[] HolidayTimeRanges{ get; set; }

        /// <summary>
        /// <p>是否启用自定义节假日</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomHolidayEnabled")]
        public bool? CustomHolidayEnabled{ get; set; }

        /// <summary>
        /// <p>自定义节假日日期区间（含首尾），格式 2006-01-02，最多 50 段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomHolidays")]
        public DateRange[] CustomHolidays{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Country", this.Country);
            this.SetParamSimple(map, prefix + "Policy", this.Policy);
            this.SetParamArrayObj(map, prefix + "HolidayTimeRanges.", this.HolidayTimeRanges);
            this.SetParamSimple(map, prefix + "CustomHolidayEnabled", this.CustomHolidayEnabled);
            this.SetParamArrayObj(map, prefix + "CustomHolidays.", this.CustomHolidays);
        }
    }
}

