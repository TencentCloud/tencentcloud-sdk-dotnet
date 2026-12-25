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

namespace TencentCloud.Tokenhub.V20260322.Models
{
    using System.Collections.Generic;

    public class QuotaInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>限额包 ID。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PkgId")]
        public string PkgId{ get; set; }

        /// <summary>
        /// <p>限额包状态。取值：1（正常）、3（已耗尽）、4（已销毁）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// <p>限额周期。取值：d（按日）、m（按月）、lifetime（总额度，不重置）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CycleUnit")]
        public string CycleUnit{ get; set; }

        /// <summary>
        /// <p>维度当期限额总量（Token 数）。使用字符串避免大数精度丢失。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CycleCredits")]
        public string CycleCredits{ get; set; }

        /// <summary>
        /// <p>维度当期已使用量（Token 数）。使用字符串避免大数精度丢失。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CycleUsed")]
        public string CycleUsed{ get; set; }

        /// <summary>
        /// <p>限额生效起始时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public string StartTime{ get; set; }

        /// <summary>
        /// <p>限额过期时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public string ExpireTime{ get; set; }

        /// <summary>
        /// <p>月度重置日，1–31；仅月度周期返回。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MonthStartDay")]
        public long? MonthStartDay{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PkgId", this.PkgId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "CycleUnit", this.CycleUnit);
            this.SetParamSimple(map, prefix + "CycleCredits", this.CycleCredits);
            this.SetParamSimple(map, prefix + "CycleUsed", this.CycleUsed);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamSimple(map, prefix + "MonthStartDay", this.MonthStartDay);
        }
    }
}

