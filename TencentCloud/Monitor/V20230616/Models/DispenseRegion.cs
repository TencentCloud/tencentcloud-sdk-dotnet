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

namespace TencentCloud.Monitor.V20230616.Models
{
    using System.Collections.Generic;

    public class DispenseRegion : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 地域缩写
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// 地域中文名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionCnName")]
        public string RegionCnName{ get; set; }

        /// <summary>
        /// 地域英文名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionEnName")]
        public string RegionEnName{ get; set; }

        /// <summary>
        /// 规则数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RuleNumber")]
        public long? RuleNumber{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "RegionCnName", this.RegionCnName);
            this.SetParamSimple(map, prefix + "RegionEnName", this.RegionEnName);
            this.SetParamSimple(map, prefix + "RuleNumber", this.RuleNumber);
        }
    }
}

