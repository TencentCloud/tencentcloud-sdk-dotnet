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

namespace TencentCloud.Tcb.V20180608.Models
{
    using System.Collections.Generic;

    public class DescribePlatformCreditsUsageRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>开始日期</p><p>参数格式：2025-09-22</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartDate")]
        public string StartDate{ get; set; }

        /// <summary>
        /// <p>结束日期</p><p>参数格式：2025-09-22</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndDate")]
        public string EndDate{ get; set; }

        /// <summary>
        /// <p>平台版套餐id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PlatformId")]
        public string PlatformId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StartDate", this.StartDate);
            this.SetParamSimple(map, prefix + "EndDate", this.EndDate);
            this.SetParamSimple(map, prefix + "PlatformId", this.PlatformId);
        }
    }
}

