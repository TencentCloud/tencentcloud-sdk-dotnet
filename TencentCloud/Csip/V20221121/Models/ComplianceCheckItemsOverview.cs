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

    public class ComplianceCheckItemsOverview : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>检查项数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCount")]
        public ulong? TotalCount{ get; set; }

        /// <summary>
        /// <p>检查项通过率</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PassRate")]
        public ulong? PassRate{ get; set; }

        /// <summary>
        /// <p>检查类型和检查项分布</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CheckTypes")]
        public ComplianceCheckTypeItem[] CheckTypes{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TotalCount", this.TotalCount);
            this.SetParamSimple(map, prefix + "PassRate", this.PassRate);
            this.SetParamArrayObj(map, prefix + "CheckTypes.", this.CheckTypes);
        }
    }
}

