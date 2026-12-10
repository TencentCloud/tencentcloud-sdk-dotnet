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

namespace TencentCloud.Gme.V20180711.Models
{
    using System.Collections.Generic;

    public class RealTimeSpeechStatisticsItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 大陆地区DAU
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MainLandDau")]
        public ulong? MainLandDau{ get; set; }

        /// <summary>
        /// 大陆地区PCU
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MainLandPcu")]
        public ulong? MainLandPcu{ get; set; }

        /// <summary>
        /// 大陆地区总使用时长，单位为min
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MainLandDuration")]
        public ulong? MainLandDuration{ get; set; }

        /// <summary>
        /// 海外地区DAU
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OverseaDau")]
        public ulong? OverseaDau{ get; set; }

        /// <summary>
        /// 海外地区PCU
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OverseaPcu")]
        public ulong? OverseaPcu{ get; set; }

        /// <summary>
        /// 海外地区总使用时长，单位为min
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OverseaDuration")]
        public ulong? OverseaDuration{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "MainLandDau", this.MainLandDau);
            this.SetParamSimple(map, prefix + "MainLandPcu", this.MainLandPcu);
            this.SetParamSimple(map, prefix + "MainLandDuration", this.MainLandDuration);
            this.SetParamSimple(map, prefix + "OverseaDau", this.OverseaDau);
            this.SetParamSimple(map, prefix + "OverseaPcu", this.OverseaPcu);
            this.SetParamSimple(map, prefix + "OverseaDuration", this.OverseaDuration);
        }
    }
}

