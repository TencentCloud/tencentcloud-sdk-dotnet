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

    public class VulTrend : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 影响的资产数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AffectAssetCount")]
        public long? AffectAssetCount{ get; set; }

        /// <summary>
        /// 影响的用户数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AffectUserCount")]
        public long? AffectUserCount{ get; set; }

        /// <summary>
        /// 攻击数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttackCount")]
        public long? AttackCount{ get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Date")]
        public string Date{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AffectAssetCount", this.AffectAssetCount);
            this.SetParamSimple(map, prefix + "AffectUserCount", this.AffectUserCount);
            this.SetParamSimple(map, prefix + "AttackCount", this.AttackCount);
            this.SetParamSimple(map, prefix + "Date", this.Date);
        }
    }
}

