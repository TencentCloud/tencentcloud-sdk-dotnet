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

    public class SyncLogAnalysisAccessConfigRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>同步模式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SyncMode")]
        public long? SyncMode{ get; set; }

        /// <summary>
        /// <p>目标appID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetAppIds")]
        public long?[] TargetAppIds{ get; set; }

        /// <summary>
        /// <p>集团账号的成员id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MemberId")]
        public string[] MemberId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "SyncMode", this.SyncMode);
            this.SetParamArraySimple(map, prefix + "TargetAppIds.", this.TargetAppIds);
            this.SetParamArraySimple(map, prefix + "MemberId.", this.MemberId);
        }
    }
}

