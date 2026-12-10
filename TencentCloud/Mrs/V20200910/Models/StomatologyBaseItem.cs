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

namespace TencentCloud.Mrs.V20200910.Models
{
    using System.Collections.Generic;

    public class StomatologyBaseItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 龋齿
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ToothDecay")]
        public StomatologyToothDecay ToothDecay{ get; set; }

        /// <summary>
        /// 牙龈
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Gingiva")]
        public StomatologyGingiva Gingiva{ get; set; }

        /// <summary>
        /// 牙周
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Periodontics")]
        public StomatologyPeriodontics Periodontics{ get; set; }

        /// <summary>
        /// 口腔其他
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Others")]
        public KeyValueItem[] Others{ get; set; }

        /// <summary>
        /// 小结
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BriefSummary")]
        public StomatologyBriefSummary BriefSummary{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamObj(map, prefix + "ToothDecay.", this.ToothDecay);
            this.SetParamObj(map, prefix + "Gingiva.", this.Gingiva);
            this.SetParamObj(map, prefix + "Periodontics.", this.Periodontics);
            this.SetParamArrayObj(map, prefix + "Others.", this.Others);
            this.SetParamObj(map, prefix + "BriefSummary.", this.BriefSummary);
        }
    }
}

