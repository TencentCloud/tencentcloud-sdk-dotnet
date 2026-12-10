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

namespace TencentCloud.Dsgc.V20190723.Models
{
    using System.Collections.Generic;

    public class RiskLevelTrendItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 日期
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Date")]
        public string Date{ get; set; }

        /// <summary>
        /// 高风险数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("High")]
        public ulong? High{ get; set; }

        /// <summary>
        /// 中风险数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Medium")]
        public ulong? Medium{ get; set; }

        /// <summary>
        /// 低风险数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Low")]
        public ulong? Low{ get; set; }

        /// <summary>
        /// 总数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Total")]
        public ulong? Total{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Date", this.Date);
            this.SetParamSimple(map, prefix + "High", this.High);
            this.SetParamSimple(map, prefix + "Medium", this.Medium);
            this.SetParamSimple(map, prefix + "Low", this.Low);
            this.SetParamSimple(map, prefix + "Total", this.Total);
        }
    }
}

