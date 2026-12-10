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

namespace TencentCloud.Vod.V20180717.Models
{
    using System.Collections.Generic;

    public class DomainCLSTargetInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 域名。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// 中国大陆地区的日志推送目标。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChineseMainlandCLSTargetInfo")]
        public AreaCLSTargetInfo ChineseMainlandCLSTargetInfo{ get; set; }

        /// <summary>
        /// 中国大陆以外地区的日志推送目标。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutsideChineseMainlandCLSTargetInfo")]
        public AreaCLSTargetInfo OutsideChineseMainlandCLSTargetInfo{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamObj(map, prefix + "ChineseMainlandCLSTargetInfo.", this.ChineseMainlandCLSTargetInfo);
            this.SetParamObj(map, prefix + "OutsideChineseMainlandCLSTargetInfo.", this.OutsideChineseMainlandCLSTargetInfo);
        }
    }
}

